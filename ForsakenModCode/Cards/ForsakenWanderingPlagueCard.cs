using MegaCrit.Sts2.Core.HoverTips;
using System.Threading.Tasks;
using System.Collections.Generic;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenWanderingPlagueCard : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.PlagueCards];


    public ForsakenWanderingPlagueCard()
        : base(
            2,
            CardType.Skill,
            CardRarity.Uncommon,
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
            yield return 
                CardKeyword
                    .Sly;
            yield return
                ForsakenKeywords
                    .Corrupted;
            
        }
    }

    // -------------------------------------------------
    // PLAY (triggered when discarded via Sly)
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var player = this.Owner;
        var combat = player?.Creature?.CombatState;

        if (player == null || combat == null)
            return;

        if (!PlaguedHelper.CanGenerate(player))
            return;

        var first = PlaguedHelper.CreateRandomPlague(combat, player, IsUpgraded);
        var second = PlaguedHelper.CreatePlague(combat, player, ModelDb.GetById<CardModel>(first.Id), IsUpgraded);
        var results = await CardPileCmd.AddGeneratedCardsToCombat([first, second], PileType.Discard, player);
        CardCmd.PreviewCardPileAdd(results);
    }

    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        // upgrade handled entirely in helper + generation logic
    }
}