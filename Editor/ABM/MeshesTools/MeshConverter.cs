using System.IO;
using UnityEditor;
using UnityEngine;


namespace SDK
{
    public class MeshConverter : MonoBehaviour
    {
        
        public static void BakeSelectedRoad(string WrittenName)
        {
            GameObject copyFromObject = Selection.activeGameObject;
            
            if (copyFromObject == null)
            {
                EditorUtility.DisplayDialog("Select an object", "You must select the object to bake first !", "OK");
                return;
            }
            
            
            if (copyFromObject.GetComponent<MeshFilter>() == null)
            {
                EditorUtility.DisplayDialog("Missing Mesh component", "the current object doesn't have MeshFilter Componenent !", "OK");
                return;
            }



            MeshFilter oldMeshFilter = copyFromObject.GetComponent<MeshFilter>();
            MeshRenderer oldMeshRenderer = copyFromObject.GetComponent<MeshRenderer>();
            
            GameObject newMeshObject = new GameObject();
            newMeshObject.AddComponent<MeshFilter>();
            newMeshObject.AddComponent<MeshRenderer>();
            newMeshObject.AddComponent<MeshCollider>();
            newMeshObject.name = WrittenName;
            
            Mesh newMesh = new Mesh();
            newMesh = Instantiate(oldMeshFilter.mesh);
            
            Material newMat = new Material(oldMeshRenderer.material.shader);
            newMat = Instantiate(oldMeshRenderer.sharedMaterial);
            
            // DIRECTORIES 
            string Dpath = EditorUtility.OpenFolderPanel("where do you want to save the files", "Assets/", "");
            if (Dpath.Length == 0)
            {
                return;
            }
            
            if (!Directory.Exists(Dpath))
                return;
            
            // PATHS
            string localPrefabPath = Dpath + WrittenName + ".prefab";
            localPrefabPath = AssetDatabase.GenerateUniqueAssetPath(localPrefabPath);
            
            string localMeshPath = Dpath + WrittenName + ".asset";
            localMeshPath = AssetDatabase.GenerateUniqueAssetPath(localMeshPath);
            
            string localMaterialPath = Dpath + WrittenName + ".mat";
            localMaterialPath = AssetDatabase.GenerateUniqueAssetPath(localMaterialPath);

            // CREATING THE MESH AND MAT
            AssetDatabase.CreateAsset( newMesh, localMeshPath);
            AssetDatabase.CreateAsset( newMat, localMaterialPath);
            AssetDatabase.SaveAssets();
            
            // ASSIGNING THE MESH AND MAP TO THE PREFAB
            Material Mat = (Material)AssetDatabase.LoadAssetAtPath(localMaterialPath, typeof(Material));
            Mesh Mesh = (Mesh)AssetDatabase.LoadAssetAtPath(localMeshPath, typeof(Mesh));

            newMeshObject.GetComponent<MeshFilter>().mesh = Mesh;
            newMeshObject.GetComponent<MeshRenderer>().sharedMaterial = Mat;
            newMeshObject.GetComponent<MeshCollider>().sharedMesh = Mesh;
            
            // CREATING THE PREFAB
            bool prefabSuccess;
            PrefabUtility.SaveAsPrefabAssetAndConnect(newMeshObject, localPrefabPath, InteractionMode.UserAction, out prefabSuccess);
            if (prefabSuccess)
                Debug.Log("Prefab was saved successfully");
            else
                Debug.Log("Prefab failed to save");
            
            
            // setting the road back to zero position 
            newMeshObject.AddComponent<OnCreateLuaScript>();

            OnCreateLuaScript LuaText = newMeshObject.GetComponent<OnCreateLuaScript>();

            LuaText.luaScript = "setPosition(id, 0 , 0, 0)";

        }
    }
}