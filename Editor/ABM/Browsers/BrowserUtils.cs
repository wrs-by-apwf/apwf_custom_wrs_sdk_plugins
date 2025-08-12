 
using System.Collections.Generic;
using System.IO;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace SDK.Browsers
{
    public class BrowserUtils
    {
        public static void PingPath(string path)
        {
            Object obj = AssetDatabase.LoadAssetAtPath(path, typeof(Object));
            EditorUtility.FocusProjectWindow();
            EditorGUIUtility.PingObject(obj);
        }
        
        public static FileInfo[] GetAllFilesFromParentPath(string path)
        {
            DirectoryInfo parentFolder = new DirectoryInfo(path);
            FileInfo[] Allfiles = parentFolder.GetFiles("*", SearchOption.AllDirectories);

            return Allfiles;
        }
        
        public static List<string> GetAllLuaFilesNameFromParentPath(string path)
        {
            List<string> ScriptsInMod = new List<string>();

            foreach (var file in GetAllFilesFromParentPath(path))
            {
                if (file.FullName.Contains(".lua"))
                {
                    ScriptsInMod.Add(file.FullName);
                }
            }


            return ScriptsInMod;
        }
    }
}