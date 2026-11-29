using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;


namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenBoneLashCard
    : ForsakenModCard
{
    public override bool
        GainsBlock
        => true;

    public
        ForsakenBoneLashCard()
        : base(
            1,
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
            yield return
                new DamageVar(
                    6,
                    ValueProp.Move
                );

            yield return
                new BlockVar(
                    6,
                    ValueProp.Move
                );
        }
    }

    // -------------------------------------------------
// RED GLOW
// NO VALID TARGET
// -------------------------------------------------
    protected override bool
        ShouldGlowRedInternal
    {
        get
        {
            var combat =
                this
                    .CombatState;

            if (
                combat == null
            )
            {
                return false;
            }

            // Red if NO enemy
            // has a debuff
            return
                !combat
                    .HittableEnemies
                    .Any(
                        enemy =>
                            enemy.IsAlive
                            &&
                            enemy
                                .Powers
                                .Any(
                                    p =>
                                        p.Type
                                        ==
                                        PowerType
                                            .Debuff
                                )
                    );
        }
    }

// -------------------------------------------------
// GOLD GLOW
// ANY VALID TARGET
// -------------------------------------------------
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            if (Pile?.Type != PileType.Hand)
                return false;

            var combat =
                this
                    .CombatState;

            if (
                combat == null
            )
            {
                return false;
            }

            return
                combat
                    .HittableEnemies
                    .Any(
                        enemy =>
                            enemy.IsAlive
                            &&
                            enemy
                                .Powers
                                .Any(
                                    p =>
                                        p.Type
                                        ==
                                        PowerType
                                            .Debuff
                                )
                    );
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
        // CHECK ANY DEBUFF
        // -----------------------------
        bool hasDebuff =
            target
                .Powers
                .Any(
                    p =>
                        p.Type
                        ==
                        PowerType
                            .Debuff
                );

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
        // BONUS BLOCK
        // -----------------------------
        if (
            !hasDebuff
        )
        {
            return;
        }

        await CreatureCmd
            .GainBlock(
                creature,
                this
                    .DynamicVars
                    .Block,
                play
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
                3
            );

        this
            .DynamicVars
            .Block
            .UpgradeValueBy(
                4
            );
    }
}