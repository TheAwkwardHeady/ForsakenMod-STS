using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Interfaces;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenBloodTapCard : ForsakenModCard, IGoldGlowProvider
{
    public ForsakenBloodTapCard()
        : base(
            0,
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
            yield return new HpLossVar(3); // adjust number as needed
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
    public bool ShouldApplyGoldGlow(CardModel card)
    {
        var owner = this.Owner;
        if (owner == null)
            return false;

        return HasBloodInDraw(owner);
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
            this
        );

        // ------------------
        // DRAW PILE
        // ------------------
        var drawPile = PileType.Draw.GetPile(player);
        if (drawPile == null || drawPile.Cards.Count == 0)
            return;

        // ------------------
        // FIND BLOOD CARDS
        // ------------------
        var bloodCards = drawPile.Cards
            .Where(c => c.Tags.Contains(ForsakenTags.Blood))
            .ToList();

        if (bloodCards.Count == 0)
            return;

// ------------------
// MOVE TO HAND
// ------------------
        foreach (var card in bloodCards)
        {
            await CardPileCmd.Add(
                card,
                PileType.Hand.GetPile(player)
            );

            // ------------------
            // VIRULENT AUTO-PLAY
            // ------------------
            if (
                card.Keywords.Contains(
                    ForsakenKeywords.Virulent
                )
            )
            {
                await Cmd.CustomScaledWait(
                    0.05f,
                    0.10f
                );

                await CardCmd.AutoPlay(
                    ctx,
                    card,
                    null
                );
            }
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