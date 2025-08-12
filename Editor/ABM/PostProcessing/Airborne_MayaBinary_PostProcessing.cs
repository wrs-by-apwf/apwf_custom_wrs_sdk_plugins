using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SDK
{
    public class Airborne_MayaBinary_PostProcessing : AssetPostprocessor
    {
        private Mesh[] usedMeshes = new Mesh[0];

        public void OnPostprocessModel(GameObject gameObject)
        {
            ModelImporter assetImporter = this.assetImporter as ModelImporter;
            if (!(Path.GetExtension(assetImporter.assetPath) == ".mb"))
                return;
            this.BakeTransform(gameObject.transform, ((AssetImporter)assetImporter).assetPath);
            Debug.Log((object)("Airborne Maya Binary Postprocessor Note: File " + ((AssetImporter)assetImporter).assetPath +
                               " has been processed"));
        }

        public void BakeTransform(Transform selectedTransform, string debugFileInfo)
        {
            if ((UnityEngine.Object)selectedTransform.gameObject.GetComponent<MeshFilter>() == (UnityEngine.Object)null)
            {
                foreach (Transform parent in selectedTransform)
                {
                    this.BakeTransformRecursive(parent, true, debugFileInfo);
                    parent.Rotate(new Vector3(0.0f, 0.0f, 0.0f));
                }
            }
            else
            {
                this.BakeTransformRecursive(selectedTransform, true, debugFileInfo);
                selectedTransform.Rotate(new Vector3(0.0f, 0.0f, 0.0f));
            }
        }

        private void BakeTransformRecursive(Transform parent, bool isRootElement, string debugFileInfo)
        {
            if (parent == null)
                return;
            string name = parent.gameObject.name;
            if ((UnityEngine.Object)parent.GetComponent<MeshFilter>() != (UnityEngine.Object)null &&
                (UnityEngine.Object)parent.GetComponent<SkinnedMeshRenderer>() == (UnityEngine.Object)null)
            {
                if (name.Contains("_col") || name.Contains("_colv") || name.Contains("_colvis") ||
                    name.Contains("_colconvis") || name.Contains("_colcon") || name.Contains("_trig"))
                {
                    MeshCollider meshCollider = parent.gameObject.GetComponent<MeshCollider>();
                    if ((UnityEngine.Object)meshCollider == (UnityEngine.Object)null)
                        meshCollider = parent.gameObject.AddComponent<MeshCollider>();
                    
                    if (name.Contains("_col") || name.Contains("_colcon") || name.Contains("_trig"))
                    {
                        MeshRenderer component = parent.GetComponent<MeshRenderer>();
                        if ((UnityEngine.Object)component != (UnityEngine.Object)null)
                            UnityEngine.Object.DestroyImmediate((UnityEngine.Object)component);
                    }

                    if (name.Contains("_colcon") || name.Contains("_colconvis"))
                        meshCollider.convex = true;
                    if (name.Contains("_trig"))
                    {
                        meshCollider.convex = true;
                        meshCollider.isTrigger = true;
                    }
                }
                else if (name.Contains("_nocol"))
                {
                    Collider component = parent.GetComponent<Collider>();
                    if ((UnityEngine.Object)component != (UnityEngine.Object)null)
                        UnityEngine.Object.DestroyImmediate((UnityEngine.Object)component);
                }
                else if (name.Contains("_BoxCol"))
                {
                    Collider component = parent.GetComponent<Collider>();
                    if ((UnityEngine.Object)component != (UnityEngine.Object)null)
                        UnityEngine.Object.DestroyImmediate((UnityEngine.Object)component);

                    parent.gameObject.AddComponent<BoxCollider>();
                }
            }

            foreach (Transform parent1 in parent)
                this.BakeTransformRecursive(parent1, false, debugFileInfo);
        }
    }
}