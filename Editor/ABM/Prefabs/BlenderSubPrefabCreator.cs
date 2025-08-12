using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;
using Object = UnityEngine.Object;

namespace SDK.Prefabs
{
    [Serializable]
    public class SubPrefabLink
    {
        public string mainPrefabGUID;
        public string subPrefabFindPath;
        public string subPrefabGUID;
        public string subPrefabHierarchyPathFromMainPrefab;
    }

    [Serializable]
    public class SubPrefabLinkList
    {
        public List<SubPrefabLink> links = new List<SubPrefabLink>();
    }

    [InitializeOnLoad]
    public static class BlenderSubPrefabCreator
    {
        private static string lastDirectoryPath = String.Empty;
        private static SubPrefabLinkList _linkList = new SubPrefabLinkList();

        static BlenderSubPrefabCreator()
        {
            // Load sub prefab links when the editor starts
            //loadSubPrefabLinks();
        }

        // call by the asset postprocessor when a blender file is processed and the prefab is updated
        public static void OnAssetUpdate(string assetGUID)
        {
            Debug.Log($"[EraSDK] Asset updated: {assetGUID}");

            // fetch the sub prefab links by loading the file in the same directory as the main prefab
            string mainPrefabPath = AssetDatabase.GUIDToAssetPath(assetGUID);
            string mainPrefabDirectory = Path.GetDirectoryName(mainPrefabPath);

            string cacheFilePath = Path.Combine(mainPrefabDirectory, assetGUID + ".bspl");

            // check if the file exists
            if (File.Exists(cacheFilePath))
            {
                // load the json from the file
                string json = File.ReadAllText(cacheFilePath);
                _linkList = JsonUtility.FromJson<SubPrefabLinkList>(json);

                Debug.Log($"[EraSDK] Loaded {_linkList.links.Count} sub prefab links for main prefab: {assetGUID}");

                // For each link, process or remove invalid ones
                for (int i = _linkList.links.Count - 1; i >= 0; i--)
                {
                    SubPrefabLink link = _linkList.links[i];

                    // Check if the sub prefab still exists
                    if (!File.Exists(link.subPrefabFindPath))
                    {
                        // Remove the link if the sub prefab is not found
                        Debug.LogWarning($"[EraSDK] Sub-prefab not found: {link.subPrefabFindPath}. Removing link.");
                        _linkList.links.RemoveAt(i);
                    }
                    else
                    {
                        // Process the sub prefab
                        exportSubPrefab(link.mainPrefabGUID, link.subPrefabFindPath, link.subPrefabGUID,
                            link.subPrefabHierarchyPathFromMainPrefab);
                        Debug.Log(
                            $"[EraSDK] Sub-prefab updated at: {link.subPrefabGUID} from main prefab: {link.mainPrefabGUID}");
                    }
                }


                // serialize the updated list back to the file
                string newJson = JsonUtility.ToJson(_linkList, true);
                File.WriteAllText(cacheFilePath, newJson);
            }
        }

