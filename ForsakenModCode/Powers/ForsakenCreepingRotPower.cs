using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class
    ForsakenCreepingRotPower
    : ForsakenModPower
{
    public override PowerType
        Type
        => PowerType.Buff;

    public override PowerStackType
        StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // END OF TURN
    // -------------------------------------------------
    public override async Task
        AfterSideTurnEnd(
            PlayerChoiceContext ctx,
            CombatSide side,
            IEnumerable<Creature> participants)
    {
        if (
            !participants.Contains(
                this.Owner
            )
        )
        {
            return;
        }

        var combat =
            this.Owner
                .CombatState;

        if (
            combat == null
        )
        {
            return;
        }

        // -------------------------------------------------
        // SNAPSHOT ENEMIES
        // Prevent collection-modified exceptions
        // if enemies die during iteration.
        // -------------------------------------------------
        var enemies =
            combat
                .GetOpponentsOf(
                    this.Owner
                )
                .Where(
                    e =>
                        e.IsAlive
                )
                .ToList();

        if (
            enemies.Count
            == 0
        )
        {
            return;
        }

        bool triggered =
            false;

        foreach (
            var enemy
            in enemies
        )
        {
            // Enemy may have died
            // after snapshot creation.
            if (
                !enemy.IsAlive
            )
            {
                continue;
            }

            int plagueAmount =
                enemy
                    .Powers
                    .OfType<
                        PlaguePower>()
                    .Sum(
                        p =>
                            (int)
                            p.Amount
                    );

            if (
                plagueAmount
                <= 0
            )
            {
                continue;
            }

            triggered =
                true;

            await CreatureCmd
                .Damage(
                    ctx,
                    enemy,
                    plagueAmount,
                    ValueProp.Unpowered,
                    this.Owner,
                    null
                );
        }

        if (
            triggered
        )
        {
            this.Flash();
        }
    }
}