using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;

using ForsakenMod.ForsakenModCode.Models;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenVileContagionPower : ForsakenModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    private int _triggersThisTurn = 0;

    private int MaxTriggers => (int)this.Amount;

    // -------------------------------------------------
    // RESET EACH TURN
    // -------------------------------------------------
    public override Task AfterEnergyResetLate(
        MegaCrit.Sts2.Core.Entities.Players.Player player)
    {
        if (player == this.Owner.Player)
            _triggersThisTurn = 0;

        return Task.CompletedTask;
    }

    // -------------------------------------------------
    // AFTER CARD PLAYED
    // -------------------------------------------------
    public override async Task AfterCardPlayed(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        // ------------------
        // OWNER CHECK (FIXED)
        // ------------------
        if (play.Player != this.Owner.Player)
            return;

        // ------------------
        // VIRULENT AT PLAY TIME
        // ------------------
        if (!ForsakenKeywordModel.WasVirulent(play))
            return;

        // ------------------
        // CAP
        // ------------------
        if (_triggersThisTurn >= MaxTriggers)
            return;

        _triggersThisTurn++;

        await PlayerCmd.GainEnergy(
            1,
            this.Owner.Player
        );
    }
}