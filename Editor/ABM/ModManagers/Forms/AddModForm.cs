using System.Reflection;
using UnityEngine;
using UnityEditor;

namespace SDK.ModManagement.Forms
{ 
    public class AddModForm : EditorWindow
    {
        public static void Convert(string RootFolderPath)
        {
            
        } 
        
        
        private static string modname = "";
        private static string moddesc = "";
        private static string authors = "";
        private static int versionX = 0;
        private static int versionY = 0;
        private static int versionZ = 0;
        private static int versionW = 0;
        private static string TargetGame = "WRS-S2";
        private static bool SupportMultiplayer = true;
        Vector2 scroll;
        
        private static readonly Vector2 MinSize = new Vector2(300, 600);
        
        

        void OnGUI()
        {
            
        }
 
        public static void ShowWindow()
        {
            GetWindow<AddModForm>("Add Mod Form");
        }
    }
}