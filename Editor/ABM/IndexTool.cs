using UnityEditor;
using UnityEngine;

namespace SDK 
{
    public class IndexTool
    {
        public static void IndexButton()
        {
            string index = GetIndex(Selection.activeGameObject);
            Debug.Log((object) ("Index is: " + index + " (now in clipboard)"));
            EditorGUIUtility.systemCopyBuffer = index;
        }

        private static string GetIndex(GameObject go)
        {
            Transform parent = go.transform.parent;
            if ((Object) parent == (Object) null)
                return "";
            string index = IndexTool.GetIndex(parent.gameObject);
            return index == "" ? go.name : index + "/" + go.name;
        }
    }
}