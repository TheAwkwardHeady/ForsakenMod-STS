using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;

using BaseLib.Utils;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

[Pool(typeof(TokenCardPool))]
public sealed class
    ForsakenUndeathPlagueCard
    : PlagueCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Ghoul];


    private const int
        BaseRaise =
            4;

    private const int
        UpgradeRaise =
            2;

    public
        ForsakenUndeathPlagueCard()
        : base(
            cost: 3,
            type: CardType.Skill,
            rarity: CardRarity.Token,
            target: TargetType.Self)
    {
    }

    // -------------------------------------------------
    // KEYWORDS
    // -------------------------------------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [.. base.CanonicalKeywords, ForsakenKeywords.Raise];

    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new RaiseDynamicVar(
                    BaseRaise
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
        var creature =
            this.Owner
                ?.Creature;

        if (
            creature == null
        )
        {
            return;
        }

        int baseRaise =
            this
                .DynamicVars[
                    "Raise"
                ]
                .IntValue;

        await RaiseHelper
            .Raise(
                creature,
                ctx,
                baseRaise
            );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this
            .DynamicVars[
                "Raise"
            ]
            .UpgradeValueBy(
                UpgradeRaise
            );
    }
}