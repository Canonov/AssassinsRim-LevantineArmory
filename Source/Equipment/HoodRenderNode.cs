namespace AssassinsRim.Equipment;

public sealed class HoodRenderNode(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
    : PawnRenderNode(pawn, props, tree)
{
    public override GraphicMeshSet MeshSetFor(Pawn pawn) => HumanlikeMeshPoolUtility.GetHumanlikeHeadSetForPawn(pawn);
}
