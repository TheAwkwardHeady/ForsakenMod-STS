using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Helpers;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Audio.Debug;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenBloodTapCard : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.BloodCards];


    public ForsakenBloodTapCard()
        : base(
            1,
            CardType.Skill,
            CardRarity.Uncommon,
            TargetType.Self)
    {
    }

    // -------------------------------------------------
    // VARIABLES (HP LOSS)
    // -------------------------------------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new HpLossVar(3); 
        }
    }

    // -------------------------------------------------
    // KEYWORDS
    // -------------------------------------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return CardKeyword.Exhaust;
        }
    }

    protected override HashSet<CardTag> CanonicalTags =>
        new()
        {
            ForsakenTags.Blood
        };

    // -------------------------------------------------
    // RED GLOW
    // -------------------------------------------------
    protected override bool ShouldGlowRedInternal
    {
        get
        {
            var owner = this.Owner;
            if (owner == null)
                return false;

            return !HasBloodInDraw(owner);
        }
    }

    // -------------------------------------------------
    // GOLD GLOW
    // -------------------------------------------------
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            if (Pile?.Type != PileType.Hand)
                return false;

            var owner = this.Owner;
            if (owner == null)
                return false;

            return HasBloodInDraw(owner);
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
        var creature = player.Creature;

        // ------------------
        // HP LOSS
        // ------------------
        await CreatureCmd.Damage(
            ctx,
            creature,
            this.DynamicVars.HpLoss.BaseValue,
            ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move,
            this,
            play
        );

        if (creature.CombatState is not { } combat || creature.IsDead || CombatManager.Instance.IsOverOrEnding)
            return;

        var draw = PileType.Draw.GetPile(player);
        var hand = PileType.Hand.GetPile(player);
        var bloodCards = draw.Cards.Where(card => card.Tags.Contains(ForsakenTags.Blood)).ToArray();
        if (bloodCards.Length == 0)
            return;

        if (!Hook.ShouldDraw(combat, player, false, out var preventer))
        {
            if (preventer != null)
                await Hook.AfterPreventingDraw(combat, preventer);
            return;
        }


        foreach (var card in bloodCards)
        {
            if (creature.CombatState != combat || creature.IsDead || CombatManager.Instance.IsOverOrEnding
                || hand.Cards.Count >= CardPile.MaxCardsInHand)
                break;

            if (card.Owner != player || card.Pile != draw)
                continue;

            var result = await CardPileCmd.Add(card, hand);
            if (!result.success || creature.CombatState != combat)
                continue;

            CombatManager.Instance.History.CardDrawn(combat, card, fromHandDraw: false);
            await Hook.AfterCardDrawn(combat, ctx, card, fromHandDraw: false);
            card.InvokeDrawn();
            NDebugAudioManager.Instance?.Play("card_deal.mp3", 0.25f, PitchVariance.Small);
        }
    }

    // -------------------------------------------------
    // HELPERS
    // -------------------------------------------------
    private static bool HasBloodInDraw(Player owner)
    {
        return PileType.Draw
            .GetPile(owner)
            .Cards
            .Any(c => c.Tags.Contains(ForsakenTags.Blood));
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.RemoveKeyword(CardKeyword.Exhaust);

    }
}