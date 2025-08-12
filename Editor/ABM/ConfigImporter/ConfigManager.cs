using UnityEngine;
using System.IO;
using NLua;
using Exception = System.Exception;

namespace SDK
{
    public class ConfigManager : MonoBehaviour
    {
        public static bool disableWorkshopMod;
        public static bool disableLegacyWorkshopMod;
        public static bool disableLocalMods;
        
        
        public static void ReadConfig()
        {
            NLua.Lua reader = new NLua.Lua();
            var ConfigContent = File.ReadAllText(Settings.MyGamesPath + "/config.lua");
            ConfigContent = ConfigContent.Replace("return", "ConfigRoot =");
            
            reader.DoString(ConfigContent);
            
            string enableSteamMods = reader.GetString("ConfigRoot.enableSteamMods");
            string enableLegacySteamMods = reader.GetString("ConfigRoot.enableLegacySteamMods");
            string enableLocalMods = reader.GetString("ConfigRoot.enableLocalMods");

            if (enableSteamMods == "True")
            {
                disableWorkshopMod = false;
            }
            else
            {
                disableWorkshopMod = true;
            }
            
            if (enableLegacySteamMods == "True")
            {
                disableLegacyWorkshopMod = false;
            }
            else
            {
                disableLegacyWorkshopMod = true;
            }
            
            if (enableLocalMods == "True")
            {
                disableLocalMods = false;
            }
            else
            {
                disableLocalMods = true;
            }

            Debug.Log("Config.lua was loaded. New values are set");
        }
        
        
        public static void WriteConfig()
        {
            string pathName = Settings.MyGamesPath + "/config.lua";

            string enableSteamMods;
            string enableLegacySteamMods;
            string enableLocalMods;

            if (disableWorkshopMod)
            {
                enableSteamMods = "false";
            }
            else
            {
                enableSteamMods = "true";
            }
            
            if (disableLegacyWorkshopMod)
            {
                enableLegacySteamMods = "false";
            }
            else
            {
                enableLegacySteamMods = "true";
            }
            
            if (disableLocalMods)
            {
                enableLocalMods = "false";
            }
            else
            {
                enableLocalMods = "true";
            }

            string ConfigContent = @"
return {               
	enableSteamMods = " + enableSteamMods + @",
	enableLegacySteamMods = " + enableLegacySteamMods + @",
	enableLocalMods = " + enableLocalMods + @",
};
            ";

            ConfigContent = ConfigContent.Trim();

            // CONVERT TO LUA
            try {
                File.WriteAllText(pathName, ConfigContent);
            } catch(Exception e) {
                Debug.LogError(e);
                return;
            }
            
            Debug.Log("[Config.lua] New settings saved");
        }
    }
}