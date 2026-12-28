using AssassinsRim.Equipment.Patches;

namespace AssassinsRim.Equipment;

public sealed class HoodRenderNodeWorker : PawnRenderNodeWorker_Apparel_Head
{
    public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
    {
        return base.CanDrawNow(node, parms) && Patch_HoodRendering.GetRaisedHood(parms.pawn) != null;
    }
}
