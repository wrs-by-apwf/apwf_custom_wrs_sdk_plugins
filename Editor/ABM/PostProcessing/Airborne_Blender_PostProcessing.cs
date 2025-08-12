using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SDK.Prefabs;
using UnityEditor;
using UnityEngine;

namespace SDK
{
    public class Airborne_Blender_PostProcessing : AssetPostprocessor
    {
        public void OnPostprocessModel(GameObject gameObject)
        {
            ModelImporter assetImporter = this.assetImporter as ModelImporter;
            if (!(Path.GetExtension(assetImporter.assetPath) == ".blend"))
                return;
            
            // Normalize rotation of all meshes
            NormalizeRotationRecursively(gameObject.transform, true);
            
            // proceed after as mesh filter will be removed at the end of the process
            AutoLODsAssignement(gameObject);
            AutoColliderAssignement(gameObject);
            AutoShadowAssignement(gameObject);
            
            // Get the GUID of the asset
            string assetPath = assetImporter.assetPath;
            string assetGUID = AssetDatabase.AssetPathToGUID(assetPath);
            
            // tell the BlenderSubPrefabCreator that this asset have been processed
            BlenderSubPrefabCreator.OnAssetUpdate(assetGUID);
            

            Debug.Log("Airborne Blender Postprocessor Note: File " + assetImporter.assetPath + " has been processed");
        }

        private void AutoLODsAssignement(GameObject gameObject)
        {
            TraverseChildren(gameObject, child =>
            {
                if (child.name.Contains("_SLODgroup") || child.name.Contains("_LODgroup"))
                {
                    // Add an LODGroup component if it doesn't exist
                    LODGroup lodGroup = child.GetComponent<LODGroup>();
                    if (lodGroup == null)
                        lodGroup = child.gameObject.AddComponent<LODGroup>();

                    // Prepare LOD array
                    List<LOD> lods = new List<LOD>();

                    // run through all children recursively (traverse childrens) and see if some childfren name contains "_LODx" (x is a number) and add them to the LOD array/group
                    TraverseChildrenForLODGroup(child.gameObject, lodChild =>
                    {
                        string name = lodChild.name;
                        if (name.Contains("_SLOD"))
                        {
                            // Get the LOD number from the name (get starting number of _LOD and add 1 character to get the number of the LOD)
                            int lodNumber =
                                int.Parse(name.Substring(name.IndexOf("_SLOD", StringComparison.Ordinal) + 5, 1));

                            // if the LOD already exists, only assign the mesh renderer to the LOD 
                            if (lods.Any(lod =>
                                    Math.Abs(lod.screenRelativeTransitionHeight - 1.0f / (lodNumber + 2)) < 0.01f))
                            {
                                // get the LOD that has the same screen relative transition height
                                LOD existingLod = lods.First(lod =>
                                    Math.Abs(lod.screenRelativeTransitionHeight - 1.0f / (lodNumber + 2)) < 0.01f);

                                // add the current gameobject mesh renderer to the LOD
                                Renderer renderer = lodChild.GetComponent<Renderer>();
                                List<Renderer> renderers = existingLod.renderers.ToList();
                                renderers.Add(renderer);
                                existingLod.renderers = renderers.ToArray();
                            }
                            else
                            {
                                // Add the LOD to the LOD array
                                LOD mylod = new LOD();

                                // add the current gameobject mesh renderer to the LOD
                                Renderer renderer = lodChild.GetComponent<Renderer>();
                                mylod.renderers = new Renderer[] { renderer };

                                // calculate the screen relative by the lod number (1/2, 1/3, 1/4, etc ranked from 0 to 1) (_LOD0 0.5, _LOD1 0.33, _LOD2 0.25, etc)
                                mylod.screenRelativeTransitionHeight = 1.0f / (lodNumber + 2);
                                lods.Add(mylod);
                            }
                        }
                    });

                    // Sort LODs by screenRelativeTransitionHeight in descending order
                    lods = lods.OrderByDescending(lod => lod.screenRelativeTransitionHeight).ToList();

                    // Assign the sorted LODs to the LODGroup
                    lodGroup.SetLODs(lods.ToArray());
                    lodGroup.RecalculateBounds();
                }
            });
        }

