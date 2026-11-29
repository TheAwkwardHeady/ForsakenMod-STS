using MegaCrit.Sts2.Core.HoverTips;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class
    ForsakenWrittenInBloodPower
    : ForsakenModPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VigorPower>()];

    public override PowerType
        Type
        => PowerType.Buff;

    public override PowerStackType
        StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // AFTER DEBUFF APPLIED
    // -------------------------------------------------
    public override async Task
        AfterPowerAmountChanged(
            PlayerChoiceContext ctx,
            PowerModel power,
            decimal amount,
            Creature? applier,
            CardModel? cardSource)
    {
        // ------------------
        // VALIDATION
        // ------------------
        if (
            amount == 0M
            ||
            applier
            != this.Owner
            ||
            power.Owner
                .Side
            ==
            this.Owner
                .Side
            ||
            power.GetTypeForAmount(
                amount
            )
            != PowerType
                .Debuff
            ||
            power
                is ITemporaryPower
        )
        {
            return;
        }

        this.Flash();

        // ------------------
        // GAIN VIGOR
        // ------------------
        await PowerCmd
            .Apply<
                VigorPower>(
                ctx,
                this.Owner,
                this.Amount,
                this.Owner,
                null
            );
    }
}