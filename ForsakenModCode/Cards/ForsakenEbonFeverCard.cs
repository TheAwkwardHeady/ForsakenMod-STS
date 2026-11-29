using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenEbonFeverCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.PlagueCards];


    public
        ForsakenEbonFeverCard()
        : base(
            cost: 0,
            type: CardType.Skill,
            rarity: CardRarity.Uncommon,
            target: TargetType.Self)
    {
    }

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new CardsVar(
                    3
                );
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override
        async Task OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        await CardPileCmd
            .Draw(
                ctx,
                this
                    .DynamicVars
                    .Cards
                    .BaseValue,
                this.Owner
            );
    }

    // -------------------------------------------------
    // DYNAMIC COST
    // Cost = # of Plague cards
    // in Exhaust
    // -------------------------------------------------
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

        var exhaustPile =
            PileType
                .Exhaust
                .GetPile(
                    this.Owner
                );

        int plagueCount = exhaustPile.Cards.Count(card => card.Tags.Contains(ForsakenTags.Plague));

        // New base:
        // 0 plague = 0 cost
        modifiedCost =
            plagueCount;

        return true;
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override
        void OnUpgrade()
    {
        this
            .DynamicVars
            .Cards
            .UpgradeValueBy(
                1
            );
    }
}