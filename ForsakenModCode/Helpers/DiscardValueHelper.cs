using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace ForsakenMod.ForsakenModCode.Helpers;

/// <summary>
/// Helper methods for effects that discard cards
/// and use their total cost as a value.
/// </summary>
public static class
    DiscardValueHelper
{
    // -------------------------------------------------
    // DISCARD VALUE
    // -------------------------------------------------
    public static int
        GetDiscardValue(
            CardModel card)
    {
        // X-cost cards contribute 0
        if (
            card
                .EnergyCost
                .CostsX
        )
        {
            return 0;
        }

        int cost;

        // Use TRUE resolved cost in combat
        if (
            card.CombatState
            != null
        )
        {
            cost =
                card
                    .EnergyCost
                    .GetResolved();
        }
        else
        {
            cost =
                card
                    .EnergyCost
                    .GetWithModifiers(
                        CostModifiers.All
                    );
        }

        return
            cost < 0
                ? 0
                : cost;
    }

    // -------------------------------------------------
    // DISCARD + SUM
    // -------------------------------------------------
    public static async Task<int> DiscardAndSum(
        PlayerChoiceContext ctx,
        Player owner,
        int maxCards,
        AbstractModel? source = null)
    {
        var result = await DiscardAndMeasure(ctx, owner, maxCards, source);
        return result.TotalCost;
    }

    // -------------------------------------------------
    // DISCARD UNTIL TOTAL
    // -------------------------------------------------
    public static async Task<int>
        DiscardUntilTotal(
            PlayerChoiceContext ctx,
            Player owner,
            int minimumTotal,
            AbstractModel? source =
                null)
    {
        var hand =
            owner
                .Piles
                .First(
                    p =>
                        p.Type
                        ==
                        PileType.Hand
                );

        if (
            hand.Cards.Count
            == 0
        )
        {
            return 0;
        }

        int runningTotal =
            0;

        while (
            runningTotal
            <
            minimumTotal
            &&
            hand.Cards.Count
            > 0
        )
        {
            var selected =
                await CardSelectCmd
                    .FromHandForDiscard(
                        ctx,
                        owner,
                        new CardSelectorPrefs(
                            CardSelectorPrefs
                                .DiscardSelectionPrompt,
                            1,
                            1
                        ),
                        null!,
                        source!
                    );

            var card =
                selected
                    .FirstOrDefault();

            if (
                card == null
            )
            {
                break;
            }

            runningTotal +=
                GetDiscardValue(
                    card
                );

            await CardCmd
                .Discard(
                    ctx,
                    card
                );
        }

        return runningTotal;
    }

    // -------------------------------------------------
    // DISCARD CARDS
    // -------------------------------------------------
    public static async Task<List<CardModel>> DiscardCards(
        PlayerChoiceContext ctx,
        Player owner,
        int maxCards,
        AbstractModel? source = null)
    {
        var result = await DiscardAndMeasure(ctx, owner, maxCards, source);
        return result.Cards;
    }

    public static async Task<(List<CardModel> Cards, int TotalCost)> DiscardAndMeasure(
        PlayerChoiceContext ctx,
        Player owner,
        int maxCards,
        AbstractModel? source = null)
    {
        var hand = PileType.Hand.GetPile(owner);
        int allowed = Math.Min(maxCards, hand.Cards.Count);
        if (allowed <= 0)
            return ([], 0);

        var selected = (await CardSelectCmd.FromHandForDiscard(
            ctx,
            owner,
            new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 0, allowed),
            null,
            source!)).ToList();

        if (selected.Count == 0)
            return (selected, 0);

        int total = selected.Sum(GetDiscardValue);
        await CardCmd.Discard(ctx, selected);
        return (selected, total);
    }
}
