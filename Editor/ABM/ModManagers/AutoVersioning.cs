using System;
using UnityEngine;
using UnityEngine.Windows;
using SDK.Json;
using UnityEditor;
using File = System.IO.File;
using NLua;

namespace SDK.ModManagement
{
    public class AutoVersioning
    {
        public static void UpdateModVersion(string bundleName, string oldVersion, string version)
        {
            
            // if the bundle Name is empty, stop here
            if (bundleName == "" || bundleName == String.Empty || bundleName == null)
            {
                Debug.Log("[Era][AutoVersioning] , bundleName is empty");
                return;
            }
            
            // if the old version or the new version is empty, stop here
            if (oldVersion == "" || version == "" || oldVersion == String.Empty || version == String.Empty || oldVersion == null || version == null)
            {
                Debug.Log("[Era][AutoVersioning] , oldVersion or version is empty");
                return;
            }
            
            // get mod path in the asset bundle with the corresponding bundle name
            string[] bundleAssets = AssetDatabase.GetAssetPathsFromAssetBundle(bundleName);

            // get the mod.lua in the asset bundle
            string modLuaPath = "";
            foreach (string asset in bundleAssets)
            {
                if (asset.Contains("mod.lua"))
                {
                    modLuaPath = asset;
                    break;
                }
            }

            // read the mod.lua file
            string modLua = File.ReadAllText(modLuaPath);

            // replace the old version with the new version
            modLua = modLua.Replace(oldVersion, version);

            // write the new mod.lua file
            File.WriteAllText(modLuaPath, modLua);
        }


        // read the version of the mod from the mod.lua file
        public static string GetModVersion(string bundleName)
        {
            // get mod path in the asset bundle with the corresponding bundle name
            string[] bundleAssets = AssetDatabase.GetAssetPathsFromAssetBundle(bundleName);

            // get the mod.lua in the asset bundle
            string modLuaPath = String.Empty;
            foreach (string asset in bundleAssets)
            {
                if (asset.Contains("mod.lua"))
                {
                    modLuaPath = asset;
                    break;
                }
            }

            // if the .lua file is empty stop here
            if (modLuaPath == String.Empty)
            {
                Debug.Log("[Era][AutoVersioning] mod.lua not found in bundle " + bundleName);
                return string.Empty;
            }

            // Read the mod.lua file using NLua
            Lua lua = new Lua();
            
            // create a new global bool "is_SDK_Processing" in the VM to help the script not execute in editor mode
            lua["is_SDK_Processing"] = true;

            // Execute the Lua file
            object result = lua.DoFile(modLuaPath);

            // Check if the Lua file returned a table
            if (result != null && result is object[] returnedValues && returnedValues.Length > 0)
            {
                // The Lua script should return a table
                var modTable = returnedValues[0] as LuaTable;
                if (modTable != null && modTable["version"] != null)
                {
                    string version = modTable["version"].ToString();
                    return version;
                }
            }
            return String.Empty;
        }
    }
}