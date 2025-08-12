using System;
using SDK.ModManagement;
using SDK.ModManagement.Forms;
using UnityEditor;
using UnityEngine;

namespace SDK
{
    public class AirborneModsMenu : EditorWindow
    {
        public static void ShowWindow()
        {
            EditorWindow.GetWindow(typeof(AirborneModsMenu), false, "SDK Mods");
        }

        private void OnGUI()
        {
            GUILayout.Label("Airborne Modding - Mods", EditorStyles.centeredGreyMiniLabel, GUILayout.MinHeight(50f));

            GUILayout.Space(20f);

            // add shortcut to create mod using forms
            GUILayout.Label("Extra :", EditorStyles.boldLabel);
            if (GUILayout.Button("Create new Mod"))
            {
                //NewModForm.Create();
            }

            GUILayout.Space(20f);

            /*
             list all the mods in the Mods folder using ModManager.retrieveModsList()
            for each mod, display a button with the mod name
             when the button is clicked, open a new window with the mod details 
             */
            GUILayout.Label("All Mods by Folders :", EditorStyles.boldLabel);
            foreach (var mod in ModManager.retrieveModsList())
            {
                if (GUILayout.Button(mod))
                {
                    // open a new window with the mod 
                    ModMenuForm.Create(mod);
                }
            }
            
        }

        public static AirborneModsMenu active => (AirborneModsMenu)EditorWindow.GetWindow(typeof(AirborneModsMenu));

        protected void OnEnable()
        {
            JsonUtility.FromJsonOverwrite(
                EditorPrefs.GetString("AirborneModsMenu", JsonUtility.ToJson((object)this, false)), (object)this);
        }

        protected void OnDisable() =>
            EditorPrefs.SetString("AirborneModsMenu", JsonUtility.ToJson((object)this, false));
    }
}