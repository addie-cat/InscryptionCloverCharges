using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using InscryptionAPI.Ascension;
using UnityEngine;

namespace CloverCharges
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency("cyantist.inscryption.api", BepInDependency.DependencyFlags.HardDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "addiecat.inscryption.clovercharges";
        public const string PluginName = "Clover Charges";
        public const string PluginVersion = "1.0.0";

        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;

            RerollChallenges.RegisterAll();

            new Harmony(PluginGuid).PatchAll(typeof(Plugin).Assembly);

            Log.LogInfo($"{PluginName} loaded.");
        }
    }
}
