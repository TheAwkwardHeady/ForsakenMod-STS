using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Ghouls;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenDarkCommandCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Ghoul];


    private const string
        RaiseKey =
            "Raise";

    public
        ForsakenDarkCommandCard()
        : base(
            1,
            CardType.Attack,
            CardRarity.Uncommon,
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
            yield return
                new DamageVar(
                    9,
                    ValueProp.Move
                );

            yield return
                new DynamicVar(RaiseKey, 3);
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

        var creature =
            this.Owner
                ?.Creature;

        if (
            creature == null
        )
        {
            return;
        }

        // -----------------------------
        // DEAL DAMAGE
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
        // GHOUL QUEUE
        // -----------------------------
        var queue =
            GhoulComponent
                .Get(
                    creature
                );

        if (
            queue == null
            ||
            queue.Ghouls.Count == 0
        )
        {
            return;
        }

        int raiseBonus =
            this
                .DynamicVars[
                    RaiseKey
                ]
                .IntValue;

        // -----------------------------
        // BUFF ALL GHOULS
        // -----------------------------
        queue
            .AddStacksToAll(
                raiseBonus
            );

        // -----------------------------
        // TARGET SURVIVED
        // -----------------------------
        if (
            !target
                .IsAlive
        )
        {
            return;
        }

        // -----------------------------
        // COMMAND ATTACK
        // -----------------------------
        await queue
            .CommandAttackTarget(
                ctx,
                target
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
                4
            );

        this
            .DynamicVars[
                RaiseKey
            ]
            .UpgradeValueBy(
                2
            );
    }
}