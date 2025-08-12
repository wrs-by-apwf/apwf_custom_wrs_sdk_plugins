using System;
using System.IO;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;


namespace SDK
{
    public class Settings
    {
        private static bool _autoCopyMods = true;
        private static bool _startGameOnBuild = false;
        private static bool _alwaysUpdateVersions = false;
        private static bool _obfuscateLua = false;
        private static bool _minifyLua = false;
        private static string _selectedMod = "";

        private static bool last_showMods = true;
        private static bool last_autoCopyMods = true;
        private static bool last_startGameOnBuild = false;
        private static bool last_alwaysUpdateVersions = false;
        private static bool last_obfuscateLua = false;
        private static bool last_minifyLua = false;
        private static string last_selectedMod = "";
        
        private static  string _myGamesPath = string.Empty;
        
        private static string _appPath = string.Empty;
        
        public static string persistentDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "/AirborneModding/SDK/";

        private static  string _SplineObjectPrefix = "ConvertedSpline_";
        private static  string _RoadConversionObjectPrefix = "ConvertedRoad_";
        private static  bool _AddPrefixToSpline = true;
        private static  bool _AddPrefixToRoads = true;
        
        private static string _DllPath = string.Empty;
        
        private static string _injectorPath = string.Empty;

        public static  bool AutoCopyMods
        {
            get => _autoCopyMods;
            set => _autoCopyMods = value;
        }

        public static  bool StartGameOnBuild
        {
            get => _startGameOnBuild;
            set => _startGameOnBuild = value;
        }

        public static  bool AlwaysUpdateVersions
        {
            get => _alwaysUpdateVersions;
            set => _alwaysUpdateVersions = value;
        }

        public static  bool ObfuscateLua
        {
            get => _obfuscateLua;
            set => _obfuscateLua = value;
        }

        public static  bool MinifyLua
        {
            get => _minifyLua;
            set => _minifyLua = value;
        }

        public static  string SelectedMod
        {
            get => _selectedMod;
            set => _selectedMod = value;
        }

        public static  bool LastShowMods
        {
            get => last_showMods;
            set => last_showMods = value;
        }

        public static  bool LastAutoCopyMods
        {
            get => last_autoCopyMods;
            set => last_autoCopyMods = value;
        }

        public static  bool LastStartGameOnBuild
        {
            get => last_startGameOnBuild;
            set => last_startGameOnBuild = value;
        }

        public static  bool LastAlwaysUpdateVersions
        {
            get => last_alwaysUpdateVersions;
            set => last_alwaysUpdateVersions = value;
        }

        public static  bool LastObfuscateLua
        {
            get => last_obfuscateLua;
            set => last_obfuscateLua = value;
        }

        public static  bool LastMinifyLua
        {
            get => last_minifyLua;
            set => last_minifyLua = value;
        }

        public static  string LastSelectedMod
        {
            get => last_selectedMod;
            set => last_selectedMod = value;
        }

        public static  string MyGamesPath
        {
            get => _myGamesPath;
            set => _myGamesPath = value;
        }

        public static  string AppPath
        {
            get => _appPath;
            set => _appPath = value;
        }

        public static  string SplineObjectPrefix
        {
            get => _SplineObjectPrefix;
            set => _SplineObjectPrefix = value;
        }

        public static  string RoadConversionObjectPrefix
        {
            get => _RoadConversionObjectPrefix;
            set => _RoadConversionObjectPrefix = value;
        }

        public static  bool AddPrefixToSpline
        {
            get => _AddPrefixToSpline;
            set => _AddPrefixToSpline = value;
        }

        public static  bool AddPrefixToRoads
        {
            get => _AddPrefixToRoads;
            set => _AddPrefixToRoads = value;
        }
        
        public static  string DllPath
        {
            get => _DllPath;
            set => _DllPath = value;
        }
        
        public static  string InjectorPath
        {
            get => _injectorPath;
            set => _injectorPath = value;
        }
       // create a public function to retrieve any settings from "_settings"

        /*public static void CheckPathSanity()
        {
            if (!File.Exists(AppPath))
            {
                string path =
                    "D:\\SteamLibrary\\steamapps\\common\\Winter Resort Simulator Season 2\\WinterResortSimulator_Season2.exe";
                AppPath = path.Replace("\\", "/");
            }
        }*/
        
        public static void Update()
        {
            // if the settings have changed since last update call saveSettings()
            if (last_autoCopyMods != _autoCopyMods ||
                last_startGameOnBuild != _startGameOnBuild || last_alwaysUpdateVersions != _alwaysUpdateVersions ||
                last_obfuscateLua != _obfuscateLua || last_minifyLua != _minifyLua || last_selectedMod != _selectedMod)
            {
                SaveSettings();
                last_autoCopyMods = _autoCopyMods;
                last_startGameOnBuild = _startGameOnBuild;
                last_alwaysUpdateVersions = _alwaysUpdateVersions;
                last_obfuscateLua = _obfuscateLua;
                last_minifyLua = _minifyLua;
                last_selectedMod = _selectedMod;
            }
        }

