using System;
using System.Collections.Generic;
using SDK.Browsers;
using SDK.Json;
using UnityEngine;

namespace SDK.Templates
{
    [Serializable]
    public class Mod
    {
        public ModData nxte
        {
            get => _nxte;
        }
        
        public string Path
        {
            get => _path;
            set => _path = value;
        }

        public string BundleName
        {
            get => _BundleName;
            set => _BundleName = value;
        }
        
        public string Modname
        {
            get => _modname;
            set => _modname = value;
        }

        public string Authors
        {
            get => _authors;
            set => _authors = value;
        }

        public Vector4 Version
        {
            get => _Version;
            set => _Version = value;
        }

        public string Title
        {
            get => _title;
            set => _title = value;
        }

        public string Description
        {
            get => _description;
            set => _description = value;
        }

        public string TargetGame
        {
            get => _TargetGame;
            set => _TargetGame = value;
        }

        public bool SupportMultiplayer
        {
            get => _supportMultiplayer;
            set => _supportMultiplayer = value;
        }
        
        public List<string> RootGetScripts()
        {
            _RootScripts = BrowserUtils.GetAllLuaFilesNameFromParentPath(_path);
            return _RootScripts;
        }
        
        public List<string> GetActivatedScripts()
        {
            return _Scripts;
        }
        
        public void addScript(string scriptname)
        {
            _Scripts.Add(scriptname);
        }
        
        public void RemoveScript(string scriptname)
        {
            _Scripts.Remove(scriptname);
        }
        
        public void RemoveAllScripts()
        {
            _Scripts = new List<string>();
        }

        private string _path;
        private ModData _nxte;
        
        
        private string _BundleName;
        private string _modname;
        private string _authors;
        private Vector4 _Version;
        private string _title;
        private string _description;
        private string _TargetGame;
        private bool _supportMultiplayer;
        
        private List<string> _Scripts = new List<string>();
        private List<string> _RootScripts = new List<string>();
    }
}