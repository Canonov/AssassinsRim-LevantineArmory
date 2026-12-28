namespace AssassinsRim.Equipment;

[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public sealed class CompProperties_ApparelWithAttachedHeadgear : CompProperties
{
    public string attachedHeadgearGraphicPath;
    public string attachedHeadgearLabel;
    public string toggleUiIconPath;

    public CompProperties_ApparelWithAttachedHeadgear()
    {
        compClass = typeof(CompApparelWithAttachedHeadgear);
    }
}
