
using SDK.Templates;
using UnityEngine;
using UnityEditor;

namespace SDK.ModManagement.Forms
{ 
    public class NewModForm : EditorWindow
    {
        private static string Rootpath = "";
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

        void OnGUI()
        {
            EditorGUILayout.LabelField("Mod name");
            modname = EditorGUILayout.TextField(modname);
            
            EditorGUILayout.LabelField("Mod Description");
            scroll = EditorGUILayout.BeginScrollView(scroll);
            moddesc = EditorGUILayout.TextArea(moddesc, GUILayout.Height(position.height - 100));
            EditorGUILayout.EndScrollView();
            
            EditorGUILayout.LabelField("Author(s)");
            authors = EditorGUILayout.TextField(authors);

            EditorGUILayout.LabelField("Version (ex:1.5.14.4)");
            EditorGUILayout.BeginHorizontal();
            versionX = EditorGUILayout.IntField(versionX);
            versionY = EditorGUILayout.IntField(versionY);
            versionZ = EditorGUILayout.IntField(versionZ);
            versionW = EditorGUILayout.IntField(versionW);
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.LabelField("Target Game");
            TargetGame = EditorGUILayout.TextField(TargetGame);
            
            SupportMultiplayer = EditorGUILayout.Toggle("Support Multiplayer", SupportMultiplayer);
            
            GUILayout.BeginHorizontal();

            if (GUILayout.Button("finish"))
            {
                Vector4 version = new Vector4(versionX, versionY, versionZ, versionW);
                compileModDatas();
                Close();
            }

            if (GUILayout.Button("Abort"))
                Close();
            
            GUILayout.EndHorizontal();
        }
 
        public static void ShowWindow()
        {
            GetWindow<NewModForm>("Mod Lua Form");
        }
        
        public static void compileModDatas()
        {
            Rootpath = EditorUtility.OpenFolderPanel("Select the parent folder of your mod", Application.dataPath, "");
            Debug.Log("cc");
            
            Mod mod = new Mod();
            mod.Authors = authors;
            mod.Modname = modname;
            mod.Description = moddesc;
            mod.Version = new Vector4(versionX, versionY, versionZ, versionW);
            mod.TargetGame = TargetGame;
            mod.SupportMultiplayer = SupportMultiplayer;
            
           // ModManager.AddMod(mod);
        }
    }
}