        private void AutoColliderAssignement(GameObject gameObject)
        {
            TraverseChildren(gameObject, child =>
            {
                string name = child.name.ToLower();
                if (name.Contains("_col") || name.Contains("_colcon") || name.Contains("_meshtrig") ||
                    name.Contains("_boxtrig") ||
                    name.Contains("_meshcol") || name.Contains("_meshcolcon") || name.Contains("_boxcol") ||
                    name.Contains("_capscol"))
                {
                    // Add MeshCollider if it doesn't exist
                    MeshCollider currentComponent = child.GetComponent<MeshCollider>();
                    
                    // if there is already then remove the old one and add the new one
                    if (currentComponent != null)
                    {
                        GameObject.DestroyImmediate(currentComponent);
                    }
                    
                    if (currentComponent == null)
                    {
                        if (name.Contains("_boxcol")) // Add BoxCollider instead
                        {
                            child.gameObject.AddComponent<BoxCollider>();
                        }
                        else if (name.Contains("_capscol")) // Add CapsuleCollider instead
                        {
                            child.gameObject.AddComponent<CapsuleCollider>();
                        }
                        else if (name.Contains("_colcon"))
                        {
                            MeshCollider collider = child.gameObject.AddComponent<MeshCollider>();
                            collider.convex = true;
                        }
                        else if (name.Contains("_meshtrig"))
                        {
                            MeshCollider collider = child.gameObject.AddComponent<MeshCollider>();
                            collider.isTrigger = true;
                        }
                        else if (name.Contains("_boxtrig"))
                        {
                            BoxCollider collider = child.gameObject.AddComponent<BoxCollider>();
                            collider.isTrigger = true;
                        }
                        else if (name.Contains("_meshcolcon"))
                        {
                            MeshCollider collider = child.gameObject.AddComponent<MeshCollider>();
                            collider.convex = true;
                        }
                        else
                        {
                            child.gameObject.AddComponent<MeshCollider>();
                        }
                    }

                    if (!name.Contains("_keepmesh"))
                    {
                        // Remove the MeshRenderer component if it exists
                        MeshRenderer meshRenderer = child.GetComponent<MeshRenderer>();
                        if (meshRenderer != null)
                            GameObject.DestroyImmediate(meshRenderer);
                    }
                    else
                    {
                        // in case we keep the mesh we need to remove all the tags from the name
                        child.name = child.name.Replace("_keepmesh", "");
                        child.name = child.name.Replace("_col", "");
                        child.name = child.name.Replace("_colcon", "");
                        child.name = child.name.Replace("_meshtrig", "");
                        child.name = child.name.Replace("_boxtrig", "");
                        child.name = child.name.Replace("_meshcol", "");
                        child.name = child.name.Replace("_meshcolcon", "");
                        child.name = child.name.Replace("_boxcol", "");
                        child.name = child.name.Replace("_capscol", "");
                    }
                }
            });
        }

        private void AutoShadowAssignement(GameObject gameObject)
        {
            TraverseChildren(gameObject, child =>
            {
                string name = child.name.ToLower();

                Renderer renderer = child.GetComponent<Renderer>();
                if (renderer != null)
                {
                    if (name.Contains("_shadowcast"))
                    {
                        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                        renderer.receiveShadows = false;
                    }
                    else if (name.Contains("_shadownil"))
                    {
                        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                        renderer.receiveShadows = false;
                    }
                    else if (name.Contains("_shadowfull"))
                    {
                        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                        renderer.receiveShadows = true;
                    }
                    else
                    {
                        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                        renderer.receiveShadows = true;
                    }
                }
            });
        }

        private void TraverseChildren(GameObject parent, Action<Transform> action)
        {
            foreach (Transform child in parent.transform)
            {
                action(child);
                TraverseChildren(child.gameObject, action); // Recursively process children
            }
        }

        private void TraverseChildrenForLODGroup(GameObject parent, Action<Transform> action)
        {
            foreach (Transform child in parent.transform)
            {
                // if the child name contains "_LODgroup" we stop the recursion here
                if (child.name.Contains("_LODgroup"))
                    return;

                action(child);
                TraverseChildrenForLODGroup(child.gameObject, action); // Recursively process children
            }
        }
        
        private static void NormalizeRotationRecursively(Transform obj, bool isRoot)
        {
            // Save the parent's current rotation and position before resetting
            Quaternion originalRotation = obj.localRotation;
            Vector3 originalPosition = obj.localPosition;

            // Apply mesh-specific adjustments if the object has mesh data
            if (!isRoot)
            {
                MeshFilter meshFilter = obj.GetComponent<MeshFilter>();
                if (meshFilter != null)
                {
                    ApplyRotationToMesh(meshFilter, originalRotation);
                }

                SkinnedMeshRenderer skinnedMeshRenderer = obj.GetComponent<SkinnedMeshRenderer>();
                if (skinnedMeshRenderer != null)
                {
                    ApplyRotationToSkinnedMesh(skinnedMeshRenderer, originalRotation);
                }
            }

            // Reset parent's rotation and position to identity
            obj.localRotation = Quaternion.identity;

            // Adjust children's local rotation and position to maintain their world-space orientation
            foreach (Transform child in obj)
            {
                // Adjust child position relative to parent's original rotation
                child.localPosition = originalRotation * child.localPosition;

                // Adjust child rotation relative to parent's original rotation
                child.localRotation = originalRotation * child.localRotation;

                // Process children recursively
                NormalizeRotationRecursively(child, false);
            }

            // Restore the parent's original position
            obj.localPosition = originalPosition;
        }
        
        private static void ApplyRotationToMesh(MeshFilter meshFilter, Quaternion originalRotation)
        {
            Mesh mesh = meshFilter.sharedMesh;

            if (mesh == null) return;

            Vector3[] vertices = mesh.vertices;
            Vector3[] normals = mesh.normals;

            // Apply rotation to vertices
            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i] = originalRotation * vertices[i];
            }

            // Apply rotation to normals
            for (int i = 0; i < normals.Length; i++)
            {
                normals[i] = originalRotation * normals[i];
            }

            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.RecalculateBounds();
        }
        
        private static void ApplyRotationToSkinnedMesh(SkinnedMeshRenderer skinnedMeshRenderer, Quaternion originalRotation)
        {
            Mesh mesh = skinnedMeshRenderer.sharedMesh;

            if (mesh == null) return;

            Vector3[] vertices = mesh.vertices;
            Vector3[] normals = mesh.normals;

            // Apply rotation to vertices
            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i] = originalRotation * vertices[i];
            }

            // Apply rotation to normals
            for (int i = 0; i < normals.Length; i++)
            {
                normals[i] = originalRotation * normals[i];
            }

            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.RecalculateBounds();
        }

    }
}