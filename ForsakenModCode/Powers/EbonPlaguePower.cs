using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class EbonPlaguePower : PlaguePower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDamageGiven(PlayerChoiceContext context, Creature? dealer,
        DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        var attacker = dealer?.Player ?? dealer?.PetOwner;
        if (target != Owner || attacker == null || attacker.Creature.IsDead || dealer!.Side == Owner.Side
            || !props.IsPoweredAttack() || Amount <= 0)
            return;

        Flash();
        SetAmount(Amount - 1);
        if (Amount == 0)
            await PowerCmd.Remove(this);

        if (!CombatManager.Instance.IsOverOrEnding)
            await CardPileCmd.Draw(context, 1, attacker);
    }
}
