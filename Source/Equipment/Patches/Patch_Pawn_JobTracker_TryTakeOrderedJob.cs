using HarmonyLib;
using Verse.AI;
// ReSharper disable InconsistentNaming

namespace AssassinsRim.Equipment.Patches;

/// <summary>automatically lower a pawn's hood when the player orders them to wear headgear.</summary>
[HarmonyPatch(typeof(Pawn_JobTracker), nameof(Pawn_JobTracker.TryTakeOrderedJob))]
public static class Patch_Pawn_JobTracker_TryTakeOrderedJob
{
    private static void Postfix(bool __result, Pawn ___pawn, Job job)
    {
        if (!__result || job.def != JobDefOf.Wear || job.targetA.Thing is not Apparel hat)
            return;

        if (Patch_HoodRendering.IsHeadgear(hat))
            Patch_HoodRendering.GetRaisedHood(___pawn)?.SetHoodRaised(raised: false);
    }
}
