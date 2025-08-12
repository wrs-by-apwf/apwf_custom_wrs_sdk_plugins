using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class ObfuscationManager
{
    // use the internal obfuscation exclusions 
    public static readonly string CustomExclusionPath = Application.dataPath + "/Plugins/Obfuscation/CustomExclusion.json";
    
    public static void CreateCustomExclusionFile()
    { 
        // create the file if it does not exist
        if (!File.Exists(CustomExclusionPath))
        {
            // write a json table with a "exemple"
            string customExclusionContent = "[ \"exclusionExemple1\", \"exclusionExemple2\", \"exclusionExemple3\" ]";
            File.WriteAllText(CustomExclusionPath, customExclusionContent);
        }
    }

    public static string[] ObfuscateBundle(string[] allAssetsPath)
    {
        // create a new lua obfuscator
        LuaObfuscatorPro obfuscator = new LuaObfuscatorPro();

        // get all the lua files registered in allAssetsPath
        var luaFiles = allAssetsPath.Where(path => path.EndsWith(".lua")).ToArray();

        // obfuscate each file 
        foreach (var luaFile in luaFiles)
        {
            // for debug only obfuscate the first file
            if (luaFile != luaFiles[2]) goto skip;

            obfuscator.ObfuscateFile(luaFile, Path.GetFileName(luaFile));

            skip: ;
        }

        // remove the original lua files from all assets path
        allAssetsPath = allAssetsPath.Where(path => !path.EndsWith(".lua")).ToArray();

        // add back the obfuscated lua files to the allAssetsPath
        var obfuscatedLuaFiles = luaFiles.Select(path => path.Replace(Path.GetFileName(path), "obf_" + Path.GetFileName(path))).ToArray();

        // merge the two arrays
        allAssetsPath = allAssetsPath.Concat(obfuscatedLuaFiles).ToArray();

        // return the all the assets to be built
        return allAssetsPath;
    }
}