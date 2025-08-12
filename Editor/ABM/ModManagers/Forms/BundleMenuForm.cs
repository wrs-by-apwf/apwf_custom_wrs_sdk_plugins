using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace SDK.ModManagement.Forms
{
    public class BundleMenuForm : EditorWindow
    {
        private static BundleMenuForm window;

        private static string _ModName = string.Empty;

        Vector2 scroll;


        void OnGUI()
        {
            GUILayout.Space(50);
            EditorGUILayout.LabelField($"All shortcuts for {_ModName} :", EditorStyles.centeredGreyMiniLabel);

            GUILayout.Space(20);

            scroll = EditorGUILayout.BeginScrollView(scroll);
            
            if (GUILayout.Button("[Safe] Rename Bundle"))
            {
                RenameBundleForm.Create(_ModName);
            }
            
            if (GUILayout.Button("Delete Bundle"))
            {
                BundlesManager.RemoveBundle(_ModName);
            }
            
            

            EditorGUILayout.EndScrollView();
        }

        public static BundleMenuForm Create(string modname)
        {
            window = CreateInstance<BundleMenuForm>();
            window.titleContent.text = "Mod Bundle Management";
            window.maxSize = new Vector2(200, 1000);
            window.minSize = new Vector2(200, 200);

            // show the dialog
            _ModName = modname;
            window.ShowUtility();
            return window;
        }
    }
}