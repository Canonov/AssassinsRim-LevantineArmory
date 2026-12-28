using HarmonyLib;
using UnityEngine;

namespace AssassinsRim.Equipment.Patches;

[HarmonyPatch(typeof(GenRecipe), "PostProcessProduct")]
public static class Patch_GenRecipe_PostProcessProduct
{
    private static void Prefix(Thing product)
    {
        if (product.TryGetComp<CompApparelIgnoreStuffColor>() != null)
            product.SetColor(Color.white);
    }
}
