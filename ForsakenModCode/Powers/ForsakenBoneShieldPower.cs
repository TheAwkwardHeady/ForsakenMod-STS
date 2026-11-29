using MegaCrit.Sts2.Core.HoverTips;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class
    ForsakenBoneShieldPower
    : ForsakenModPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];

    public override
        PowerType Type
        => PowerType.Buff;

    public override
        PowerStackType StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // CARD DISCARDED
    // -------------------------------------------------
    public override
        async Task AfterCardDiscarded(
            PlayerChoiceContext ctx,
            CardModel card)
    {
        if (
            card.Owner
                .Creature
            != this.Owner
        )
        {
            return;
        }

        this.Flash();

        await CreatureCmd
            .GainBlock(
                this.Owner,
                this.Amount,
                ValueProp.Move,
                null
            );
    }
}