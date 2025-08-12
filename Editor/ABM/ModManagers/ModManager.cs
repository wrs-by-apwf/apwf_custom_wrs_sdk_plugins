using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using NLua;
using SDK.Templates;
using UnityEditor;
using UnityEngine;

namespace SDK.ModManagement
{
    public class ModManager
    {
        /// <summary>
        /// Store all Mods informations and dispatch the mod structure when needed
        /// </summary>
        private static string CacheLocation = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AirborneModding/NexteraSDK");
        private static Dictionary<string, Mod> _Mods = new Dictionary<string, Mod>();
        
        public static string[] retrieveModsList()
        {
            // create a new list
            string[] ModsNames = Array.Empty<string>(); 
            
            // get all the mods in the Mods directory
            string[] mods = Directory.GetDirectories(Application.dataPath + "/Mods/");
            
            // for each mod
            foreach (var mod in mods)
            {
                // get the mod name from the directory name
                string Modname = mod.Split('/').Last();
                
                // add the mod name to the list
                Array.Resize(ref ModsNames, ModsNames.Length + 1);
                ModsNames[ModsNames.Length - 1] = Modname;
            }
            
            // return the list
            return ModsNames;
        }
        
        public static List<string> retrieveScriptsList(string modname)
        {
            // create a new list
            List<string> ScriptsNames = new List<string>();
            
            // get all the scripts in the Scripts directory
            string[] scripts = Directory.GetFiles(Application.dataPath + "/Mods/" + modname, "*.lua", SearchOption.AllDirectories);
            
            // remove all mod.lua from the list
            scripts = scripts.Where(val => val != Application.dataPath + "/Mods/" + modname + "/mod.lua").ToArray();
            
            // for each script
            foreach (var script in scripts)
            {
                // get the true script name from the directory name
                var ToSplit = script.Replace("\\", "/");
                string Scriptname = ToSplit.Split('/').Last();

                // add the script name to the list
                ScriptsNames.Add(Scriptname);
            }
            
            // return the list
            return ScriptsNames;
        }
        
    }
}