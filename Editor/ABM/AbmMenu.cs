
using System.Diagnostics;
using Plugins.Editor.ABM.ModManagers.Sanity;
using SDK.Cameras;
using SDK.ModManagement;
using SDK.ModManagement.Forms;  
using SDK.Prefabs;
using UnityEditor;

namespace SDK
{
    internal class AbmMenu
    {
        [MenuItem("Savegames/Import Terrain")]
        public static void ShowSavegameToTerrainWindow() => TerrainImporter.SavegameTerrainToEditorTerrain();

        [MenuItem("Savegames/Export Terrain")]
        public static void ShowTerrainToSavegameWindow() => TerrainExporter.EditorTerrainToSavegameTerrain();
         
        // SMALL FEATURES 
        [MenuItem("Tools/Camera/View To Render Texture")]
        public static void AirborneCameraToRenderTexture() => CameraToRenderTexture.Capture();
        
        [MenuItem("Tools/prefabs/Remove missing mesh objects")]
        public static void AirborneRemoveMissingMesh() => PrefabAssetCleaner.CleanSelectedPrefabAsset();

        // WINDOWS MENU
        [MenuItem("Menus/Settings",false, 1)]
        public static void AirborneOpenSettingMenu() => AirborneMenuSettings.ShowWindow();
        
        [MenuItem("Menus/toolkit",false, 1)]
        public static void AirborneOpenToolMenu() => AirborneToolsMenu.ShowWindow();
        
        [MenuItem("Menus/Mods",false, 1)]
        public static void AirborneOpenModsMenu() => AirborneModsMenu.ShowWindow();
        
        [MenuItem("Menus/Bundles",false, 1)]
        public static void AirborneOpenBundlesMenu() => AirborneBundlesMenu.ShowWindow();
        
        //CREDITS
        [MenuItem("Credits/HR Innoways (default SDK)")]
        public static void HRCredits() => Process.Start("https://www.hr-innoways.com/de/home.html");

        [MenuItem("Credits/Jérôme (aka AntiPoney) (NextEra SDK)")]
        public static void AntiPoneyCredits()
        {
            Process.Start("https://github.com/AntiPoney");
            Process.Start("https://antiponey-workflow.eu/");
        } 
        
        //WEBSITES
        [MenuItem("Wikis/HR Innoways")]
        public static void HRWikiWebsite() => Process.Start("https://wiki.hr-innoways.com/");

        
        [MenuItem("Tools/Copy index", false, 1)]
        public static void copyIndex() => IndexTool.IndexButton();
    }
}
