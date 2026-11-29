using System;
using BepInEx.Bootstrap;
using BepInEx.Logging;

namespace UnknownCreams
{
    internal static class ModCompatibility
    {
        internal const string MedicalBrutalismGuid = "com.alexx_.medicalbrutalism";

        private static readonly ManualLogSource Log = Logger.CreateLogSource("UnknownCreams.Compat");

        internal static bool MedicalBrutalismLoaded { get; private set; }

        internal static void Detect()
        {
            MedicalBrutalismLoaded = Chainloader.PluginInfos.ContainsKey(MedicalBrutalismGuid);
            if (MedicalBrutalismLoaded)
            {
                Log.LogInfo("Medical Brutalism detected, creams will treat its conditions.");
            }
        }

        internal static void DisableMedicalBrutalism(Exception error)
        {
            MedicalBrutalismLoaded = false;
            Log.LogWarning("Medical Brutalism integration disabled, incompatible version: " + error.Message);
        }
    }
}
