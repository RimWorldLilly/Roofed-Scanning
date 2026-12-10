using HarmonyLib;
using RimWorld;
using Verse;

namespace RoofedScanning
{
    /// <summary>
    /// Permit scanner buildings to operate under roofs without changing
    /// roof checks for unrelated buildings and game systems.
    /// </summary>
    [HarmonyPatch(typeof(RoofUtility), nameof(RoofUtility.IsAnyCellUnderRoof))]
    public static class RoofedScannerRoofCheckPatch
    {
        private static void Postfix(Thing thing, ref bool __result)
        {
            // CompScanner.CanUseNow uses this utility to reject roofed scanners.
            // Restrict the override to scanner comps; other roof checks must
            // retain the vanilla result (including the roofed-building alert).
            if (thing != null && thing.TryGetComp<CompScanner>() != null)
            {
                __result = false;
            }
        }
    }
}
