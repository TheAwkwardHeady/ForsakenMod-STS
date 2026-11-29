using ForsakenMod.ForsakenModCode.Helpers;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch(typeof(NCombatUi), nameof(NCombatUi.Activate))]
public static class ForsakenUiAttachPatch
{
    [HarmonyPostfix]
    public static void Postfix(NCombatUi __instance, CombatState state)
    {
        if (LocalContext.GetMe(state) is { } player)
            ForsakenUIHelper.Bind(__instance, player);
    }
}
