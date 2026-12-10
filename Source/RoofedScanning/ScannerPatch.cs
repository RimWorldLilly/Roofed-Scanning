using HarmonyLib;
using RimWorld;
using Verse;

namespace RoofedScanning
{
    /// <summary>
    /// Permit supported scanners to operate under roofs without changing
    /// roof checks for unrelated buildings and game systems.
    /// </summary>
    [HarmonyPatch(typeof(RoofUtility), nameof(RoofUtility.IsAnyCellUnderRoof))]
    public static class RoofedScannerRoofCheckPatch
    {
        private static void Postfix(Thing thing, ref bool __result)
        {
            // Standard scanners check this utility through CompScanner.CanUseNow.
            // Odyssey's orbital scanner has its own CompOrbitalScanner component.
            // Preserve the vanilla result for every non-scanner building.
            if (thing != null &&
                (thing.TryGetComp<CompScanner>() != null ||
                 thing.TryGetComp<CompOrbitalScanner>() != null))
            {
                __result = false;
            }
        }
    }
}
