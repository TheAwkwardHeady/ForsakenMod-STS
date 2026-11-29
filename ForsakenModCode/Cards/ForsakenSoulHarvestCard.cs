using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.Ghouls;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenSoulHarvestCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Consume, ForsakenHoverTips.Ghoul, EnergyHoverTip];


    private const int
        BaseEnergy =
            2;

    private const int
        UpgradeEnergy =
            1;

    private const int
        BaseDraw =
            2;

    private const int
        UpgradeDraw =
            1;

    public
        ForsakenSoulHarvestCard()
        : base(
            0,
            CardType.Skill,
            CardRarity.Common,
            TargetType.Self)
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
                new EnergyVar(
                    BaseEnergy
                );

            yield return
                new CardsVar(
                    BaseDraw
                );
        }
    }

    // -------------------------------------------------
    // RED GLOW
    // -------------------------------------------------
    protected override bool
        ShouldGlowRedInternal
    {
        get
        {
            var creature =
                this.Owner
                    ?.Creature;

            if (
                creature == null
            )
            {
                return false;
            }

            var queue =
                GhoulComponent
                    .Get(
                        creature
                    );

            return
                queue == null
                ||
                queue
                    .Ghouls
                    .Count
                == 0;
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
        var creature =
            this.Owner
                ?.Creature;

        if (
            creature == null
        )
        {
            return;
        }

        var queue =
            GhoulComponent
                .Get(
                    creature
                );

        if (
            queue == null
            ||
            queue
                .Ghouls
                .Count
            == 0
        )
        {
            return;
        }

        // ------------------
        // CONSUME GHOUL
        // ------------------
        await queue
            .ConsumeSmallestGhoul(
                ctx
            );

        // ------------------
        // DRAW
        // ------------------
        await CardPileCmd
            .Draw(
                ctx,
                this
                    .DynamicVars
                    .Cards
                    .BaseValue,
                this.Owner
            );

        // ------------------
        // GAIN ENERGY
        // ------------------
        await PlayerCmd
            .GainEnergy(
                this
                    .DynamicVars
                    .Energy
                    .BaseValue,
                this.Owner
            );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override
        void OnUpgrade()
    {
        this
            .DynamicVars
            .Energy
            .UpgradeValueBy(
                UpgradeEnergy
            );

        this
            .DynamicVars
            .Cards
            .UpgradeValueBy(
                UpgradeDraw
            );
    }
}