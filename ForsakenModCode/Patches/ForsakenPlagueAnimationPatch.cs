using ForsakenMod.ForsakenModCode.Helpers;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch]
internal static class ForsakenPlagueAnimationPatch
{
    private const float SpeedMultiplier = 5f;
    private static readonly AsyncLocal<CardModel?> ActiveWrapperCard = new();

    [HarmonyPrefix]
    [HarmonyPatch(typeof(CardModel), nameof(CardModel.OnPlayWrapper))]
    private static void EnterCardWrapper(CardModel __instance, out CardModel? __state)
    {
        __state = ActiveWrapperCard.Value;
        ActiveWrapperCard.Value = PlagueDrawChain.IsAccelerating(__instance) ? __instance : null;
    }

    [HarmonyFinalizer]
    [HarmonyPatch(typeof(CardModel), nameof(CardModel.OnPlayWrapper))]
    private static void RestoreCallerWrapper(CardModel? __state)
    {
        ActiveWrapperCard.Value = __state;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(CardPileCmd), nameof(CardPileCmd.GetTweenForCardsChangingPiles),
        typeof(IEnumerable<CardPileAddResult>), typeof(bool))]
    private static void SpeedUpPileTween(IEnumerable<CardPileAddResult> __0, (Tween?, bool) __result)
    {
        if (__result.Item1 is { } tween && __0.All(PlagueDrawChain.ShouldAccelerate))
            tween.SetSpeedScale(SpeedMultiplier);
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Cmd), nameof(Cmd.CustomScaledWait))]
    private static void ShortenPlaguePresentation(ref float fastSeconds, ref float standardSeconds)
    {
        if (ActiveWrapperCard.Value is not { } card || !PlagueDrawChain.IsAccelerating(card))
            return;

        // The fixed native pauses for entering Play, applying a visible power, healing and showing damage.
        bool isCardPreview = fastSeconds == 0.25f && standardSeconds == 0.35f;
        bool isEffectFeedback = fastSeconds == 0.1f && (standardSeconds == 0.25f || standardSeconds == 0.2f);
        if (isCardPreview || isEffectFeedback)
        {
            fastSeconds /= SpeedMultiplier;
            standardSeconds /= SpeedMultiplier;
        }
    }
}
