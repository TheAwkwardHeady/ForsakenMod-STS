using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Entities.Players;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenReapingCard : ForsakenModCard
{
    public ForsakenReapingCard()
        : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }
    
    protected override bool ShouldGlowRedInternal
    {
        get
        {
            var owner = this.Owner;

            return !HasValidTarget(owner);
        }
    }
    // -------------------------------------------------
    // KEYWORDS
    // -------------------------------------------------
    public override
        IEnumerable<CardKeyword>
        CanonicalKeywords
    {
        get
        {

            yield return
                ForsakenKeywords
                    .Virulent;
        }
    }
    // -------------------------------------------------
    // HOVER PREVIEW 
    // -------------------------------------------------
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            foreach (var tip in base.ExtraHoverTips)
                yield return tip;
            yield return HoverTipFactory.FromKeyword(CardKeyword.Exhaust);
            yield return EnergyHoverTip;

            if (CombatState != null && GetBestVirulentFromDiscard(Owner) is { } best and not PlagueCard)
                yield return HoverTipFactory.FromCard(best);
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var owner = this.Owner;
        var creature = owner?.Creature;
        var player = creature?.Player;

        if (owner == null || creature == null || player == null)
            return;

        var target = GetBestVirulentFromDiscard(owner);
        if (target == null)
            return;

        int cost = target.EnergyCost.GetResolved();

        // Exhaust the card
        await CardCmd.Exhaust(ctx, target);

        // Gain energy
        int energyGain = cost >= 2 ? 2 : 1;

        await PlayerCmd.GainEnergy(
            energyGain,
            player
        );
    }

    // -------------------------------------------------
    // PLAYABILITY (RED BORDER / DISABLED)
    // -------------------------------------------------
    public bool CanPlay(PlayerChoiceContext ctx)
    {
        var owner = this.Owner;
        if (owner == null)
            return false;

        return HasValidTarget(owner);
    }

    // -------------------------------------------------
    // GOLD GLOW (high value target)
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

            var best = GetBestVirulentFromDiscard(owner);
            if (best == null)
                return false;

            return best.EnergyCost.GetResolved() >= 2;
        }
    }

    // -------------------------------------------------
    // HELPERS
    // -------------------------------------------------
    private static bool HasValidTarget(Player owner)
    {
        return PileType.Discard
            .GetPile(owner)
            .Cards
            .Any(c => c.Keywords.Contains(ForsakenKeywords.Virulent));
    }

    private static CardModel? GetBestVirulentFromDiscard(Player owner)
    {
        return PileType.Discard
            .GetPile(owner)
            .Cards
            .Where(c => c.Keywords.Contains(ForsakenKeywords.Virulent))
            .OrderByDescending(c => c.EnergyCost.GetResolved())
            .FirstOrDefault();
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.AddKeyword(CardKeyword.Retain);
    }
}