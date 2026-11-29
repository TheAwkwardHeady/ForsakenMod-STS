using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class NecroticPlaguePower : PlaguePower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task BeforeDamageReceived(
        PlayerChoiceContext context,
        Creature target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (dealer != Owner || !props.IsPoweredAttack() || Amount <= 0)
            return;

        Flash();
        await CreatureCmd.Damage(context, Owner, Amount, ValueProp.Unpowered | ValueProp.SkipHurtAnim, Owner);

        // Damage hooks can remove the power while the hit resolves.
        if (!Owner.Powers.Contains(this) || Amount <= 0)
            return;

        SetAmount(Amount - 1);
        if (Amount == 0)
            await PowerCmd.Remove(this);
    }
}
