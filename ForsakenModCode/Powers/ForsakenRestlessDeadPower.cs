using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;

using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenRestlessDeadPower
    : ForsakenModPower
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
    // NEXT TURN
    // -------------------------------------------------
    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (
            side
            != CombatSide.Player
        )
        {
            return;
        }

        if (
            !participants.Contains(
                this.Owner
            )
        )
        {
            return;
        }

        int raiseAmount =
            this.Amount;

        var queue =
            GhoulComponent
                .GetOrCreate(
                    this.Owner
                );

        await queue
            .Channel(
                new GhoulModel(
                    raiseAmount
                ),
                ForsakenChoiceContext.ForCurrentAction()
            );

        await PowerCmd.Remove(
            this
        );
    }
}