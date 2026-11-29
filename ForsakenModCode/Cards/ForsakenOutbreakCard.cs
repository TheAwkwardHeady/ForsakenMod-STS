using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Linq;
using System.Threading.Tasks;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenOutbreakCard : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.PlagueCards];


    public ForsakenOutbreakCard()
        : base(
            1,
            CardType.Skill,
            CardRarity.Uncommon,
            TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var combat = this.CombatState;
        if (combat == null)
            return;

        var ebon = combat.CreateCard<ForsakenEbonPlagueCard>(this.Owner);
        var necro = combat.CreateCard<ForsakenNecroPlagueCard>(this.Owner);
        var blood = combat.CreateCard<ForsakenBloodPlagueCard>(this.Owner);
        var death = combat.CreateCard<ForsakenUndeathPlagueCard>(this.Owner);

        if (this.IsUpgraded)
        {
            CardCmd.Upgrade(ebon);
            CardCmd.Upgrade(necro);
            CardCmd.Upgrade(blood);
            CardCmd.Upgrade(death);
        }
        var r1 = await CardPileCmd.AddGeneratedCardToCombat(
            ebon,
            PileType.Discard,
            ebon.Owner);

        var r2 = await CardPileCmd.AddGeneratedCardToCombat(
            necro,
            PileType.Discard,
            necro.Owner);

        var r3 = await CardPileCmd.AddGeneratedCardToCombat(
            blood,
            PileType.Discard,
            blood.Owner);

        var r4 = await CardPileCmd.AddGeneratedCardToCombat(
            death,
            PileType.Discard,
            death.Owner);
        CardCmd.PreviewCardPileAdd([r1, r2, r3, r4]);
        
        await Cmd.CustomScaledWait(1.5f, 2f);

        var selected =
            (await CardSelectCmd.FromSimpleGrid(
                ctx,
                PileType.Discard.GetPile(this.Owner).Cards,
                this.Owner,
                new CardSelectorPrefs(this.SelectionScreenPrompt, 1)))
            .FirstOrDefault();

        if (selected == null)
            return;

        await CardPileCmd.Add(
            selected,
            PileType.Draw,
            CardPilePosition.Top);
    }

    protected override void OnUpgrade()
    {
    }
}