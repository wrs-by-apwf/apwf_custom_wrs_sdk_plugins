using System.IO;
using UnityEditor;
using UnityEngine;

public class BundlesManager
{
    public static void RenameBundle(string oldName, string newName)
    {
        // if the bundle name is the same, abort
        if (oldName == newName)
        {
            Debug.Log("Bundle name is the same, aborting");
            return;
        }
        
        // advertise the variables
        Debug.Log("Renaming " + oldName + " to " + newName);
        
        // get all the assets within the bundle
        string[] assets = AssetDatabase.GetAssetPathsFromAssetBundle(oldName);
        
        // if there is no asset, advertise it
        if (assets.Length == 0)
        {
            Debug.Log("No assets found for " + oldName);
            return;
        }
        
        // for each asset, assign the new bundle name
        foreach (var asset in assets)
        {
            // advertise the change
            Debug.Log("Asset " + asset + " moved to " + newName);
            
            AssetImporter.GetAtPath(asset).assetBundleName = newName;
        }
        
        // force delete the old bundle with assetDatabase
        AssetDatabase.RemoveAssetBundleName(oldName, true);
        
        // advertise the change
        Debug.Log("Bundle " + oldName + " deleted");
    }
    
    public static void RemoveBundle(string bundleName)
    {
        // if the bundle name is nil or empty, abort
        if (bundleName == null || bundleName == string.Empty)
        {
            Debug.Log("Bundle name is nil or empty, aborting");
            return;
        }
        
        // force delete the old bundle with assetDatabase
        AssetDatabase.RemoveAssetBundleName(bundleName, true);
        
        // advertise the change
        Debug.Log("Bundle " + bundleName + " deleted");
    }
}