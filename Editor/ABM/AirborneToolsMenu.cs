
using System;
using SDK.ModManagement;
using SDK.ModManagement.Forms;
using UnityEditor;
using UnityEngine;

namespace SDK
{
  public class AirborneToolsMenu : EditorWindow
  {
    [SerializeField] 
    private static bool LastDisableWorkshopMods = ConfigManager.disableWorkshopMod;
    [SerializeField] 
    private static bool LastDisableLegacySteamMods = ConfigManager.disableLegacyWorkshopMod;
    [SerializeField] 
    private static bool LastDisableLocalMods = ConfigManager.disableLocalMods;

    
    

    public static void ShowWindow()
    {
      EditorWindow.GetWindow(typeof (AirborneToolsMenu), false, "SDK Tools");
    }

    private void OnGUI()
    {
      GUILayout.Label("Airborne Modding - Tools", EditorStyles.centeredGreyMiniLabel, GUILayout.MinHeight(50f));

      GUILayout.Label("Builds :", EditorStyles.boldLabel);
      
      GUILayout.BeginHorizontal();
      
      if (GUILayout.Button("Fast" ))
          ModBuilder.BuildAllMods(MOD_BUILD_MODE.DEBUG);
      if (GUILayout.Button("Release"))
          ModBuilder.BuildAllMods(MOD_BUILD_MODE.RELEASE);
      
      GUILayout.EndHorizontal();
      if (GUILayout.Button("By Bundle"))
        ModBuildForm.ShowWindow(MOD_BUILD_MODE.DEBUG);
      GUILayout.Space(10f);
      
      GUILayout.Label("WinterResortSimulator.exe :", EditorStyles.boldLabel);
      
      GUILayout.BeginHorizontal();
        if (GUILayout.Button("Start",  GUILayout.Height(20)))
          Manager.LaunchWRS();
        if (GUILayout.Button("Restart",  GUILayout.Height(20)))
          Manager.RestartWRS();
        if (GUILayout.Button("Open Log File", GUILayout.Height(20)))
          Manager.OpenLog();
      GUILayout.EndHorizontal();
      
      GUILayout.Space(10f);
      GUILayout.Label("Config :", EditorStyles.boldLabel);
      if (GUILayout.Button("Refresh", GUILayout.Height(15), GUILayout.Width(75)))
      {
        ConfigManager.ReadConfig();
        LastDisableWorkshopMods = ConfigManager.disableWorkshopMod;
        LastDisableLegacySteamMods = ConfigManager.disableLegacyWorkshopMod;
        LastDisableLocalMods = ConfigManager.disableLocalMods;
      }
      
      ConfigManager.disableWorkshopMod = EditorGUILayout.Toggle ("Disable Workshop Mods", ConfigManager.disableWorkshopMod);
      ConfigManager.disableLegacyWorkshopMod = EditorGUILayout.Toggle("Disable Legacy Workshop Mods", ConfigManager.disableLegacyWorkshopMod);
      ConfigManager.disableLocalMods = EditorGUILayout.Toggle("Disable Local Mods", ConfigManager.disableLocalMods);

      if ((ConfigManager.disableWorkshopMod != LastDisableWorkshopMods) || (ConfigManager.disableLegacyWorkshopMod != LastDisableLegacySteamMods) || (ConfigManager.disableLocalMods != LastDisableLocalMods))
      {
        if (GUILayout.Button("Apply Changes", GUILayout.Height(20)))
        {
          ConfigManager.WriteConfig();
        }
      }


      GUILayout.Space(10f);
      GUILayout.Label("Build Settings :", EditorStyles.boldLabel);
      Settings.AutoCopyMods = EditorGUILayout.Toggle("Auto-Copy to Mods folder", Settings.AutoCopyMods, Array.Empty<GUILayoutOption>());
      Settings.AlwaysUpdateVersions = EditorGUILayout.Toggle("Always Update Versions", Settings.AlwaysUpdateVersions, Array.Empty<GUILayoutOption>());
      Settings.StartGameOnBuild = EditorGUILayout.Toggle("Launch WRS on Build", Settings.StartGameOnBuild, Array.Empty<GUILayoutOption>());
      
      GUILayout.Space(10f);
      GUILayout.Label("Obfuscation Settings :", EditorStyles.boldLabel);
      Settings.ObfuscateLua = EditorGUILayout.Toggle("Obfuscate .lua on Builds", Settings.ObfuscateLua, Array.Empty<GUILayoutOption>());
      Settings.MinifyLua = EditorGUILayout.Toggle("minify .lua on Builds", Settings.MinifyLua, Array.Empty<GUILayoutOption>());

    }

    public static AirborneToolsMenu active => (AirborneToolsMenu) EditorWindow.GetWindow(typeof (AirborneToolsMenu));

    protected void OnEnable()
    {
      JsonUtility.FromJsonOverwrite(EditorPrefs.GetString("AirborneToolsMenu", JsonUtility.ToJson((object) this, false)), (object) this);
    }

    protected void OnDisable() => EditorPrefs.SetString("AirborneToolsMenu", JsonUtility.ToJson((object) this, false));
  }
}
