using System;
using SDK.ModManagement;
using SDK.ModManagement.Forms;
using UnityEditor;
using UnityEngine;

namespace SDK
{
    public class AirborneBundlesMenu : EditorWindow
    {

        [SerializeField] public bool autoCopyMods = true;

        public static void ShowWindow()
        {
            EditorWindow.GetWindow(typeof(AirborneBundlesMenu), false, "SDK Bundles");
        }

        private void OnGUI()
        {
            GUILayout.Label("Airborne Modding - Bundles", EditorStyles.centeredGreyMiniLabel, GUILayout.MinHeight(50f));

            GUILayout.Space(20f);

            GUILayout.Space(20f);

            /*
             list all the bundles in the assetDatabase
            for each bundle, display a button with the bundle name
             when the button is clicked, open a new window with the bundle details 
             */
            GUILayout.Label("All Bundles by dataBase :", EditorStyles.boldLabel);
            foreach (var bundleName in AssetDatabase.GetAllAssetBundleNames())
            {
                string trimmedBundleName = bundleName.Replace(".unity3d", "");
                
                if (GUILayout.Button(trimmedBundleName))
                {
                    // open a new window with the mod 
                    BundleMenuForm.Create(bundleName);
                }
            }
            
        }

        public static AirborneBundlesMenu active => (AirborneBundlesMenu)EditorWindow.GetWindow(typeof(AirborneBundlesMenu));

        protected void OnEnable()
        {
            JsonUtility.FromJsonOverwrite(
                EditorPrefs.GetString("AirborneBundlesMenu", JsonUtility.ToJson((object)this, false)), (object)this);
        }

        protected void OnDisable() =>
            EditorPrefs.SetString("AirborneBundlesMenu", JsonUtility.ToJson((object)this, false));
    }
}