        // export the sub prefab from the main prefab (already linked asset)
        public static void exportSubPrefab(string mainPrefabGUID, string subPrefabFindPath, string subPrefabGUID,
            string subPrefabHierarchyPathFromMainPrefab)
        {
            // Fetch the GameObject of the main prefab
            string mainPrefabPath = AssetDatabase.GUIDToAssetPath(mainPrefabGUID);
            if (string.IsNullOrEmpty(mainPrefabPath))
            {
                Debug.LogError($"[EraSDK] Invalid mainPrefabGUID: {mainPrefabGUID}");
                return;
            }

            GameObject mainPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(mainPrefabPath);
            if (mainPrefab == null)
            {
                Debug.LogError($"[EraSDK] Failed to load main prefab at path: {mainPrefabPath}");
                return;
            }

            // use the subPrefabHierarchyPathFromMainPrefab to find the gameobject in the main prefab
            GameObject subPrefabGameObject =
                mainPrefab.transform.Find(subPrefabHierarchyPathFromMainPrefab)?.gameObject;

            if (subPrefabGameObject == null)
            {
                Debug.LogError($"[EraSDK] Failed to find sub prefab in main prefab: {subPrefabFindPath}");
                
                // remove the link if the sub prefab is not found
                for (int i = _linkList.links.Count - 1; i >= 0; i--)
                {
                    SubPrefabLink link = _linkList.links[i];
                    if (link.subPrefabGUID == subPrefabGUID)
                    {
                        _linkList.links.RemoveAt(i);
                        Debug.LogWarning($"[EraSDK] Removed invalid sub-prefab link: {subPrefabGUID} with the index: {link.subPrefabFindPath}");
                        break;
                    }
                }

                return;
            }

            // Get the current subPrefab path in the asset database
            string subPrefabPath = AssetDatabase.GUIDToAssetPath(subPrefabGUID);
            if (string.IsNullOrEmpty(subPrefabPath))
            {
                Debug.LogError($"[EraSDK] Invalid subPrefabGUID: {subPrefabGUID}");
                return;
            }

            // Instantiate the object
            GameObject detachedChild = Object.Instantiate(subPrefabGameObject);
            detachedChild.name = subPrefabGameObject.name;

            // Get the existing sub prefab
            GameObject existingSubPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(subPrefabPath);
            if (existingSubPrefab == null)
            {
                Debug.LogError($"[EraSDK] Failed to load existing sub-prefab at path: {subPrefabPath}");
                Object.DestroyImmediate(detachedChild);
                return;
            }

            // Compare the detached sub-prefab and update the existing sub-prefab
            updateSubPrefab(detachedChild, existingSubPrefab);

            // Clean up the instance
            Object.DestroyImmediate(detachedChild);

            // Log the operation
            Debug.Log($"[EraSDK] Sub-prefab updated at: {subPrefabPath} from main prefab: {mainPrefabGUID}");
        }


        [MenuItem("GameObject/Create Sub-Prefab From Blender File", false, 0)]
        public static void CreateSubPrefab()
        {
            // Ensure a GameObject is selected in the scene
            if (Selection.activeGameObject == null)
            {
                Debug.LogError("[EraSDK] No GameObject selected! Please select a child object in the scene.");
                return;
            }

            GameObject selectedObject = Selection.activeGameObject;

            // Check if the selected object is part of a prefab instance
            GameObject prefabRoot = PrefabUtility.GetNearestPrefabInstanceRoot(selectedObject);
            if (prefabRoot == null)
            {
                Debug.LogError("[EraSDK] Selected object is not part of a prefab instance.");
                return;
            }

            // Get the name of the prefab root
            string prefabRootName = prefabRoot.name;

            // Search for the corresponding imported Blender asset in the Project
            string[] assetGuids = AssetDatabase.FindAssets($"{prefabRootName} t:Model"); // "t:Model" searches models
            if (assetGuids.Length == 0)
            {
                Debug.LogError($"[EraSDK] No imported Blender asset found with name: {prefabRootName}");
                return;
            }

            // Assume the first result is the correct one (adjust logic if needed)
            string assetPath = AssetDatabase.GUIDToAssetPath(assetGuids[0]);
            if (string.IsNullOrEmpty(assetPath))
            {
                Debug.LogError("[EraSDK] Failed to find asset path for the corresponding Blender asset.");
                return;
            }

            // Get the GUID of the asset
            string assetGuid = assetGuids[0];
            Debug.Log($"[EraSDK] Found Blender asset: {assetPath} (GUID: {assetGuid})");

            // Try to determine the asset path of the root prefab
            string directory = Path.GetDirectoryName(assetPath);

            // override the directory with the last directory path if any
            if (!string.IsNullOrEmpty(lastDirectoryPath))
            {
                directory = lastDirectoryPath;
            }

            // Suggest a prefab name based on the selected object
            string prefabName = selectedObject.name + ".prefab";

            // Save dialog to choose where to save the new prefab
            string savePath = EditorUtility.SaveFilePanelInProject(
                "Save Sub-Prefab",
                prefabName,
                "prefab",
                "Choose a location to save the sub-prefab.",
                directory
            );

            if (string.IsNullOrEmpty(savePath))
            {
                Debug.LogWarning("[EraSDK] Save operation canceled.");
                return;
            }

            // Update the last directory path
            lastDirectoryPath = Path.GetDirectoryName(savePath);

            // Detach the selected child from the Blender prefab
            GameObject detachedChild = Object.Instantiate(selectedObject);
            detachedChild.name = selectedObject.name;

            // Save the detached child as a new prefab
            PrefabUtility.SaveAsPrefabAssetAndConnect(detachedChild, savePath, InteractionMode.UserAction);

            // Clean up
            Object.DestroyImmediate(detachedChild);

            // Log the operation
            Debug.Log($"[EraSDK] Sub-prefab created at: {savePath}");

            string directoryPath = Path.GetDirectoryName(assetPath);

            if (directoryPath != null)
            {
                Debug.Log($"[EraSDK] Directory path: {directoryPath}");

                string cacheFilePath = Path.Combine(directoryPath, assetGuid + ".bspl");

                Debug.Log($"[EraSDK] Cache file path: {cacheFilePath}");

                if (File.Exists(cacheFilePath))
                {
                    // Load the existing JSON
                    string json = File.ReadAllText(cacheFilePath);

                    if (!string.IsNullOrEmpty(json))
                    {
                        // Deserialize JSON to the wrapper class
                        _linkList = JsonUtility.FromJson<SubPrefabLinkList>(json);
                    }
                    else
                    {
                        // Create a new list if the file is empty
                        _linkList = new SubPrefabLinkList();
                    }

                    // Add the new sub prefab link
                    SubPrefabLink newLink = new SubPrefabLink
                    {
                        mainPrefabGUID = assetGuid,
                        subPrefabFindPath = savePath,
                        subPrefabGUID = AssetDatabase.AssetPathToGUID(savePath),
                        subPrefabHierarchyPathFromMainPrefab =
                            HierarchyUtility.GetFullHierarchyPath(selectedObject.transform)
                    };
                    _linkList.links.Add(newLink);

                    // Serialize the updated list back to JSON
                    string newJson = JsonUtility.ToJson(_linkList, true);
                    File.WriteAllText(cacheFilePath, newJson);

                    Debug.Log($"[EraSDK] Sub-prefab link added to cache file: {cacheFilePath}");
                }
                else
                {
                    // Create a new file and list
                    _linkList = new SubPrefabLinkList();

                    SubPrefabLink newLink = new SubPrefabLink
                    {
                        mainPrefabGUID = assetGuid,
                        subPrefabFindPath = savePath,
                        subPrefabGUID = AssetDatabase.AssetPathToGUID(savePath),
                        subPrefabHierarchyPathFromMainPrefab =
                            HierarchyUtility.GetFullHierarchyPath(selectedObject.transform)
                    };
                    _linkList.links.Add(newLink);

                    // Serialize and save to the new file
                    string newJson = JsonUtility.ToJson(_linkList, true);
                    File.WriteAllText(cacheFilePath, newJson);

                    Debug.Log($"[EraSDK] Sub-prefab link added to new cache file: {cacheFilePath}");
                }
            }
            else
            {
                Debug.LogError("[EraSDK] Failed to determine directory path for cache file.");
            }
        }

