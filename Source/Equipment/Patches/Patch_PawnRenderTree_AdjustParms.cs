using HarmonyLib;

// ReSharper disable InconsistentNaming

namespace AssassinsRim.Equipment.Patches;

[HarmonyPatch(typeof(PawnRenderTree), "AdjustParms")]
public static class Patch_PawnRenderTree_AdjustParms
{
    private static bool HasRaisedHood(PawnRenderTree tree)
    {
        return Patch_HoodRendering.GetRaisedHood(tree.pawn) != null &&
               tree.TryGetNodeByTag(PawnRenderNodeTagDefOf.ApparelHead, out _);
    }

    // AdjustParms reads worn apparel independently of the render nodes.
    [HarmonyPostfix]
    [HarmonyInfix(typeof(Pawn_ApparelTracker), nameof(Pawn_ApparelTracker.WornApparel), InnerTargetKind.Getter)]
    private static void ExcludeHiddenHeadgear([HarmonyOuter] PawnRenderTree __instance, ref List<Apparel> __result)
    {
        if (HasRaisedHood(__instance) && __result.Exists(Patch_HoodRendering.IsHeadgear))
            __result = __result.FindAll(static item => !Patch_HoodRendering.IsHeadgear(item));
    }

    [HarmonyPostfix]
    private static void HideHair(PawnRenderTree __instance, ref PawnDrawParms parms)
    {
        if (PawnRenderNodeWorker_Apparel_Head.HeadgearVisible(parms) && HasRaisedHood(__instance))
            parms.skipFlags |= RenderSkipFlagDefOf.Hair;
    }
}
