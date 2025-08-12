using UnityEngine;
using UnityEditor;

namespace SDK.Prefabs
{
    public class PrefabAssetCleaner
    {
        public static void CleanSelectedPrefabAsset()
        {
            // Get the selected object (it could be from the Project window or a scene instance)
            Object selected = Selection.activeObject;
            if (selected == null)
            {
                Debug.LogWarning("[PrefabAssetCleaner] No prefab asset selected.");
                return;
            }

            // Try to get a GameObject from the selection
            GameObject selectedGO = selected as GameObject;
            if (selectedGO == null)
            {
                Debug.LogError("[PrefabAssetCleaner] Selected asset is not a GameObject. Please select a valid prefab asset or instance.");
                return;
            }

            // Get the asset path from the selection
            string assetPath = AssetDatabase.GetAssetPath(selected);
            
            // If assetPath is empty, we might be dealing with a scene instance. Try to get its source asset.
            if (string.IsNullOrEmpty(assetPath))
            {
                GameObject prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(selectedGO);
                if (prefabAsset != null)
                {
                    assetPath = AssetDatabase.GetAssetPath(prefabAsset);
                }
            }

            if (string.IsNullOrEmpty(assetPath))
            {
                return;
            }

            // Load the prefab asset contents into memory
            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(assetPath);
            if (prefabRoot == null)
            {
                Debug.LogError("[PrefabAssetCleaner] Failed to load prefab asset contents.");
                return;
            }
            
            // Recursively remove GameObjects with missing meshes from the object to clean.
            RecursiveRemoveMissingMesh(prefabRoot);

            // Save the modified prefab asset and unload it from memory
            PrefabUtility.SaveAsPrefabAsset(prefabRoot, assetPath);
            PrefabUtility.UnloadPrefabContents(prefabRoot);

            Debug.Log("[PrefabAssetCleaner] prefab cleaned successfully!");
        }

        private static void RecursiveRemoveMissingMesh(GameObject go)
        {
            if (go == null)
                return;
            
            // if the gameobject is a prefab instance then don't do anything
            if (PrefabUtility.IsPartOfPrefabInstance(go))
            {
                Debug.Log("[PrefabAssetCleaner] Skipping prefab instance: " + go.name );
                return;
            }
                

            // Check if the GameObject has a MeshFilter but no mesh assigned.
            MeshFilter mf = go.GetComponent<MeshFilter>();
            if (mf != null && mf.sharedMesh == null)
            {
                Debug.Log("[PrefabAssetCleaner] Removing GameObject with missing mesh: " + go.name);
                Object.DestroyImmediate(go);
                return;
            }

            // Iterate backwards over children (safer when removing elements)
            for (int i = go.transform.childCount - 1; i >= 0; i--)
            {
                RecursiveRemoveMissingMesh(go.transform.GetChild(i).gameObject);
            }
        }
    }
}
