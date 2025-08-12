using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using SDK;

public class TextMinifier
{
    private static string localcache = Settings.persistentDataPath + "mnfcache"; // appdata folder for the sdk

    public static string Minify(string text)
    {
        var resultBuilder = new StringBuilder();
        bool inString = false;
        char stringDelimiter = '\0'; // Tracks if we're inside a string (e.g., " or ')

        for (int i = 0; i < text.Length; i++)
        {
            char currentChar = text[i];

            // Handle string opening and closing
            if (inString)
            {
                resultBuilder.Append(currentChar);

                // Check if we are exiting the string
                if (currentChar == stringDelimiter && text[i - 1] != '\\')
                {
                    inString = false;
                }

                continue;
            }

            // Detect string start
            if (currentChar == '"' || currentChar == '\'')
            {
                inString = true;
                stringDelimiter = currentChar;
                resultBuilder.Append(currentChar);
                continue;
            }

            // Remove comments starting with "--"
            if (currentChar == '-' && i + 1 < text.Length && text[i + 1] == '-')
            {
                // Skip to the end of the line
                while (i < text.Length && text[i] != '\n')
                {
                    i++;
                }

                continue;
            }

            // Remove unnecessary whitespace
            if (char.IsWhiteSpace(currentChar))
            {
                // Remove spaces around certain characters
                if (i + 1 < text.Length && "{}=;()".Contains(text[i + 1]))
                {
                    continue;
                }

                // Remove leading whitespace
                if (resultBuilder.Length > 0 && "{}=;()".Contains(resultBuilder[resultBuilder.Length - 1]))
                {
                    continue;
                }
            }

            // Add valid characters to the result
            resultBuilder.Append(currentChar);
        }

        return resultBuilder.ToString().Trim();
    }


    public static string[] MinifyBundle(string[] allAssetsPath, string assetBundleName)
    {
        var luaFiles = allAssetsPath.Where(path => path.EndsWith(".lua")).ToArray();

        string modlocalcache = localcache + "/" + assetBundleName;
        
        foreach (var luaFile in luaFiles)
        {
            MinifyFile(luaFile, modlocalcache);
        }
        
        allAssetsPath = allAssetsPath.Where(path => !path.EndsWith(".lua")).ToArray();
        var minifiedLuaFiles = luaFiles.Select(path => Path.Combine(modlocalcache, Path.GetFileName(path))).ToArray();

        allAssetsPath = allAssetsPath.Concat(minifiedLuaFiles).ToArray();
        return allAssetsPath;
    }

    public static void MinifyFile(string filePath, string localCache)
    {
        string code = File.ReadAllText(filePath);
        string minifiedCode = Minify(code);

        string fileName = Path.GetFileName(filePath);
        string cachedFilePath = Path.Combine(localCache, fileName);

        if (!Directory.Exists(localCache))
        {
            Directory.CreateDirectory(localCache);
        }

        File.WriteAllText(cachedFilePath, minifiedCode);
    }
}
