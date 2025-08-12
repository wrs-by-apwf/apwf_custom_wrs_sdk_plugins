using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SDK.ModManagement;
using UnityEditor;
using UnityEngine;

namespace SDK
{
    public class ModBuilder
    {
        private static AssetBundleManifest _manifest;
        private static string ModDirectory = Environment.CurrentDirectory + "/Mods/";

        public static void BuildSelections(MOD_BUILD_MODE _buildMod, AssetBundleBuild[] buildMap)
        {
            
            /* handle obfuscation */
            if (Settings.ObfuscateLua)
            {
                
                // obfuscate for each bundle and set the new assets paths
                foreach (var key in buildMap)
                {
                    Debug.Log("[Era] Obfuscating bundle : " + key.assetBundleName);
                    
                    // obfuscate the lua files for this bundle
                    string[] NewAssetNames = ObfuscationManager.ObfuscateBundle(key.assetNames);
                    
                    // set the new asset names
                    buildMap[buildMap.ToList().IndexOf(key)].assetNames = NewAssetNames;
                }
            }
            
            /* handle minifying (if we obfuscate the bundle, the minifier is always and direclty done within the obfuscation scripts) */
            if (Settings.MinifyLua && !Settings.ObfuscateLua)
            {
                // minify for each bundle and set the new assets paths
                foreach (var key in buildMap)
                {
                    Debug.Log("[Era] Minifying lua Scripts for bundle : " + key.assetBundleName);
                    
                    // minify the lua files for this bundle
                    string[] NewAssetNames = TextMinifier.MinifyBundle(key.assetNames, key.assetBundleName);
                    
                    // set the new asset names
                    buildMap[buildMap.ToList().IndexOf(key)].assetNames = NewAssetNames;
                }
            }
            
            

            if (_buildMod == MOD_BUILD_MODE.DEBUG)
            {
                BuildSelectionsUncompressed(buildMap);
            }
            else
            {
                BuildSelectionsNormal(buildMap);
            }
        }


        public static void BuildSelectionsNormal(AssetBundleBuild[] buildMap)
        {
            try
            {
                // Build the bundle map
                _manifest = BuildPipeline.BuildAssetBundles(ModDirectory, buildMap, BuildAssetBundleOptions.None,
                    (BuildTarget)5);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

            // LET USER KNOW
            Debug.Log((object)"[Era] [Build Successful] " + DateTime.Now.ToString("t"));

            // check if copy is not needed 
            if (!Settings.AutoCopyMods)
            {
                Manager.OnBuildModsFinished();
                return;
            }

            // if needed, we copy them
            CopyMods();
        }

        public static void BuildSelectionsUncompressed(AssetBundleBuild[] buildMap)
        {
            try
            {
                // Build the bundle map
                _manifest = BuildPipeline.BuildAssetBundles(ModDirectory, buildMap,
                    BuildAssetBundleOptions.UncompressedAssetBundle, (BuildTarget)5);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

            // LET USER KNOW
            Debug.Log((object)"[Era] [Build Successful]");


            // check if copy is not needed 
            if (!Settings.AutoCopyMods)
            {
                Manager.OnBuildModsFinished();
                return;
            }

            // if needed, we copy them
            CopyMods();
        }

        public static void BuildAllMods(MOD_BUILD_MODE mode)
        {
            if (!Directory.Exists(ModDirectory))
                Directory.CreateDirectory(ModDirectory);

            try
            {
                // ACTIVE BUILD
                _manifest = BuildPipeline.BuildAssetBundles(ModDirectory, (BuildAssetBundleOptions)mode,
                    (BuildTarget)5);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

            // LET USER KNOW
            Debug.Log((object)"[Era] [Build Successful]");

            if (!Settings.AutoCopyMods)
            {
                Manager.OnBuildModsFinished();
                return;
            }

            CopyMods();
        }

        public static void CopyMods()
        {
            string path1 = Environment.CurrentDirectory + "/Mods/";
            string path2 = Settings.MyGamesPath + "mods/";


            if (!Directory.Exists(path1))
                Directory.CreateDirectory(path1);

            if (!Directory.Exists(path2))
                Directory.CreateDirectory(path2);

            foreach (string bundle in _manifest.GetAllAssetBundles())
            {
                try
                {
                    FileUtil.ReplaceFile(path1 + bundle, path2 + bundle);
                }
                catch (Exception ex)
                {
                    EditorUtility.DisplayDialog("something weird happened",
                        "Couldn't copy the mod: " + bundle + "\n Check manually for any errors", "Ok");
                    throw ex;
                }
            }

            Manager.OnBuildModsFinished();
        }
    }
}