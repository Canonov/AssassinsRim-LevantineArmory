using UnityEngine;

namespace AssassinsRim.Equipment;

public sealed class CompApparelWithAttachedHeadgear : ThingComp
{
    public bool isHatOn;

    public CompProperties_ApparelWithAttachedHeadgear Props => (CompProperties_ApparelWithAttachedHeadgear)props;

    public Apparel Apparel => (Apparel)parent;
    public Pawn Pawn => Apparel.Wearer;

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref isHatOn, "isHatOn", defaultValue: false, forceSave: true);
    }

    public override IEnumerable<Gizmo> CompGetWornGizmosExtra()
    {
        foreach (Gizmo gizmo in base.CompGetWornGizmosExtra())
            yield return gizmo;

        if (Pawn == null)
            yield break;

        yield return new Command_Toggle
        {
            defaultLabel = "AcMod_ToggleableHeadgearCommand_Label".Translate(Props.attachedHeadgearLabel),
            defaultDesc = "AcMod_ToggleableHeadgearCommand_Desc".Translate(Props.attachedHeadgearLabel),
            icon = ContentFinder<Texture2D>.Get(Props.toggleUiIconPath),
            isActive = () => isHatOn,
            toggleAction = () => SetHoodRaised(!isHatOn),
            turnOffSound = null,
            turnOnSound = null
        };
    }

    public void SetHoodRaised(bool raised)
    {
        isHatOn = raised;
        Pawn.Drawer.renderer.SetAllGraphicsDirty();
    }
}
