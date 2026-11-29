using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Linq;
using System.Threading.Tasks;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenDefileCard : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];


    public ForsakenDefileCard()
        : base(
            2,
            CardType.Skill,
            CardRarity.Uncommon,
            TargetType.Self)
    {
    }

    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var discardPile = PileType.Discard.GetPile(this.Owner);

        if (discardPile.Cards.Count == 0)
            return;

        var prefs = new CardSelectorPrefs(
            this.SelectionScreenPrompt,
            1);

        var selected = await CardSelectCmd.FromSimpleGrid(
            ctx,
            discardPile.Cards,
            this.Owner,
            prefs);

        var card = selected.FirstOrDefault();

        if (card == null)
            return;

        card.ExhaustOnNextPlay = true;

        await CardCmd.AutoPlay(ctx, card, null);
        
    }

    protected override void OnUpgrade()
    {
        this.EnergyCost.UpgradeBy(-1);
    }
}