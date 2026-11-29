using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Patches;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenDarkWhispersPower : ForsakenModPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ForsakenHoverTips.Virulent];

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public async Task PlayEarlierDiscards(PlayerChoiceContext context)
    {
        var candidates = CombatManager.Instance.History.Entries.OfType<CardDiscardedEntry>()
            .Where(entry => entry.Actor == Owner && entry.HappenedThisTurn(CombatState))
            .Select(entry => entry.Card)
            .Distinct()
            .ToArray();

        foreach (var card in candidates)
            await PlayDiscard(context, card);
    }

    public override Task AfterCardDiscarded(PlayerChoiceContext context, CardModel card)
    {
        // Sly already autoplays, so exit early
        if (card.IsSlyThisTurn || !CanPlayDiscard(card))
            return Task.CompletedTask;

        return ForsakenDiscardBatchPatch.TryDefer(context, () => PlayDiscard(context, card))
            ? Task.CompletedTask
            : PlayDiscard(context, card);
    }

    private bool CanPlayDiscard(CardModel card) =>
        card.Owner.Creature == Owner && Owner.IsAlive && Owner.CombatState?.CurrentSide == Owner.Side
        && !CombatManager.Instance.IsOverOrEnding && card.Pile?.Type == PileType.Discard
        && card.Keywords.Contains(ForsakenKeywords.Virulent);

    private async Task PlayDiscard(PlayerChoiceContext context, CardModel card)
    {
        if (!CanPlayDiscard(card))
            return;

        var history = CombatManager.Instance.History.Entries.Reverse();
        foreach (var entry in history)
        {
            if (entry is CardDiscardedEntry discarded && discarded.Card == card && discarded.Actor == Owner)
                break;
            if (entry is CardPlayFinishedEntry played && played.CardPlay.Card == card)
                return;
        }

        Flash();
        await CardCmd.AutoPlay(context, card, null);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext context, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
            await PowerCmd.Remove(this);
    }
}
