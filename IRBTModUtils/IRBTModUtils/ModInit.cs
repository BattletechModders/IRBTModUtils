using HBS.Logging;
using ModTek.Public;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using us.frostraptor.modUtils.CustomDialog;

namespace IRBTModUtils
{
    public static class Mod
    {
        public const string HarmonyPackage = "us.frostraptor.IRBTModUtils";
        public const string LogName = "irbt_mod_utils";

        internal static NullableLogger Log = NullableLogger.GetLogger("UsedDropshipSalesman", NullableLogger.TraceLogLevel);
        internal static string ModDir;
        internal static ModConfig Config;
        
        public static readonly Random Random = new();

        public static void Init(string modDirectory, string settingsJSON)
        {
            ModDir = modDirectory;

            try
            {
                string settingsFile = Path.Combine(modDirectory, "settings.json");
                using StreamReader reader = new(settingsFile);
                string settingsText = reader.ReadToEnd();
                Mod.Config = JsonConvert.DeserializeObject<ModConfig>(settingsText);
            }
            catch (Exception e)
            {
                Mod.Config = new ModConfig();
                Log.Warning?.Log($"Failed to read settings file!", e);
            }

            Log.Debug?.Log($"ModDir is:{modDirectory}");
            Log.Debug?.Log($"mod.json settings are:({settingsJSON})");

            Assembly asm = Assembly.GetExecutingAssembly();
            FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(asm.Location);
            Log.Info?.Log($"AssemblyVersion: {fvi.FileVersion}");

            Mod.Config.LogConfig();

            // Try to determine the battletech directory
            string currentProcessFilename = Process.GetCurrentProcess().MainModule.FileName;
            string btgGameDir = Path.GetDirectoryName(currentProcessFilename);
            Log.Debug?.Log($"BT executable is: {currentProcessFilename} with path: {btgGameDir}");

            // Load the callsigns
            if (Coordinator.CallSigns == null)
            {
                string filePath = Path.Combine(btgGameDir, Mod.Config.Dialogue.CallsignsPath);
                Mod.Log.Debug?.Log($"Reading callsigns from '{filePath}'");
                try
                {
                    Coordinator.CallSigns = [.. File.ReadAllLines(filePath)];
                }
                catch (Exception e)
                {
                    Mod.Log.Error?.Log("Failed to read callsigns from BT directory!", e);
                    Coordinator.CallSigns = ["Alpha", "Beta", "Gamma"];
                }
                Mod.Log.Debug?.Log($"Callsign count is: {Coordinator.CallSigns.Count}");
            }

            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), HarmonyPackage);
        }

        // Invoked when ModTek has loaded all mods
        public static void FinishedLoading()
        {
            Mod.Log.Trace?.Log("==== ModInit::FinishedLoading invoked.");
        }
    }
}
