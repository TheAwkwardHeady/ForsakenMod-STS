using BaseLib.Abstracts;

using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenRunicEmpowermentCard
    : ForsakenModCard
{
    private const int
        BaseCards =
            2;

    private const int
        UpgradeCards =
            1;

    public
        ForsakenRunicEmpowermentCard()
        : base(
            cost: 0,
            type: CardType.Skill,
            rarity: CardRarity.Rare,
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
                    .Exhaust;
            yield return
                ForsakenKeywords
                    .Corrupted;
        }
    }

    // -------------------------------------------------
    // HOVER TIPS
    // -------------------------------------------------
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [
            .. base.ExtraHoverTips,
            HoverTipFactory.Static(StaticHoverTip.ReplayStatic),
            HoverTipFactory.FromKeyword(CardKeyword.Ethereal),
        ];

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

        int maxCards =
            this.IsUpgraded
                ? BaseCards
                    + UpgradeCards
                : BaseCards;

        // ------------------
        // SELECT CARDS
        // ------------------
        var selected =
            await CardSelectCmd
                .FromHand(
                    ctx,
                    owner,
                    new CardSelectorPrefs(
                        new LocString(
                            "card_selection",
                            "GENERIC_SELECT"
                        ),
                        0,
                        maxCards
                    ),
                    c =>
                        c != this,
                    this
                );

        // ------------------
        // MODIFY CARDS
        // ------------------
        foreach (
            var card
            in selected
        )
        {
            // ------------------
            // CORRUPT
            // ------------------
            CorruptedHelper
                .Apply(
                    card
                );

            // ------------------
            // REPLAY
            // ------------------
            card
                .BaseReplayCount
                += 1;

            // ------------------
            // ETHEREAL
            // ------------------
            CardCmd
                .ApplyKeyword(
                    card,
                    CardKeyword
                        .Ethereal
                );
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        // 2 -> 3 targets
    }
}