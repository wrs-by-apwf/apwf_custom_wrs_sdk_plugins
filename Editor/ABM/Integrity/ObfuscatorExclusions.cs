using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

public class ObfuscatorExclusions
{
        public string AllExclusionsPath = Application.dataPath + "/Plugins/Editor/ABM/Integrity/Exclusions/";
        private HashSet<string> _exclusions;

        
        // create new exclusions and hash set when the class is created
        public ObfuscatorExclusions()
        {
                _exclusions = new HashSet<string>();
                ReadExclusions();
        }

        private void ReadExclusions()
        {
                // define the result string
                string allExclusions = "";
        
        
                // Get all file names in the folder
                string[] fileNames = Directory.GetFiles(AllExclusionsPath);
        
                // remove all files that are not json
                fileNames = fileNames.Where(path => path.EndsWith(".json")).ToArray();
        
                foreach (string fileName in fileNames)
                {
                        Debug.Log("[Era] LuaObfuscatorPro, reading exclusions from : " + fileName);

                        var content = JsonConvert.DeserializeObject<List<string>>(File.ReadAllText(fileName));

                        // if it's an API exclusion, get the filename and add it to the exclusion list
                        if (fileName.Contains("API.json"))
                        {
                                string TrueFileName = fileName.Replace(AllExclusionsPath, "");
                                TrueFileName = TrueFileName.Replace("API.json", "");
                
                                foreach (var exclusion in content)
                                {
                                        Debug.Log($"added a new exclusion : {TrueFileName}.{exclusion}");
                                        allExclusions += TrueFileName + "." + exclusion + ",";
                                }

                                goto completeFile;
                        }
            
                        foreach (var exclusion in content)
                        {
                                Debug.Log($"added a new exclusion from {fileName} : {exclusion}");
                                allExclusions += exclusion + ",";
                        }
            
                        completeFile: ;
                }
                
                // parse the exclusions into HashSet for fast lookup
                _exclusions = new HashSet<string>(allExclusions.Split(','));
        }
        
        public HashSet<string> GetExclusions()
        {
                return _exclusions;
        }
        
        
        
}