using UnityEngine;
using UnityEditor;

namespace SDK.ModManagement.Forms
{
    public class RenameBundleForm : EditorWindow
    {
        private static RenameBundleForm window;

        private static string _bundleName = string.Empty;
        private static string _NewbundleName = string.Empty;

        Vector2 scroll;


        void OnGUI()
        {
            GUILayout.Space(50);
            EditorGUILayout.LabelField($"renaming {_bundleName} :", EditorStyles.centeredGreyMiniLabel);
            
            GUILayout.Space(20);
            EditorGUILayout.LabelField("New Bundle Name : ");
            _NewbundleName = EditorGUILayout.TextField(_NewbundleName);
            Repaint();

            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(20);
            if (GUILayout.Button("Rename"))
            {
                BundlesManager.RenameBundle(_bundleName, _NewbundleName);
                Close();
            }
            
            if (GUILayout.Button("Abort"))
            {
                Close();
            }
            EditorGUILayout.EndHorizontal();
        }

        public static RenameBundleForm Create(string bundleName)
        {
            _bundleName = bundleName;
            _NewbundleName = bundleName; // initialize the new name with the old one to ease the renaming
            window = CreateInstance<RenameBundleForm>();
            window.titleContent.text = $"{bundleName} Renaming";
            window.maxSize = new Vector2(300, 600);
            window.minSize = new Vector2(200, 200);
            
            window.ShowUtility();
            return window;
        }
    }
}