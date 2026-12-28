using HarmonyLib;

namespace AssassinsRim.Equipment;

public sealed class CompApparelIgnoreStuffColor : CompColorable
{
    private static readonly AccessTools.FieldRef<CompColorable, bool> activeField =
        AccessTools.FieldRefAccess<CompColorable, bool>("active");

    public override void Initialize(CompProperties props)
    {
        base.Initialize(props);

        var comp = parent.GetComp<CompColorable>();
        if (comp != null && !comp.Active)
            activeField(comp) = true;

        parent.Notify_ColorChanged();
    }
}
