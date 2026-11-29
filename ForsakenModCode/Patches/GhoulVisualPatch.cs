using ForsakenMod.ForsakenModCode.Ghouls.Visuals;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch(typeof(NCreature), nameof(NCreature._Ready))]
public static class GhoulVisualPatch
{
    [HarmonyPostfix]
    public static void Postfix(NCreature __instance)
    {
        if (__instance.Entity?.Player is not { Character: Character.ForsakenMod } player)
            return;

        Callable.From(() =>
        {
            if (GodotObject.IsInstanceValid(__instance) && __instance.IsInsideTree())
                NGhoulManager.Attach(__instance, player);
        }).CallDeferred();
    }
}