        [MenuItem("GameObject/Relink Sub-Prefab", false, 0)]
        public static void RelinkSubPrefab()
        {
            /* promp a dialog to select the sub prefab to relink */
            string existingPrefabPath = EditorUtility.OpenFilePanel("Select Sub-Prefab", "", "prefab");
            
            if (string.IsNullOrEmpty(existingPrefabPath))
            {
                Debug.LogWarning("[EraSDK] Relink operation canceled.");
                return;
            }
            
            /* prompt a dialog to select the main prefab (must be a blender post processed prefab) */
            string mainPrefabPath = EditorUtility.OpenFilePanel("Select Main Prefab", "", "prefab");
            
            if (string.IsNullOrEmpty(mainPrefabPath))
            {
                Debug.LogWarning("[EraSDK] Relink operation canceled.");
                return;
            }
            
            /* get the GUID of the main prefab */
            string mainPrefabGUID = AssetDatabase.AssetPathToGUID(mainPrefabPath);
            
            /* get the GUID of the sub prefab */
            string subPrefabGUID = AssetDatabase.AssetPathToGUID(existingPrefabPath);
            
            /* load the main prefab into the memory */
            GameObject mainPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(mainPrefabPath);
            
            if (mainPrefab == null)
            {
                Debug.LogError($"[EraSDK] Failed to load main prefab at path: {mainPrefabPath}");
                return;
            }
            
        }


        /************************************** UPDATE CORE **************************************/
        /*
         * all the functions to update the sub prefab with the new datas from the new prefab
         */

