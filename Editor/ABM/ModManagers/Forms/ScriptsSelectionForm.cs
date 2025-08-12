using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace SDK.ModManagement.Forms
{ 
    public class ScriptsSelectionForm : EditorWindow
    {
        private static ScriptsSelectionForm window;
        
        private static string _ModName = string.Empty;
        private static List<string> _Scripts = new List<string>();
        private static Dictionary<string, bool> _SelectedScripts = new Dictionary<string, bool>();
        
        Vector2 scroll;


        void OnGUI()
        {
            GUILayout.Space(50);
            EditorGUILayout.LabelField($"All Scripts available for {_ModName} :", EditorStyles.centeredGreyMiniLabel);
            
            GUILayout.Space(20);

            scroll = EditorGUILayout.BeginScrollView(scroll);
            foreach (string scriptName in _Scripts)
            {
                bool retbool;
                if (!_SelectedScripts.TryGetValue(scriptName, out retbool))
                {
                    if (retbool == false)
                    {
                        _SelectedScripts.Add(scriptName, false);
                    }
                    else
                    {
                        _SelectedScripts.Remove(scriptName);
                    }
                }
                    
                _SelectedScripts[scriptName] = EditorGUILayout.Toggle(scriptName.Replace(".lua", ""), _SelectedScripts[scriptName]);
            }
            EditorGUILayout.EndScrollView();
        }
 
        public static ScriptsSelectionForm Create(string modname)
        {
            window = CreateInstance<ScriptsSelectionForm>();
            window.titleContent.text = "Scripts Management";
            window.maxSize = new Vector2(200, 1000);
            window.minSize = new Vector2(200, 200);
            
            // show the dialog
            _ModName = modname;
            _Scripts = ModManager.retrieveScriptsList(modname);
            window.ShowUtility();
            return window;
        }
    }
}