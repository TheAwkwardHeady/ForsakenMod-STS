using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenPurgatoryCard
    : ForsakenModCard
{
    private const int
        DiscardThreshold =
            15;

    public
        ForsakenPurgatoryCard()
        : base(
            3,
            CardType.Skill,
            CardRarity.Rare,
            TargetType.Self)
    {
    }

    // ------------------
    // KEYWORDS
    // ------------------
    public override
        IEnumerable<CardKeyword>
        CanonicalKeywords
    {
        get
        {
            // Always Exhaust
            yield return
                CardKeyword
                    .Exhaust;

        }
    }

    // ------------------
    // COST MODIFIER
    // ------------------
    public override bool
        TryModifyEnergyCostInCombat(
            CardModel card,
            decimal currentCost,
            out decimal modifiedCost)
    {
        modifiedCost =
            currentCost;

        if (
            card != this
        )
        {
            return false;
        }

        var discard =
            PileType
                .Discard
                .GetPile(
                    this.Owner
                );

        if (
            discard
                .Cards
                .Count
            >=
            DiscardThreshold
        )
        {
            modifiedCost =
                0;

            return true;
        }

        return false;
    }

    // ------------------
    // EFFECT
    // ------------------
    protected override
        async Task OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        var drawPile =
            PileType
                .Draw
                .GetPile(
                    this.Owner
                );

        int amount =
            drawPile
                .Cards
                .Count;

        if (
            amount <= 0
        )
        {
            return;
        }

        await CardPileCmd
            .Draw(
                ctx,
                amount,
                this.Owner
            );
    }

    // ------------------
    // GOLD GLOW
    // ------------------
    public bool
        ShouldApplyGoldGlow(
            CardModel card)
    {
        var discard =
            PileType
                .Discard
                .GetPile(
                    this.Owner
                );

        return
            discard
                .Cards
                .Count
            >=
            DiscardThreshold;
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override
        void OnUpgrade()
    {

    }
}