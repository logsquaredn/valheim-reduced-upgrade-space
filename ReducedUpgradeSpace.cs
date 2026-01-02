using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace ReducedUpgradeSpace {
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class ReducedUpgradeSpace : BaseUnityPlugin {
        private const string PluginGUID = "red.logsqua.ReducedUpgradeSpace";
        public const string PluginName = "ReducedUpgradeSpace";
        private const string PluginVersion = "0.1.0";

        public static ManualLogSource Log;

        private void Awake() {
            Log = Logger;
            Log.LogInfo($"{PluginName} version {PluginVersion} is loaded!");

            Harmony.CreateAndPatchAll(typeof(ReducedUpgradeSpace).Assembly, PluginGUID);
        }
    }

    [HarmonyPatch(typeof(Piece), "Awake")]
    public static class Piece_Awake_Patch {
        static void Postfix(Piece __instance) {
            if (__instance.m_craftingStation != null && __instance.m_spaceRequirement > 0) {
                __instance.m_spaceRequirement *= 0.5f;
            }
        }
    }
}
