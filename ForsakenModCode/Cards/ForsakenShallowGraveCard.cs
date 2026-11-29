using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Commands;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenShallowGraveCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Ghoul];


    private const int
        DiscardThreshold =
            5;

    private const int
        BaseDamage =
            5;

    private const int
        UpgradeDamage =
            2;

    private const int
        BaseRaise =
            2;

    private const int
        UpgradeRaise =
            2;

    public
        ForsakenShallowGraveCard()
        : base(
            0,
            CardType.Attack,
            CardRarity.Common,
            TargetType.AnyEnemy)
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
            foreach (
                var variable
                in base
                    .CanonicalVars
            )
            {
                yield return
                    variable;
            }

            yield return
                new DamageVar(
                    BaseDamage,
                    ValueProp.Move
                );

            yield return
                new RaiseDynamicVar(
                    BaseRaise
                );
        }
    }
    public override
        IEnumerable<CardKeyword>
        CanonicalKeywords
    {
        get
        {
            yield return
                ForsakenKeywords
                    .Raise;
        }
    }

    // -------------------------------------------------
    // GOLD GLOW
    // -------------------------------------------------
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            if (Pile?.Type != PileType.Hand)
                return false;

            return
                GetDiscardCount()
                >=
                DiscardThreshold;
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task
        OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        if (
            play.Target
            is not
            {
                IsAlive: true
            } target
        )
        {
            return;
        }

        // -----------------------------
        // DAMAGE
        // -----------------------------
        await DamageCmd
            .Attack(
                this
                    .DynamicVars
                    .Damage
                    .BaseValue
            )
            .FromCard(
                this,
                play
            )
            .Targeting(
                target
            )
            .WithHitFx(
                "vfx/vfx_attack_slash"
            )
            .Execute(
                ctx
            );

        // -----------------------------
        // REQUIRE THRESHOLD
        // -----------------------------
        if (
            GetDiscardCount()
            <
            DiscardThreshold
        )
        {
            return;
        }

        // -----------------------------
        // RAISE
        // MODIFIED BY POWERS
        // -----------------------------
        await RaiseHelper
            .Raise(
                this.Owner
                    ?.Creature,
                ctx,
                (int)
                this
                    .DynamicVars[
                        RaiseDynamicVar
                            .Key
                    ]
                    .BaseValue
            );
    }

    // -------------------------------------------------
    // HELPERS
    // COUNT DISCARD
    // WITHOUT THIS CARD
    // -------------------------------------------------
    private int
        GetDiscardCount()
    {
        return
            PileType
                .Discard
                .GetPile(
                    this.Owner
                )
                .Cards
                .Count(
                    c =>
                        c != this
                );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this
            .DynamicVars
            .Damage
            .UpgradeValueBy(
                UpgradeDamage
            );

        this
            .DynamicVars[
                RaiseDynamicVar
                    .Key
            ]
            .UpgradeValueBy(
                UpgradeRaise
            );
    }
}

