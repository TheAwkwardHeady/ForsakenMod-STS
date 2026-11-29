using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;

using BaseLib.Abstracts;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;

using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenDeathAuraPower
    : CustomPowerModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ForsakenHoverTips.Raise, ForsakenHoverTips.Ghoul];

    // -------------------------------------------------
    // POWER TYPE
    // -------------------------------------------------
    public override PowerType Type
        => PowerType.Buff;

    public override PowerStackType StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // TURN START
    // -------------------------------------------------
    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (
            !participants.Contains(
                this.Owner
            )
        )
        {
            return;
        }

        this.Flash();

        var queue =
            GhoulComponent
                .GetOrCreate(
                    this.Owner
                );

        // -----------------------------
        // ONLY IF SPACE EXISTS
        // -----------------------------
        if (
            queue.Ghouls.Count
            >= queue.Capacity
        )
        {
            return;
        }

        int raiseAmount =
            this.Amount;

        var ghoul =
            new GhoulModel(
                raiseAmount
            );

        await queue.Channel(
            ghoul,
            ForsakenChoiceContext.ForCurrentAction()
        );
    }

    // -------------------------------------------------
    // APPLY / REMOVE
    // -------------------------------------------------
    public override async Task AfterApplied(
        Creature? source,
        MegaCrit.Sts2.Core.Models.CardModel? sourceCard)
    {
        await base.AfterApplied(
            source,
            sourceCard
        );
    }

    public override async Task AfterRemoved(
        Creature source)
    {
        await base.AfterRemoved(
            source
        );
    }
}