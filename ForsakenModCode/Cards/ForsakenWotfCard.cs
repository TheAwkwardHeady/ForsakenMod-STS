using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.HoverTips;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenWotfCard
    : ForsakenModCard
{
    public
        ForsakenWotfCard()
        : base(
            cost: 0,
            type: CardType.Skill,
            rarity: CardRarity.Uncommon,
            target: TargetType.Self)
    {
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
                CardKeyword
                    .Ethereal;

        }
    }
    // -------------------------------------------------
// HOVER TIPS
// -------------------------------------------------
    protected override
        IEnumerable<IHoverTip>
        ExtraHoverTips
    {
        get
        {
            yield return
                HoverTipFactory
                    .FromKeyword(
                        ForsakenKeywords
                            .Corrupted
                    );
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task
        OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        var owner =
            this.Owner;

        if (
            owner == null
        )
        {
            return;
        }

        // ------------------
        // DISCARD PILE
        // ------------------
        var discard =
            owner
                .Piles
                .FirstOrDefault(
                    p =>
                        p.Type
                        == PileType
                            .Discard
                );

        if (
            discard == null
            ||
            discard.Cards.Count
            == 0
        )
        {
            return;
        }

        // ------------------
        // SELECT CARD
        // ------------------
        var selected =
            await CardSelectCmd
                .FromSimpleGrid(
                    ctx,
                    discard
                        .Cards,
                    owner,
                    new CardSelectorPrefs(
                        this
                            .SelectionScreenPrompt,
                        1
                    )
                );

        var card =
            selected
                .FirstOrDefault();

        if (
            card == null
        )
        {
            return;
        }

        // ------------------
        // MOVE TO HAND
        // ------------------
        await CardPileCmd
            .Add(
                card,
                PileType
                    .Hand
            );

        // ------------------
        // CORRUPT
        // ------------------
        CorruptedHelper
            .Apply(
                card
            );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this.RemoveKeyword(
            CardKeyword
                .Ethereal
        );
    }
}