using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class PlaguedHelper
{
    public static bool CanGenerate(Player owner) =>
        owner.Creature.IsAlive && owner.Creature.CombatState != null && !CombatManager.Instance.IsOverOrEnding;

    public static CardModel CreateRandomPlague(ICombatState combat, Player owner, bool upgrade)
    {
        var template = combat.RunState.Rng.CombatCardGeneration.NextItem(PlagueRegistry.GetAllPlagues())!;
        return CreatePlague(combat, owner, template, upgrade);
    }

    public static CardModel CreatePlague(ICombatState combat, Player owner, CardModel template, bool upgrade)
    {
        var card = combat.CreateCard(template, owner);
        if (upgrade && card.IsUpgradable)
            CardCmd.Upgrade(card);

        return card;
    }

    public static Task<CardPileAddResult> AddRandomPlague(Player owner, PileType pile, bool upgrade = false)
    {
        var card = CreateRandomPlague(owner.Creature.CombatState!, owner, upgrade);
        return CardPileCmd.AddGeneratedCardToCombat(card, pile, owner);
    }

    internal static void PreviewGeneratedCards(IReadOnlyList<CardPileAddResult> results)
    {
        var style = results.Count > 5 ? CardPreviewStyle.MessyLayout : CardPreviewStyle.HorizontalLayout;
        CardCmd.PreviewCardPileAdd(results, style: style);
    }
}
