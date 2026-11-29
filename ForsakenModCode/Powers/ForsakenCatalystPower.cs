using ForsakenMod.ForsakenModCode.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class
    ForsakenCatalystPower
    : ForsakenModPower
{
    public override PowerType
        Type
        => PowerType.Buff;

    public override PowerStackType
        StackType
        => PowerStackType.Counter;

    protected override
        IEnumerable<IHoverTip>
        ExtraHoverTips
    {
        get
        {
            foreach (var tip in ForsakenHoverTips.PlagueDebuffs)
                yield return tip;
            yield return
                HoverTipFactory
                    .FromPower<
                        PoisonPower>();
        }
    }

    // -------------------------------------------------
    // PLAGUE APPLIED
    // -> ALSO APPLY POISON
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
        // MUST BE FROM OWNER
        // ------------------
        if (
            applier
            != this.Owner
        )
        {
            return;
        }

        // ------------------
        // ONLY PLAGUES
        // ------------------
        if (
            power is not
            (
                NecroticPlaguePower
                or
                EbonPlaguePower
            )
        )
        {
            return;
        }

        // ------------------
        // NEED TARGET
        // ------------------
        var target =
            power.Owner;

        if (
            target == null
        )
        {
            return;
        }

        this.Flash();

        await PowerCmd
            .Apply<
                PoisonPower>(
                ctx,
                target,
                amount,
                this.Owner,
                cardSource
            );
    }
}