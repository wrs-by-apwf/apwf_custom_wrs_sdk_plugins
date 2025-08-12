using System.IO;
using NLua;
using UnityEditor;
using UnityEngine;

namespace SDK
{
    public class Init
    {

        [InitializeOnLoadMethod]
        public static void RetrieveSettings()
        {
            Debug.Log("[Era] Initializing Settings Manager");
            Settings.init();
        }

        [InitializeOnLoadMethod]
        public static void ReadConfigOnLaunch()
        {
            Debug.Log("[Era] Init Read Config");
            ConfigManager.ReadConfig();
        }
        
        [InitializeOnLoadMethod]
        public static void CheckModNxteFiles()
        {
            //Debug.Log("[Era] nxte Assets Sanity Check");
        }

        [InitializeOnLoadMethod]
        public static void SettingPathSanity()
        {
            //Settings.CheckPathSanity();
        }
        
        [InitializeOnLoadMethod]
        public static void InitSanityLuaEnv()
        {
            SanityEnvironnement.BuildEnvironnement();
        }
        
        [InitializeOnLoadMethod]
        public static void ObfuscationCustomExclusion()
        {
            ObfuscationManager.CreateCustomExclusionFile();
        }
    }
}