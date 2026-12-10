using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RoofedScanning {
    [HarmonyPatch(typeof(RoofUtility))]
    [HarmonyPatch(nameof(RoofUtility.IsAnyCellUnderRoof))]
    public static class ScannerPatch2
    {
        static void Postfix(ref bool __result)
        {
            if (__result == true)
                __result = false;
        }
    }
}
