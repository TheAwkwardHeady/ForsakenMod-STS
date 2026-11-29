using MegaCrit.Sts2.Core.HoverTips;
using System.Threading.Tasks;
using System.Collections.Generic;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;

using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenUnholyPactCard : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.PlagueCards];


    private const int EmpowerCount = 2;

    public ForsakenUnholyPactCard()
        : base(
            1,
            CardType.Skill,
            CardRarity.Rare,
            TargetType.Self)
    {
    }

    // -------------------------------------------------
    // KEYWORD
    // -------------------------------------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Empower;
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var player = this.Owner;

        // ------------------
        // DRAW 2
        // ------------------
        await CardPileCmd.Draw(ctx, 2, player);

        // ------------------
        // EMPOWER (discard + sum)
        // ------------------
        int empowerValue = await DiscardValueHelper.DiscardAndSum(
            ctx,
            player,
            EmpowerCount,
            this);

        if (empowerValue <= 0)
            return;

        // ------------------
        // GENERATE PLAGUES
        // ------------------
        var results = new List<CardPileAddResult>();
        for (int i = 0; i < empowerValue && PlaguedHelper.CanGenerate(player); i++)
            results.Add(await PlaguedHelper.AddRandomPlague(player, PileType.Discard, IsUpgraded));
        PlaguedHelper.PreviewGeneratedCards(results);
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        // No stat change — upgrade changes behavior
    }
}
