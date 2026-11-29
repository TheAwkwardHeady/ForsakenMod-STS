using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using System;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Cards;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Powers;


public sealed class ForsakenPlagueWardPower : ForsakenModPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => ForsakenHoverTips.PlagueDebuffs;

    // -------------------------------------------------
    // POWER TYPE
    // -------------------------------------------------
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    // -------------------------------------------------
    // DAMAGE REDUCTION
    // -------------------------------------------------
    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        // ------------------
        // ONLY DAMAGE TO OWNER
        // ------------------
        if (target != this.Owner)
            return 1M;

        // ------------------
        // MUST HAVE AN OPPOSING DEALER
        // ------------------
        if (dealer == null || dealer.Side == this.Owner.Side)
            return 1M;

        // ------------------
        // ONLY ENEMY ATTACKS
        // ------------------
        if (!props.IsPoweredAttack())
            return 1M;

        // ------------------
        // CHECK FOR ANY PLAGUE
        // ------------------
        bool plagued =
            dealer.HasPower<EbonPlaguePower>() ||
            dealer.HasPower<NecroticPlaguePower>();

        if (!plagued)
            return 1M;
        return 0.5M;
    }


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

        await PowerCmd.Remove(
            this
        );
    }
}