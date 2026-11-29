using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class
    RaiseHelper
{
    // -------------------------------------------------
    // MODIFIED RAISE
    // -------------------------------------------------
    public static int
        GetModifiedRaise(
            Creature? creature,
            int baseValue)
    {
        if (
            creature == null
        )
        {
            return baseValue;
        }

        int value =
            baseValue;

// ------------------
// PERMANENT + TEMPORARY
// RAISE BONUSES
// ------------------
        foreach (
            var power
            in creature.Powers
        )
        {
            if (
                power
                is ForsakenRaisePower
                or ForsakenTemporaryRaisePower
            )
            {
                value +=
                    power.Amount;
            }
        }

        // ------------------
        // ALL WILL SERVE
        // DEATH SCALING
        // ------------------
        var allWillServe =
            creature
                .GetPower<
                    ForsakenAllWillServePower>();

        if (
            allWillServe
            != null
        )
        {
            value +=
                allWillServe
                    .Amount;
        }

        return
            value < 0
                ? 0
                : value;
    }

    // -------------------------------------------------
    // RAISE
    // -------------------------------------------------
    public static async Task
        Raise(
            Creature? creature,
            PlayerChoiceContext ctx,
            int baseValue)
    {
        if (
            creature == null
        )
        {
            return;
        }

        int raiseAmount =
            GetModifiedRaise(
                creature,
                baseValue
            );

        var queue =
            GhoulComponent
                .GetOrCreate(
                    creature
                );

        await queue
            .Channel(
                new GhoulModel(
                    raiseAmount
                ),
                ctx
            );
    }

    // -------------------------------------------------
    // RAISE MULTIPLE
    // Used for:
    // "Raise into all slots"
    // -------------------------------------------------
    public static async Task
        RaiseMultiple(
            Creature? creature,
            PlayerChoiceContext ctx,
            int baseValue,
            int times)
    {
        if (
            creature == null
            ||
            times <= 0
        )
        {
            return;
        }

        int raiseAmount =
            GetModifiedRaise(
                creature,
                baseValue
            );

        var queue =
            GhoulComponent
                .GetOrCreate(
                    creature
                );

        for (
            int i = 0;
            i < times && queue.Ghouls.Count < queue.Capacity;
            i++
        )
        {
            await queue
                .Channel(
                    new GhoulModel(
                        raiseAmount
                    ),
                    ctx
                );
        }
    }
}