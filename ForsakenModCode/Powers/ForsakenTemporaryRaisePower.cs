using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ForsakenMod.ForsakenModCode.Powers;


public sealed class
    ForsakenTemporaryRaisePower
    : ForsakenModPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ForsakenHoverTips.Raise];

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

        await PowerCmd
            .Remove(
                this
            );
    }
}