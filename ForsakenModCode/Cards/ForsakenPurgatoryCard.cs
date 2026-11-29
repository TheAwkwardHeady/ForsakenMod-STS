using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Combat;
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

            // Upgrade gains Retain
            if (
                this.IsUpgraded
            )
            {
                yield return
                    CardKeyword
                        .Retain;
            }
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
    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var owner = Owner;
        var creature = owner.Creature;
        if (creature.CombatState is not { } combat)
            return;

        var hand = PileType.Hand.GetPile(owner);

        while (hand.Cards.Count < CardPile.MaxCardsInHand && creature.IsAlive
            && creature.CombatState == combat && !CombatManager.Instance.IsOverOrEnding)
        {
            if (await CardPileCmd.Draw(ctx, owner) == null)
                break;
        }
    }

    // ------------------
    // GOLD GLOW
    // ------------------
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            if (Pile?.Type != PileType.Hand)
                return false;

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
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override
        void OnUpgrade()
    {
        // handled dynamically
        // through CanonicalKeywords
    }
}