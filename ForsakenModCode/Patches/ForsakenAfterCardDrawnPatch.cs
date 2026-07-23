using System.Threading;
using System.Threading.Tasks;

using HarmonyLib;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Hooks;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Patches;

// =====================================================
// AFTER CARD DRAWN
// VIRULENT + UI SAFE
// =====================================================
[HarmonyPatch(
    typeof(Hook),
    nameof(Hook.AfterCardDrawn)
)]
public static class
    ForsakenAfterCardDrawnPatch
{
    // -------------------------------------------------
    // VIRULENT QUEUE
    // Prevent race conditions when
    // many Virulent cards trigger
    // -------------------------------------------------
    private static readonly
        SemaphoreSlim
        VirulentSemaphore =
            new(
                1,
                1
            );

    [HarmonyPostfix]
    public static void
        Postfix(
            ICombatState? combatState,
            PlayerChoiceContext choiceContext,
            CardModel card,
            bool fromHandDraw)
    {
        var owner =
            card.Owner;

        if (
            owner == null
        )
        {
            return;
        }

        bool isVirulent =
            card.Keywords.Contains(
                ForsakenKeywords
                    .Virulent
            )
            ||
            card.CanonicalKeywords.Contains(
                ForsakenKeywords
                    .Virulent
            );

// ------------------
// VIRULENT
// ------------------
        if (
            isVirulent
        )
        {

            TaskHelper
                .RunSafely(
                    AutoPlayAndRefresh(
                        card
                    )
                );

            return;
        }

        // ------------------
        // NORMAL UI REFRESH
        // ------------------
        ForsakenUIHelper
            .Refresh(
                owner
            );

        GhoulUiHelper
            .Refresh();
    }
// =====================================================
// VIRULENT AUTO-PLAY FLOW
// =====================================================
private static async Task
    AutoPlayAndRefresh(
        CardModel card)
{
    await VirulentSemaphore
        .WaitAsync();

    try
    {
        var owner =
            card.Owner;
        

        // ------------------
        // CARD MOVED?
        // ------------------
        if (
            card.Pile?.Type
            != PileType.Hand
        )
        {
            return;
        }

        // ------------------
        // LET DRAW FINISH
        // ------------------
        await Cmd
            .CustomScaledWait(
                0.05f,
                0.10f
            );

        // Card may have moved
        // during the wait.
        if (
            card.Pile?.Type
            != PileType.Hand
        )
        {
            return;
        }

        // ------------------
        // EXHAUST AFTER PLAY
        // ------------------
        card.ExhaustOnNextPlay =
            true;

        // ------------------
        // AUTO PLAY
        // ------------------
        await CardCmd
            .AutoPlay(
                new ThrowingPlayerChoiceContext(),
                card,
                null
            );

        // ------------------
        // CHECK COMBAT END
        // ------------------
        await CombatManager
            .Instance
            .CheckWinCondition();

        if (
            !CombatManager
                .Instance
                .IsInProgress
        )
        {
            return;
        }

        // ------------------
        // REPLACEMENT DRAW
        // ------------------
        await CardPileCmd
            .Draw(
                new ThrowingPlayerChoiceContext(),
                1,
                owner
            );
        
        bool isVirulent =
            card.Keywords.Contains(
                ForsakenKeywords.Virulent
            );

        // ------------------
        // UI
        // ------------------
        ForsakenUIHelper
            .Refresh(
                owner
            );

        GhoulUiHelper
            .Refresh();
    }
    finally
    {
        VirulentSemaphore
            .Release();
    }
}
}