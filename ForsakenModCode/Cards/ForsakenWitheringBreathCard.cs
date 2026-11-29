using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenWitheringBreathCard
    : ForsakenModCard
{
    private const string
        WeakKey =
            "Weak";

    private const string
        PlagueKey =
            "Plague";

    public
        ForsakenWitheringBreathCard()
        : base(
            1,
            CardType.Attack,
            CardRarity.Common,
            TargetType.AllEnemies)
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
            // AoE damage
            yield return
                new DamageVar(
                    5,
                    ValueProp.Move
                );

            // Weak
            yield return
                new DynamicVar(
                    WeakKey,
                    1
                );

            // Necrotic Plague
            yield return
                new DynamicVar(
                    PlagueKey,
                    3
                );
        }
    }

    // -------------------------------------------------
    // HOVER TIPS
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

            yield return
                HoverTipFactory
                    .FromPower<
                        NecroticPlaguePower>();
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
        var combat =
            this.CombatState;

        if (
            combat == null
        )
        {
            return;
        }

        // -----------------------------
        // DAMAGE ALL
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
            .TargetingAllOpponents(
                combat
            )
            .WithHitFx(
                "vfx/vfx_attack_slash"
            )
            .Execute(
                ctx
            );

        // -----------------------------
        // APPLY DEBUFFS
        // -----------------------------
        foreach (
            var enemy
            in combat
                .HittableEnemies
        )
        {
            if (
                !enemy
                    .IsAlive
            )
            {
                continue;
            }

            await PowerCmd
                .Apply<
                    WeakPower>(
                    ctx,
                    enemy,
                    this
                        .DynamicVars[
                            WeakKey
                        ]
                        .BaseValue,
                    this.Owner
                        .Creature,
                    this
                );

            await PowerCmd
                .Apply<
                    NecroticPlaguePower>(
                    ctx,
                    enemy,
                    this
                        .DynamicVars[
                            PlagueKey
                        ]
                        .BaseValue,
                    this.Owner
                        .Creature,
                    this
                );
        }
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
                3
            );

        this
            .DynamicVars[
                PlagueKey
            ]
            .UpgradeValueBy(
                2
            );
    }
}