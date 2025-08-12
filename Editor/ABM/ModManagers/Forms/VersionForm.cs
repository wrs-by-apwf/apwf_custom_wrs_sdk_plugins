
using System;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEditor;

namespace SDK.ModManagement.Forms
{ 
    public class modVersion
    {
        public string c1;
        public string c2;
        public string c3;
        public string c4;
    }
    public class VersionForm : EditorWindow
    {
        private string inputText = "";
        private bool AutoUpdate = true;
        private bool lastAutoUpdate = true;
        private string bundleName = "noBundle.unity3d";
        
        private string oldVersion = String.Empty;
        private int oldTag = 0;
        
        private modVersion newComputedVersion;
        private modVersion newVersion;
        private int NewTag = 0;
        
        private bool isUpdated = false;
        private static VersionForm window;
        
        private string[] versionCharacters = new []{ "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };
        private string[] versionTags = new []{ "alpha", "beta", "internal", "release", "private", "public", "dev", "test", "stable", "unstable", "final", "pre-release", "post-release", "pre-alpha", "post-alpha", "pre-beta", "post-beta", "pre-dev", "post-dev", "pre-test", "post-test", "pre-stable", "post-stable", "pre-unstable", "post-unstable", "pre-final", "post-final" };
        
        private static Action _onCloseCallback;
        
        public static VersionForm Create(Action onCloseCallback)
        {
            _onCloseCallback = onCloseCallback;
            window = CreateInstance<VersionForm>();
            window.titleContent.text = "Auto-Versioning";
            window.maxSize = new Vector2(500, 130);
            window.minSize = new Vector2(500, 130);
            return window;
        }
        
        void OnDestroy()
        {
            _onCloseCallback?.Invoke();
        }
        
        void OnGUI()
        {
            EditorGUILayout.LabelField("the version will be updated for " + bundleName, EditorStyles.boldLabel);
            
            // if the auto-update is checked, disable the manual input but if it unchecked enable it and use the computed version as the new version
            if (AutoUpdate.Equals(true))
            {
                newVersion = newComputedVersion;
            }
            
            GUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Current Version : " + oldVersion);
            EditorGUILayout.LabelField("new Version : " + versionTags[NewTag] + "-" + newVersion.c1 + "." + newVersion.c2 + "." + newVersion.c3 + "." + newVersion.c4);
            GUILayout.EndHorizontal();
            GUILayout.Space(10f);
            
            GUILayout.BeginHorizontal();
            NewTag = EditorGUILayout.Popup(NewTag, versionTags);
            AutoUpdate = EditorGUILayout.Toggle("auto-update", AutoUpdate);
            GUILayout.EndHorizontal();
            GUILayout.Space(10f);

            EditorGUI.BeginDisabledGroup(AutoUpdate);
            GUILayout.BeginHorizontal();
            newVersion.c1 = EditorGUILayout.TextField(newVersion.c1);
            newVersion.c2 = EditorGUILayout.TextField(newVersion.c2);
            newVersion.c3 = EditorGUILayout.TextField(newVersion.c3);
            newVersion.c4 = EditorGUILayout.TextField(newVersion.c4);
            GUILayout.EndHorizontal();
            EditorGUI.EndDisabledGroup();

            
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("update") || Settings.AlwaysUpdateVersions)
            {
                AutoVersioning.UpdateModVersion(bundleName, oldVersion, versionTags[NewTag] + "-" + newVersion.c1 + "." + newVersion.c2 + "." + newVersion.c3 + "." + newVersion.c4);
                Close();
            }
 
            if (GUILayout.Button("don't update"))
                Close();
            
            GUILayout.EndHorizontal();
            GUILayout.Space(10f);
        }

        public void SetNShow(string Hbundlename, string CurrentVersion)
        {
            bundleName = Hbundlename;
            
            // save the older version to show it
            oldVersion = CurrentVersion;
            
            // make sure the version respect the following format : "versionTag-{int/character}.{int/character}.{int/character}.{int/character}" (if not we brute set it to "dev-0.0.0.0")
            CurrentVersion = ValidateOrSetDefault(CurrentVersion);
            
            // Extract the version tag and components
            (string vtag, string[] characters) = ExtractVersionComponents(CurrentVersion);

            if (characters == null || string.IsNullOrEmpty(vtag))
            {
                Debug.Log("[Era][AutoVersioning] Failed to extract version components or tag.");
                return;
            }
            
            // get the tag index
            NewTag = Array.IndexOf(versionTags, vtag);

            // Create a new version string by auto-incrementing
            newComputedVersion = AutoIncrementVersion(characters);
            
            // by default set the new version to the computed version but keep the new computed version also in case the user unchecked the auto-update
            newVersion = newComputedVersion;
            
            // show the dialog
            window.ShowUtility();
        }
        
        string ValidateOrSetDefault(string version)
        {
            // Define the regex pattern for the desired format
            string pattern = @"^(" + string.Join("|", versionTags) + @")-(\w{2})\.(\w{2})\.(\w{2})\.(\w{2})$";

            // Check if the input string matches the format
            if (Regex.IsMatch(version, pattern))
            {
                Debug.Log("Version found matches the format");
                return version; // Valid format, return the input
            }

            // If the input doesn't match, return the default value
            Debug.Log("Version found doesn't match the format");
            return "dev-00.00.00.00";
        }
        
        private (string versionTag, string[] characters) ExtractVersionComponents(string version)
        {
            // Define regex to capture version tag and components
            string pattern = @"^(" + string.Join("|", versionTags) + @")-(\w{2})\.(\w{2})\.(\w{2})\.(\w{2})$";

            Match match = Regex.Match(version, pattern);
            if (match.Success)
            {
                string versionTag = match.Groups[1].Value;
                string[] components = new[]
                {
                    match.Groups[2].Value.ToUpper(),
                    match.Groups[3].Value.ToUpper(),
                    match.Groups[4].Value.ToUpper(),
                    match.Groups[5].Value.ToUpper()
                };
                return (versionTag, components);
            }

            return (null, null); // Return null values if extraction fails
        }

        private modVersion AutoIncrementVersion(string[] characters)
        {
            // new version incrementation (00.00.00.00) (characters contain "00", "00", "00", "00")
            for (int i = characters.Length - 1; i >= 0; i--)
            {
                if (int.TryParse(characters[i], out int result))
                {
                    if (result < 99)
                    {
                        string outResult = (result + 1).ToString();
                        
                        // If the number is less than 10, add a leading zero
                        characters[i] = outResult.Length == 1 ? "0" + outResult : outResult;
                        break;
                    }
                    else
                    {
                        // If the number is 99, set it to 0 and continue the loop
                        characters[i] = "00";
                    }
                }
                else
                {
                    if (!characters[i].Equals("ZZ"))
                    {
                        characters[i] = versionCharacters[Array.IndexOf(versionCharacters, characters[i]) + 1] + versionCharacters[0];
                        break;
                    }
                    else
                    {
                        // If the character is "zz", set it to "aa" and continue the loop
                        characters[i] = "AA";
                    }

                    
                }
            }
            

            // Rebuild the new version string
            return new modVersion
            {
                c1 = characters[0],
                c2 = characters[1],
                c3 = characters[2],
                c4 = characters[3]
            };
        }
        
    }
}