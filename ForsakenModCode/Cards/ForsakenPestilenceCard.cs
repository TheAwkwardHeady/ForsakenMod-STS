using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenPestilenceCard()
    : ForsakenModCard(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        IsUpgraded ? [] : [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, IsUpgraded ? ForsakenHoverTips.PlagueCards : ForsakenHoverTips.Virulent];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var exhaust = PileType.Exhaust.GetPile(Owner);
        if (IsUpgraded)
        {
            var plagues = exhaust.Cards.Where(card => card.Tags.Contains(ForsakenTags.Plague)).ToArray();
            if (plagues.Length == 0)
                return;

            CardCmd.Upgrade(plagues, CardPreviewStyle.None);
            await CardPileCmd.Add(plagues, PileType.Discard);
            return;
        }

        var results = new List<CardPileAddResult>();
        foreach (var card in exhaust.Cards.Where(card => card.Keywords.Contains(ForsakenKeywords.Virulent)).ToArray())
        {
            if (CombatManager.Instance.IsOverOrEnding || Owner.Creature.IsDead)
                break;
            if (card.Pile == exhaust)
                results.Add(await CardPileCmd.AddGeneratedCardToCombat(card.CreateClone(), PileType.Discard, Owner));
        }
        PlaguedHelper.PreviewGeneratedCards(results);
    }

    protected override void OnUpgrade()
    {
    }
}
