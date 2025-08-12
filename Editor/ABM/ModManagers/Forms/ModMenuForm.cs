using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace SDK.ModManagement.Forms
{
    public class ModMenuForm : EditorWindow
    {
        private static ModMenuForm window;

        private static string _bundleName = string.Empty;

        Vector2 scroll;


        void OnGUI()
        {
            GUILayout.Space(50);
            EditorGUILayout.LabelField($"All shortcuts for {_bundleName} :", EditorStyles.centeredGreyMiniLabel);

            GUILayout.Space(20);

            scroll = EditorGUILayout.BeginScrollView(scroll);
            
            if (GUILayout.Button("Rename Bundle"))
            {
                RenameBundleForm.Create(_bundleName);
            }
            
            

            EditorGUILayout.EndScrollView();
        }

        public static ModMenuForm Create(string modname)
        {
            window = CreateInstance<ModMenuForm>();
            window.titleContent.text = "Mod Bundle Management";
            window.maxSize = new Vector2(200, 1000);
            window.minSize = new Vector2(200, 200);

            // show the dialog
            _bundleName = modname;
            window.ShowUtility();
            return window;
        }
    }
}