        private static void updateSubPrefab(GameObject NewPrefabVersion, GameObject OldPrefabVersion)
        {
            // Load the old prefab contents for modification
            string oldPrefabPath = AssetDatabase.GetAssetPath(OldPrefabVersion);
            GameObject oldPrefabRoot = PrefabUtility.LoadPrefabContents(oldPrefabPath);
            
            // Navigate through the hierarchy of the new prefab
            traverseHierarchyRecursive(NewPrefabVersion, newGameObject =>
            {
                // Find the corresponding GameObject in the old prefab
                GameObject oldGameObject = findCorrespondingGameObject(newGameObject, oldPrefabRoot);

                if (oldGameObject == null)
                {
                    Debug.Log($"[EraSDK] GameObject not found in old prefab: {newGameObject.name}");

                    // Create a new GameObject in the old prefab
                    GameObject newGameObjectCopy = Object.Instantiate(newGameObject, oldPrefabRoot.transform);

                    // Get the parent path of the new GameObject
                    string parentRelativePath = HierarchyUtility.GetParentHierarchyPath(newGameObject.transform);

                    // Find the parent GameObject in the old prefab
                    GameObject parentGameObject = oldPrefabRoot.transform.Find(parentRelativePath)?.gameObject;
                    
                    // set the name of the object copy to the name of the new gameobject 
                    newGameObjectCopy.name = newGameObject.name;

                    if (parentGameObject != null)
                    {
                        // Set the parent to maintain hierarchy
                        newGameObjectCopy.transform.SetParent(parentGameObject.transform);
                    }
                    else
                    {
                        Debug.LogWarning($"[EraSDK] Parent GameObject not found for: {newGameObject.name}");
                    }
                }
                else
                {
                    
                    // Update components in the corresponding GameObject
                    if (newGameObject.GetComponent<MeshFilter>() != null)
                    {
                        updateMeshFilter(newGameObject.GetComponent<MeshFilter>(),
                            oldGameObject.GetComponent<MeshFilter>());
                    }

                    if (newGameObject.GetComponent<Transform>() != null)
                    {
                        updateTransform(newGameObject.GetComponent<Transform>(),
                            oldGameObject.GetComponent<Transform>());
                    }
                    

                    // Add more components as needed
                }
            });

            // Save the modified prefab
            PrefabUtility.SaveAsPrefabAsset(oldPrefabRoot, oldPrefabPath);

            // Unload the prefab to release memory
            PrefabUtility.UnloadPrefabContents(oldPrefabRoot);

            Debug.Log($"[EraSDK] Updated prefab saved: {oldPrefabPath}");
        }


        private static GameObject findCorrespondingGameObject(GameObject HierarchyObjectInNewVersion,
            GameObject OldPrefabVersion)
        {
            // find the gameobject in the hierarchy of the parent gameobject
            GameObject foundGameObject = null;

            // use HierarchUtility to get the full path of the gameobject
            string relativePath =
                HierarchyUtility.GetFullHierarchyPath(HierarchyObjectInNewVersion
                    .transform); // example of relative path: "ParentGameObject/ChildGameObject/ChildOfChildGameObject"

            // find the gameobject in the old prefab 
            foundGameObject = OldPrefabVersion.transform.Find(relativePath)?.gameObject;

            return foundGameObject;
        }


        private static void updateMeshFilter(MeshFilter newMeshFilter, MeshFilter oldMeshFilter)
        {
            // update the mesh filter with the new mesh but keep the material if assigned to the old mesh
            oldMeshFilter.sharedMesh = newMeshFilter.sharedMesh;
        }

        private static void updateTransform(Transform newTransform, Transform oldTransform)
        {

            if ((oldTransform.position != newTransform.position))
            {
                oldTransform.position = newTransform.position;
            }

            if ((oldTransform.rotation != newTransform.rotation))
            {
                oldTransform.rotation = newTransform.rotation;
            }

            if ((oldTransform.localScale != newTransform.localScale))
            {
                oldTransform.localScale = newTransform.localScale;
            }
        }


        private static void traverseHierarchyRecursive(GameObject ParentGameObject, Action<GameObject> action)
        {
            // traverse the hierarchy of the gameobject and update the sub prefab
            foreach (Transform child in ParentGameObject.transform)
            {
                // call the action on the child
                action(child.gameObject);

                // traverse the hierarchy of the child
                traverseHierarchyRecursive(child.gameObject, action);
            }
        }

        private static void DebugChildren(Transform parent, string prefix = "")
        {
            Debug.Log($"{prefix}{parent.name}");
            foreach (Transform child in parent)
            {
                DebugChildren(child, prefix + "  ");
            }
        }
    }
}