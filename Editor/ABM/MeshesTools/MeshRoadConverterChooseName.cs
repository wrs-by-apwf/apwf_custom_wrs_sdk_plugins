using System.Reflection;
using UnityEngine;
using UnityEditor;

namespace SDK 
{ 
    public class MeshRoadConverterChooseName : EditorWindow
    {
        public static string editorWindowText = "Choose the object name : ";
        private static string inputText = "";

        void OnGUI()
        {
            inputText = EditorGUILayout.TextField(editorWindowText, inputText);
            
            GUILayout.BeginHorizontal();

            if (GUILayout.Button("convert"))
            {
                MeshConverter.BakeSelectedRoad(inputText); 
                Close();
            }
 
            if (GUILayout.Button("Abort"))
                Close();
            
            GUILayout.EndHorizontal();
            GUILayout.Space(10f);
        }
 
        public static void create()
        {
            GameObject copyFromObject = Selection.activeGameObject;
            
            if (copyFromObject == null)
            {
                EditorUtility.DisplayDialog("Select an object", "You must select the object to bake first !", "OK");
                return;
            }
            
            MeshRoadConverterChooseName window = CreateInstance<MeshRoadConverterChooseName>();
            window.ShowUtility();
        }
    }
}