using System.IO;
using UnityEngine;

public class SanityEnvironnement
{
    public static string ModLibraryPath = Application.dataPath + "/Plugins/Editor/ABM/Integrity/APILibrary.lua";
    private static string _environnement;
    
    // load the lua file into a string to cache it
    public static void BuildEnvironnement()
    {
        _environnement = File.ReadAllText(ModLibraryPath);
    }
    
    // return the cached string
    public static string GetEnvironnement()
    {
        return _environnement;
    }
}