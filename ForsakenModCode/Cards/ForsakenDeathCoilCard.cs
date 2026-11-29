using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenDeathCoilCard
    : ForsakenModCard
{
    private const string
        WeakKey =
            "Weak";

    public
        ForsakenDeathCoilCard()
        : base(
            0,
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
                    4,
                    ValueProp.Move
                );

            yield return
                new DynamicVar(
                    WeakKey,
                    1
                );
        }
    }

    // -------------------------------------------------
    // HOVER
    // -------------------------------------------------
    protected override
        IEnumerable<IHoverTip>
        ExtraHoverTips
    {
        get
        {
            foreach (var tip in base.ExtraHoverTips)
                yield return tip;

            yield return
                HoverTipFactory
                    .FromPower<
                        WeakPower>();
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
        if (
            play.Target
            == null
        )
        {
            return;
        }

        var target =
            play.Target;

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
                "vfx/vfx_attack_blunt",
                tmpSfx:
                    "blunt_attack.mp3"
            )
            .Execute(
                ctx
            );

        // -----------------------------
        // APPLY WEAK
        // -----------------------------
        await PowerCmd
            .Apply<
                WeakPower>(
                ctx,
                target,
                this
                    .DynamicVars[
                        WeakKey
                    ]
                    .BaseValue,
                this.Owner
                    .Creature,
                this
            );
    }

    // -------------------------------------------------
    // RETURN TO HAND
    // -------------------------------------------------
    public override
        async Task
        AfterCardPlayedLate(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        if (
            play.Card
                .Owner
            != this.Owner
        )
        {
            return;
        }

        if (
            play.Card
                .Type
            != CardType
                .Attack
        )
        {
            return;
        }

        if (
            play
                .Resources
                .EnergyValue
            < 2
        )
        {
            return;
        }

        if (
            this
                .Pile
                ?.Type
            != PileType
                .Discard
        )
        {
            return;
        }

        await CardPileCmd
            .Add(
                this,
                PileType
                    .Hand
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
            .Damage
            .UpgradeValueBy(
                2
            );

        this
            .DynamicVars[
                WeakKey
            ]
            .UpgradeValueBy(
                1
            );
    }
}