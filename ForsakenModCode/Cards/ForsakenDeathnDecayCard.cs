using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Helpers;
using Godot;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenDeathnDecayCard
    : ForsakenModCard
{
    private const int
        BaseEmpower =
            2;

    private const int
        UpgradeEmpower =
            1;

    private const int
        EmpowerMultiplier =
            2;

    public
        ForsakenDeathnDecayCard()
        : base(
            3,
            CardType.Attack,
            CardRarity.Rare,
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
                    8M,
                    ValueProp.Move
                );

            yield return
                new DynamicVar(
                    "Empower",
                    BaseEmpower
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
        var combat =
            this.CombatState;

        var owner =
            this.Owner;

        var creature =
            owner
                ?.Creature;

        if (
            combat == null
            ||
            owner == null
            ||
            creature == null
        )
        {
            return;
        }

        // ------------------
        // EMPOWER
        // ------------------
        int empower =
            this
                .DynamicVars[
                    "Empower"
                ]
                .IntValue;

        int totalCost =
            await DiscardValueHelper
                .DiscardAndSum(
                    ctx,
                    owner,
                    empower,
                    this
                );

        // ------------------
        // DOUBLE VALUE
        // ------------------
        totalCost *=
            EmpowerMultiplier;

        decimal damage =
            this
                .DynamicVars
                .Damage
                .BaseValue
            +
            totalCost;

        // ------------------
        // DEBUG
        // ------------------
        GD.Print(
            $"DeathAndDecay: Empower={empower}"
        );

        GD.Print(
            $"DeathAndDecay: TotalCost={totalCost}"
        );

        GD.Print(
            $"DeathAndDecay: FinalDamage={damage}"
        );

        // ------------------
        // SNAPSHOT ENEMIES
        // ------------------
        var enemies =
            combat
                .HittableEnemies
                .ToList();

        // ------------------
        // HIT ALL
        // ------------------
        await CreatureCmd
            .Damage(
                ctx,
                enemies,
                damage,
                ValueProp.Move,
                creature,
                this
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
                4M
            );

        this
            .DynamicVars[
                "Empower"
            ]
            .UpgradeValueBy(
                UpgradeEmpower
            );
    }
}