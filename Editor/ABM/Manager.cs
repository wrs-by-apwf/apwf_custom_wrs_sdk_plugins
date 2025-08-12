using System;
using System.Diagnostics;
using UnityEditor;

namespace SDK
{
    internal class Manager
    {
        public static void LaunchWRS()
        {
            if (Manager.isRunning())
                return;

            try
            {
                Process.Start(Settings.AppPath);
            }
            catch (Exception ex)
            {
                EditorUtility.DisplayDialog("Error",
                    "Could not find the WRS executable,\nplease change the path in the window", "OK");
                throw ex;
            }
        }

        public static void RestartWRS()
        {
            if (Manager.isRunning())
            {
                foreach (Process proc in Manager.getProcs())
                    proc.Kill();
            }

            Manager.LaunchWRS();
        }

        public static void ChangeExePath()
        {
            string DPath = System.IO.Path.Combine(Environment.GetEnvironmentVariable("ProgramFiles(x86)"),
                "/Steam/steamapps/common/Winter Resort Simulator Season 2/WinterResortSimulator_Season2.exe");
            string path = EditorUtility.OpenFilePanel("Select the game .exe file", DPath, "exe");
            if (path.Length != 0)
            {
                Settings.AppPath = path;
            }
        }

        public static void ChangeMyGamePath()
        {
            string DPath =
                System.IO.Path.Combine(Environment.GetEnvironmentVariable("USERPROFILE"), "Documents/My Games/");
            string path = EditorUtility.OpenFolderPanel("Select the game folder in my games", DPath,
                "WinterResortSimulator_Season2") + "/";
            if (path.Length != 0)
            {
                Settings.MyGamesPath = path;
            }
        }

        public static void ChangeDllPath()
        {
            string path = EditorUtility.OpenFolderPanel("Select the folder containing the DLLs", Settings.AppPath, "");
            if (path.Length != 0)
            {
                Settings.DllPath = path;
            }
        }

        public static void ChangeInjectorPath()
        {
            string path = EditorUtility.OpenFilePanel("Select the injector .exe file to pass arguments", Settings.AppPath, "exe");
            if (path.Length != 0)
            {
                Settings.InjectorPath = path;
            }
        }

        public static void OnBuildModsFinished()
        {
            // if automatic launch/restart is enabled
            if (Settings.StartGameOnBuild)
            {
                // if the game is already running, restart it
                if (isRunning()) RestartWRS();
                else LaunchWRS();
            }
        }

        public static void OpenLog() => Process.Start(Settings.MyGamesPath + "/log.txt");

        private static bool isRunning() => Manager.getProcs().Length != 0;

        private static Process[] getProcs() => Process.GetProcessesByName("WinterResortSimulator_Season2");
    }
}