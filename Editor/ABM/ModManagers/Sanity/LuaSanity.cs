using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NLua;
using UnityEditor;
using UnityEngine;

namespace Plugins.Editor.ABM.ModManagers.Sanity
{
    public class LuaSanity
    {
        // parse the text from a file with NKera lua parser and check for errors 
        public static bool Verify(string filePath)
        {
            // create a new lua parser
            Lua parser = new Lua();
            
            // add the lua standard library to the parser
            parser.LoadCLRPackage();
            
            // add the lua Mod library to the parser
            parser.DoString(SanityEnvironnement.GetEnvironnement());

            // add the print function to the Debug Log
            parser.RegisterFunction("print", null, typeof(Debug).GetMethod("Log", new[] { typeof(object) }));

            // parse the file within a try catch
            try
            {
                parser.DoFile(filePath);
            }
            catch (Exception e)
            {
                Debug.Log("Error while checking sanity of lua file : " + filePath);
                Debug.Log(e);
                return false;
            }
            
            
            
            // if we reach this point the file is valid
            return true;
        }
        
        // check all the lua files in all the Mods directory and subdirectories
        public static void VerifyAll()
        {
            int errorCount = 0;
            
            // get all the lua files in the Mods directory and subdirectories
            string[] luaFiles = Directory.GetFiles(Application.dataPath + "/Mods/", "*.lua", SearchOption.AllDirectories);
            
            // check each file
            foreach (var luaFile in luaFiles)
            {
                // check the sanity of the file
                if (!Verify(luaFile))
                {
                    errorCount++;
                }
            }
            
            // log the result
            Debug.Log("[Era] Lua Sanity, " + errorCount + " errors found in " + luaFiles.Length + " lua files");
            
        }

        
        // verify that all lua files in the bundles are valid
        public static void VerifyBundles()
        {
            
            // get all the bundles
            string[] allAssetBundleName = AssetDatabase.GetAllAssetBundleNames();
            
            // retrieve all the lua files in the bundles
            foreach (string BundleName in allAssetBundleName)
            {
                // get all the files in the bundle
                string[] allFilePaths = AssetDatabase.GetAssetPathsFromAssetBundle(BundleName);
                
                // filter the lua files
                string[] luaFiles = Array.FindAll(allFilePaths, path => path.EndsWith(".lua"));
                
                // check each file
                foreach (var luaFile in luaFiles)
                {
                    // check the sanity of the file
                    if (!Verify(luaFile))
                    {
                        Debug.Log("[Era] Lua Sanity, error found in " + luaFile + " in bundle " + BundleName);
                    }
                }
                
            }
        }
    }
}




/*
// get all the exclusions
            HashSet<string> _exclusions = new ObfuscatorExclusions().GetExclusions();
            
            // create a new HashSet for the Modified exclusions
            HashSet<string> modifiedExclusions = new HashSet<string>();
            
            // remove all special characters from the exclusions
            foreach (var exclusion in _exclusions)
            {
                Regex rgx = new Regex("[() \"'`]");
                string NewExclusion = rgx.Replace(exclusion, "");
                modifiedExclusions.Add(NewExclusion);
            }
            
            // add the exclusions to the parser (this will make the parser ignore the exclusions)
            foreach (var exclusion in modifiedExclusions)
            {
                parser.DoString("local " + exclusion + " = function() end");
            }
*/