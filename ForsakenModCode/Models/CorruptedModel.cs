using BaseLib.Abstracts;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Models;

public sealed class CorruptedModel() : CustomSingletonModel(CustomSingletonModel.HookType.Combat)
{
    internal static void InitializeCombatDecks(CombatState combat)
    {
        foreach (var player in combat.Players)
        foreach (var card in PileType.Draw.GetPile(player).Cards)
            InitializePrintedCorrupted(card);
    }

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card.CloneOf is { } source && card.Keywords.Contains(ForsakenKeywords.Corrupted)
            && CorruptedHelper.GetAmount(source) is > 0 and var amount)
            CorruptedHelper.GetOrCreate(card).Amount = amount;
        else
            InitializePrintedCorrupted(card);

        return Task.CompletedTask;
    }

    private static void InitializePrintedCorrupted(CardModel card)
    {
        if (card.Keywords.Contains(ForsakenKeywords.Corrupted)
            && card.CanonicalKeywords.Contains(ForsakenKeywords.Corrupted)
            && CorruptedHelper.GetAmount(card) == 0)
        {
            CorruptedHelper.Apply(card);
        }
    }

    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        var card = play.Card;
        if (CorruptedHelper.GetAmount(card) > 0)
        {
            CardCmd.RemoveKeyword(card, ForsakenKeywords.Corrupted);
            CorruptedHelper.Remove(card);
        }
        return Task.CompletedTask;
    }
}
