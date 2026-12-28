using HarmonyLib;
using RenderEntry = (Verse.PawnRenderNode node, Verse.PawnRenderNode parent);
// ReSharper disable InconsistentNaming

namespace AssassinsRim.Equipment.Patches;

// Adapted from sumghai's Hamefura.
[HarmonyPatch]
public static class Patch_HoodRendering
{
    public static CompApparelWithAttachedHeadgear GetRaisedHood(Pawn pawn)
    {
        if (pawn.apparel == null)
            return null;

        foreach (Apparel item in pawn.apparel.WornApparel)
        {
            if (item.GetComp<CompApparelWithAttachedHeadgear>() is { isHatOn: true } hood)
                return hood;
        }

        return null;
    }

    public static bool IsHeadgear(Apparel apparel) =>
        apparel.def.apparel.layers.Contains(ApparelLayerDefOf.Overhead);

    [HarmonyPostfix]
    [HarmonyPatch(typeof(DynamicPawnRenderNodeSetup_Apparel), nameof(DynamicPawnRenderNodeSetup_Apparel.GetDynamicNodes))]
    private static IEnumerable<RenderEntry> AddHood(IEnumerable<RenderEntry> __result, Pawn pawn, PawnRenderTree tree)
    {
        CompApparelWithAttachedHeadgear hood = GetRaisedHood(pawn);
        if (hood == null || !tree.TryGetNodeByTag(PawnRenderNodeTagDefOf.ApparelHead, out PawnRenderNode head))
            return __result;

        var props = new PawnRenderNodeProperties
        {
            debugLabel = hood.Apparel.def.defName + " hood",
            texPath = hood.Props.attachedHeadgearGraphicPath,
            color = hood.Apparel.DrawColor,
            shaderTypeDef = hood.Apparel.def.graphicData.shaderType,
            workerClass = typeof(HoodRenderNodeWorker),
            parentTagDef = PawnRenderNodeTagDefOf.ApparelHead,
            baseLayer = head.Props.baseLayer
        };

        return tree.ShouldAddNodeToTree(props)
            ? ReplaceHeadgear(__result, new HoodRenderNode(pawn, props, tree), head)
            : __result;
    }

    private static IEnumerable<RenderEntry> ReplaceHeadgear(
        IEnumerable<RenderEntry> entries, HoodRenderNode hoodRender, PawnRenderNode head)
    {
        foreach ((PawnRenderNode node, PawnRenderNode parent) in entries)
        {
            if (node.apparel == null || !IsHeadgear(node.apparel))
                yield return (node, parent);
        }

        yield return (hoodRender, head);
    }
}
