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
using MegaCrit.Sts2.Core.HoverTips;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenWanderingPlagueCard : ForsakenModCard
{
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

        // -------------------------------------------------
        // CREATE FIRST PLAGUE (DO NOT AUTO ADD)
        // -------------------------------------------------
        var plague1 = PlaguedHelper.CreateRandomPlague(
            this,
            PileType.Discard,
            autoAdd: false);

        if (plague1 == null)
            return;

        var r1 = await CardPileCmd.AddGeneratedCardToCombat(
            plague1,
            PileType.Discard,
            plague1.Owner);

        // -------------------------------------------------
        // CREATE SECOND PLAGUE (SAME TYPE)
        // -------------------------------------------------
        var plague2 = combat.CreateCard(
            ModelDb.GetById<CardModel>(plague1.Id),
            player);

        // Apply upgrade rules (match helper behavior)
        bool shouldUpgrade = this.IsUpgraded;

        var aura = player.Creature.GetPower<ForsakenUnholyAuraPower>();
        if (aura != null && aura.ShouldUpgradeGeneratedPlagues())
            shouldUpgrade = true;

        if (shouldUpgrade && plague2.IsUpgradable)
        {
            plague2.UpgradeInternal();
            plague2.FinalizeUpgradeInternal();
        }

        // Add second plague
        var r2 = await CardPileCmd.AddGeneratedCardToCombat(
            plague2,
            PileType.Discard,
            plague2.Owner);

        // -------------------------------------------------
        // PREVIEW BOTH
        // -------------------------------------------------
        CardCmd.PreviewCardPileAdd([r1, r2]);
    }

    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        // upgrade handled entirely in helper + generation logic
    }
}