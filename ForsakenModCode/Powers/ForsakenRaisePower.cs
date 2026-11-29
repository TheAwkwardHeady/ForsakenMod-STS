using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace ForsakenMod.ForsakenModCode.Powers;


public sealed class
    ForsakenRaisePower
    : ForsakenModPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ForsakenHoverTips.Raise, ForsakenHoverTips.Ghoul];

    public override PowerType
        Type
        => PowerType.Buff;

    public override PowerStackType
        StackType
        => PowerStackType.Counter;
}