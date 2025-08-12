using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SDK

{
    public class AirborneMenuSettings : EditorWindow
    {
        public static void ShowWindow()
        {
            EditorWindow.GetWindow(typeof(AirborneMenuSettings), false, "SDK Settings");
        }

        private void OnGUI()
        {
            GUILayout.Label("Airborne Modding - Settings", EditorStyles.centeredGreyMiniLabel,
                GUILayout.MinHeight(50f));

            GUILayout.Label("Application Path : ", EditorStyles.boldLabel);
            EditorGUILayout.LabelField(Settings.AppPath, Array.Empty<GUILayoutOption>());
            if (GUILayout.Button("Select .exe", GUILayout.Height(20)))
                Manager.ChangeExePath();
            GUILayout.Space(10f);

            GUILayout.Label("WRS Path (MyGames) : ", EditorStyles.boldLabel);
            EditorGUILayout.LabelField(Settings.MyGamesPath, Array.Empty<GUILayoutOption>());
            
            if (GUILayout.Button("Change Folder", GUILayout.Height(20)))
                Manager.ChangeMyGamePath();

            GUILayout.Label("Dlls to inject Path : ", EditorStyles.boldLabel);
            EditorGUILayout.LabelField(Settings.DllPath, Array.Empty<GUILayoutOption>());
            
            if (GUILayout.Button("Change Folder", GUILayout.Height(20))) 
                Manager.ChangeDllPath();
            GUILayout.Space(10f);
            
            GUILayout.Label("SMI injector Path : ", EditorStyles.boldLabel);
            EditorGUILayout.LabelField(Settings.InjectorPath, Array.Empty<GUILayoutOption>());
            
            if (GUILayout.Button("Select .exe", GUILayout.Height(20)))
                Manager.ChangeInjectorPath();
            GUILayout.Space(10f);

            // add a button to save the settings
            if (GUILayout.Button("save paths", GUILayout.Height(30), GUILayout.Width(100)))
                Settings.SaveSettings();
        }

        public static AirborneMenuSettings active =>
            (AirborneMenuSettings)EditorWindow.GetWindow(typeof(AirborneMenuSettings));
    }
}