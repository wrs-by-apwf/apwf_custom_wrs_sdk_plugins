
using SDK.Templates;
using UnityEditor;
using File = System.IO.File;

namespace SDK.Generators
{
    public class ModGenerators
    {
        public static void GenerateModLua(Mod mod)
        {
            string TempScriptsContent = "";

            foreach (var Script in mod.GetActivatedScripts())
            {
                TempScriptsContent = TempScriptsContent + @"
                " + "\"" + TempScriptsContent + "\"" + @",
                ";
            }

            string ModLua = @"
return {
	author              = " + "\"" + mod.Authors + "\"" + @",
    version             = " + "\"" + mod.Version + "\"" + @",
    title               = " + "\"" + mod.Title + "\"" + @",
    description         = " + "\"" + mod.Description + "\"" + @",
    targetGame          = " + "\"" + mod.TargetGame + "\"" + @",
    supportsMultiplayer = " + "\"" + mod.SupportMultiplayer + "\"" + @",
    scripts             = { 
        " + "\"" + TempScriptsContent + "\"" + @",
    },
};";

            ModLua = ModLua.Trim();



            // prevent modification of already written mod.lua
            if (File.Exists(mod.Path))
            {
                EditorUtility.DisplayDialog("Something went wrong",
                    "the mod lua is already existing for this mod, if you wish to modify the mod lua try \"lua->re-generate mod.lua\" ",
                    "ok");
                return;
            }
            
            // create the new mod lua file
            string modluaPath = mod.Path + "/mod.lua";
            File.WriteAllText(modluaPath, ModLua);

            
            // DISCLAIMER, script below may not be usefull as the meta file isn't changed
            // always re-assign the bundle to the mod.lua 
            //var importer = AssetImporter.GetAtPath(modluaPath);
            //importer.assetBundleName = bundleName;
        }

        /// <summary>
        /// Regenerate the mod.lua for the current Mod in context
        /// </summary>
        public static void RegenerateModLua()
        {
            
        }
    }
}