        public static packedSetting packSettings()
        {
            packedSetting settings = new packedSetting();
            
            settings.AutoCopyMods = _autoCopyMods;
            settings.StartGameOnBuild = _startGameOnBuild;
            settings.AlwaysUpdateVersions = _alwaysUpdateVersions;
            settings.ObfuscateLua = _obfuscateLua;
            settings.MinifyLua = _minifyLua;
            settings.SelectedMod = _selectedMod;
            settings.MyGamesPath = _myGamesPath;
            settings.AppPath = _appPath;
            settings.SplineObjectPrefix = _SplineObjectPrefix;
            settings.RoadConversionObjectPrefix = _RoadConversionObjectPrefix;
            settings.AddPrefixToSpline = _AddPrefixToSpline;
            settings.AddPrefixToRoads = _AddPrefixToRoads;
            settings.LastAutoCopyMods = last_autoCopyMods;
            settings.LastStartGameOnBuild = last_startGameOnBuild;
            settings.LastAlwaysUpdateVersions = last_alwaysUpdateVersions;
            settings.LastObfuscateLua = last_obfuscateLua;
            settings.LastMinifyLua = last_minifyLua;
            settings.LastSelectedMod = last_selectedMod;
            settings.LastShowMods = last_showMods;
            settings.DllPath = DllPath;
            settings.InjectorPath = InjectorPath;
            
            return settings;
        }

        public static void unpackSettings(packedSetting PackSettings)
        {
            _autoCopyMods = PackSettings.AutoCopyMods;
            _startGameOnBuild = PackSettings.StartGameOnBuild;
            _alwaysUpdateVersions = PackSettings.AlwaysUpdateVersions;
            _obfuscateLua = PackSettings.ObfuscateLua;
            _minifyLua = PackSettings.MinifyLua;
            _selectedMod = PackSettings.SelectedMod;
            _myGamesPath = PackSettings.MyGamesPath;
            _appPath = PackSettings.AppPath;
            _SplineObjectPrefix = PackSettings.SplineObjectPrefix;
            _RoadConversionObjectPrefix = PackSettings.RoadConversionObjectPrefix;
            _AddPrefixToSpline = PackSettings.AddPrefixToSpline;
            _AddPrefixToRoads = PackSettings.AddPrefixToRoads;
            last_autoCopyMods = PackSettings.LastAutoCopyMods;
            last_startGameOnBuild = PackSettings.LastStartGameOnBuild;
            last_alwaysUpdateVersions = PackSettings.LastAlwaysUpdateVersions;
            last_obfuscateLua = PackSettings.LastObfuscateLua;
            last_minifyLua = PackSettings.LastMinifyLua;
            last_selectedMod = PackSettings.LastSelectedMod;
            last_showMods = PackSettings.LastShowMods;
            DllPath = PackSettings.DllPath;
            InjectorPath = PackSettings.InjectorPath;
        }

        public static void init()
        {
            // make sure the persistent data path exists
            if (!Directory.Exists(persistentDataPath))
            {
                Directory.CreateDirectory(persistentDataPath);
            }
            
            // debug
            Debug.Log("[EraSDK] Settings Loaded");

            // add the update function to the editor update
            EditorApplication.update += Update;
            
            // make the settings file exist
            if (!File.Exists(persistentDataPath + "/ABM_SDK_Settings.json"))
            {
                SaveSettings();
                return;
            }

            // load the settings using newtonsoft json
            object rawSettings = File.ReadAllText(persistentDataPath + "/ABM_SDK_Settings.json");
            
            // prevent nulls or empty json
            if (rawSettings == null || rawSettings.ToString() == "" || rawSettings.ToString() == "{}")
            {
                // debug
                Debug.Log("[Era] Settings are empty");
                return;
            }
            
            // unpack the settings
            unpackSettings(JsonConvert.DeserializeObject<packedSetting>(rawSettings.ToString()));
        }

        public static void SaveSettings()
        {
            // show to the user 
            Debug.Log("[Era] Settings Saved");
            
            // pack the settings first
            object packedSettings = packSettings();

            // save the settings in the my games path folder using newtonsoft json
            File.WriteAllText(persistentDataPath + "/ABM_SDK_Settings.json", JsonConvert.SerializeObject(packedSettings));
        }
    }

    public class packedSetting
    {
        public bool AutoCopyMods;
        public bool StartGameOnBuild;
        public bool AlwaysUpdateVersions;
        public bool ObfuscateLua;
        public bool MinifyLua;
        public string SelectedMod;
        public string MyGamesPath;
        public string AppPath;
        public string SplineObjectPrefix;
        public string RoadConversionObjectPrefix;
        public bool AddPrefixToSpline;
        public bool AddPrefixToRoads;
        public bool LastAutoCopyMods;
        public bool LastStartGameOnBuild;
        public bool LastAlwaysUpdateVersions;
        public bool LastObfuscateLua;
        public bool LastMinifyLua;
        public string LastSelectedMod;
        public bool LastShowMods;
        public string DllPath;
        public string InjectorPath;
    }
}