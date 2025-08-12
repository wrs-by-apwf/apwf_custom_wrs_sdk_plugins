using System.Collections;
using System.Collections.Generic;
using SDK.ModManagement;
using UnityEngine;
using UnityEditor;

namespace SDK.ModManagement.Forms
{ 
    public class ModBuildForm : EditorWindow
    {

        private static AssetBundleBuild[] _buildMap;
        private static MOD_BUILD_MODE _buildmodText;
        
        private static Dictionary<string, bool> _SelectedMods = new Dictionary<string, bool>();
        
        Vector2 scroll;
        private static readonly Vector2 MinSize = new Vector2(300, 600);
        
        private static int _OpenDialogs = 0;
        
        
        
        public void PrepareVersionUpdate()
        {
            bool AllVersionsUpdated = false;
            
            foreach (var modname in _SelectedMods)
            {
                if (modname.Value.Equals(true))
                {
                    _OpenDialogs++;
                    VersionForm modal = VersionForm.Create(() => { _OpenDialogs--; CheckAllDialogsClosed(); });
                    
                    modal.SetNShow(modname.Key, AutoVersioning.GetModVersion(modname.Key));
                }
            }
        }

        public void CheckAllDialogsClosed()
        {
            if (_OpenDialogs == 0)
            {
                Debug.Log("All dialogs closed");
                PrepareBuildMap();
                ModBuilder.BuildSelections(_buildmodText, _buildMap);
                Close();
            }
        }



        public static void PrepareBuildMap()
        {
            int IntToBuild = 0;
            int buildInt = 0;

            foreach (var modname in _SelectedMods)
            {
                if (modname.Value.Equals(true))
                {
                    IntToBuild++;
                }
            }

            Debug.Log("int to build : " + IntToBuild);
            
            _buildMap = new AssetBundleBuild[IntToBuild];
            
            foreach (var modname in _SelectedMods)
            {
                if (modname.Value.Equals(true))
                {
                    Debug.Log("[Era][Build] added  : " + modname.Key + " into the build map with the int : " + buildInt); 
                    _buildMap[buildInt].assetNames = AssetDatabase.GetAssetPathsFromAssetBundle(modname.Key);
                    _buildMap[buildInt].assetBundleName = modname.Key;
                    buildInt++;
                }
            }
        }

        void OnGUI()
        {
            GUILayout.Space(50);
            EditorGUILayout.LabelField("Select the bundles to build", EditorStyles.centeredGreyMiniLabel);
            
            GUILayout.Space(20);



            foreach (string AssetBundleName in AssetDatabase.GetAllAssetBundleNames())
            {
                bool retbool;
                if (!_SelectedMods.TryGetValue(AssetBundleName, out retbool))
                {
                    if (retbool == false)
                    {
                        _SelectedMods.Add(AssetBundleName, false);
                    }
                    else
                    {
                        _SelectedMods.Remove(AssetBundleName);
                    }
                }
                    
                _SelectedMods[AssetBundleName] = EditorGUILayout.Toggle(AssetBundleName.Replace(".unity3d", ""), _SelectedMods[AssetBundleName]);
            }
            
            GUILayout.Space(20);
            
            GUILayout.BeginHorizontal();

            if (GUILayout.Button("Build"))
            {
                PrepareVersionUpdate();
            }

            if (GUILayout.Button("Abort"))
                Close();

            if (GUILayout.Button("Switch Mode"))
            {
                if (_buildmodText == MOD_BUILD_MODE.DEBUG)
                {
                    _buildmodText = MOD_BUILD_MODE.RELEASE;
                }
                else
                {
                    _buildmodText = MOD_BUILD_MODE.DEBUG;
                }
            }
            GUILayout.EndHorizontal();
            EditorGUILayout.LabelField("Build Mode : " + _buildmodText);
        }
 
        public static void ShowWindow(MOD_BUILD_MODE mod)
        {
            _buildmodText = mod;
            GetWindow<ModBuildForm>("Builds Tool");
        }
    }
}