using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using System.Text.RegularExpressions;

public class LuaObfuscatorPro
{
    private Dictionary<string, string> _obfuscationMap = new Dictionary<string, string>();
    private string _previousMatch = string.Empty;
    private HashSet<string> _exclusions;
    
    // by default all lua files are level 0, each time we find a parentheze we add 1 to the level and each time we find a closing parentheze we remove 1 from the level 
    private int _analyzisLevel = 0;
    private Dictionary<int, Dictionary<string, string>> _obfuscationMapByLevel = new Dictionary<int, Dictionary<string, string>>();

    tools toolkit = new tools();

    public LuaObfuscatorPro()
    {
        // read the exclusions when we start obfuscating
        Debug.Log("[Era] LuaObfuscatorPro, getting exclusions");
        _exclusions = new ObfuscatorExclusions().GetExclusions();
    }
    
    public void ObfuscateFile(string filePath, string fileName)
    {
        // read the file lines
        string[] code = File.ReadAllLines(filePath);
        
        // remove all the space at the beginning of each line
        code = code.Select(line => line.TrimStart()).ToArray();
        
        // remove each lines followed by --
        code = code.Where(line => !line.StartsWith("--")).ToArray();

        // get the obfuscated Content
       string obfCode = ObfuscateContent(string.Join("\n", code));
        
        // write the file into a special folder
        var obfuscatedPath = filePath.Replace(fileName, "obf_" + fileName);
        var obfuscatedDirectory = Path.GetDirectoryName(obfuscatedPath);
        
        // make sure the directory exists
        if (!Directory.Exists(obfuscatedDirectory)) {
            Directory.CreateDirectory(obfuscatedDirectory);
        }
        
        // write the new file
        File.WriteAllText(obfuscatedPath, obfCode);
        
        // assign the same asset bundle from the original file
        /*var importer = AssetImporter.GetAtPath(obfuscatedPath);
        importer.assetBundleName = AssetImporter.GetAtPath(filePath).assetBundleName;*/
    }

    public string ObfuscateKeyword(string keyword)
    {
        // generate a new obfuscated name with 6 random characters (from a random string)
        var obfuscatedName = toolkit.RandomString(12);
        _obfuscationMap[keyword] = obfuscatedName;
 
        return obfuscatedName;
    }

    public string ObfuscateIdentifier(string identifier, bool lookForExclusion)
    {
        // if the identifier is an exclusion and not a local variable, we return it
        if (lookForExclusion && _exclusions.Contains(identifier))
        {
            return identifier;
        }

        // if the identifier is obfuscated in the current analyzis level, we return it (this is for local variables in blocks)
        if (_obfuscationMapByLevel[_analyzisLevel].ContainsKey(identifier))
        {
            return _obfuscationMapByLevel[_analyzisLevel][identifier];
        }
        
        // otherwise if the identifier is obfuscated in the main obfuscation map, we return it
        if (_obfuscationMap.ContainsKey(identifier))
        {
            return _obfuscationMap[identifier];
        }

        // otherwise we obfuscate the identifier
        return ObfuscateKeyword(identifier);
    }

    public string ObfuscateContent(string code)
    {

        string pattern = @"(?<multilinecomment>--\[\[.*?--\]\])|(?<comment>--[^\r\n]*)|(?<string>\"".*?\""|'.*?')|(?<number>\b\d+\b)|(?<identifier>\b[a-zA-Z_][a-zA-Z_0-9]*\b)|(?<symbol>[{}()\[\];.,:])";
        // Collect all replacements here
        var replacements = new List<(int Start, int Length, string Replacement)>();
        

        foreach (Match match in Regex.Matches(code, pattern))
        {
            if (match.Groups["identifier"].Success)
            {
                string identifier = match.Groups["identifier"].Value;
                string obfuscatedIdentifier = string.Empty;
                
                // if the previous match is local, we can obfuscate the next identifier without looking for the exclusions
                if (_previousMatch != String.Empty && _previousMatch == "local")
                {
                    obfuscatedIdentifier = ObfuscateIdentifier(identifier, false);
                }
                else
                {
                    obfuscatedIdentifier = ObfuscateIdentifier(identifier, true);
                }
                
                // if the identifier is any of lua new block keywords we add one level to the analyzis
                if (identifier == "function" || identifier == "if" || identifier == "for" || identifier == "while" || identifier == "repeat" || identifier == "do")
                {
                    _analyzisLevel++;
                }
                // if the identifier is any of lua end block keywords we remove one level to the analyzis
                else if (identifier == "end" || identifier == "until")
                {
                    // remove the level from the obfuscation map
                    _obfuscationMapByLevel.Remove(_analyzisLevel);
                    
                    // update the logic counter 
                    _analyzisLevel--;

                    // if the analyzis level is negative, we throw error 
                    if (_analyzisLevel < 0)
                    {
                        throw new Exception("[Era] LuaObfuscatorPro, analyzis level is negative, check your code for any problems");
                    }
                }
                
                // mark the identifier with the obfuscated one
                replacements.Add((match.Index, match.Length, obfuscatedIdentifier));
                
                // always save the identifier for the next match
                _previousMatch = match.Groups["identifier"].Value;
            }
            else if (match.Groups["symbol"].Success)
            {
                // if the match is an symbol therefore the next match will not have local in front of it 
                _previousMatch = String.Empty;
                
                // if the match is a parenthese, we need to update the level of the analyzis
                if (match.Groups["symbol"].Value == "(")
                {
                    _analyzisLevel++;
                }
                else if (match.Groups["symbol"].Value == ")")
                {
                    _analyzisLevel--;
                }
            }
            else if (match.Groups["number"].Success)
            {
                // if the match is an number therefore the next match will not have local in front of it 
                _previousMatch = String.Empty;
            }
            else if (match.Groups["comment"].Success || match.Groups["multilinecomment"].Success)
            {
                // Mark the comment for removal
                replacements.Add((match.Index, match.Length, ""));
            }
            
            
        }
        
        // Sort by descending start position
        replacements.Sort((a, b) => b.Start.CompareTo(a.Start));

        // Apply the replacements
        foreach (var replacement in replacements)
        {
            code = code.Remove(replacement.Start, replacement.Length).Insert(replacement.Start, replacement.Replacement);
        }

        // also minify the code at the end 
        /*if (AirborneToolsMenu.minifyLua.Equals(true))
        {
            code = code.Replace(" ", "");
            code = code.Replace("\n", "");
            code = code.Replace("\t", "");
            code = code.Replace("\r", "");
        }*/
        
        return code;
    }
}