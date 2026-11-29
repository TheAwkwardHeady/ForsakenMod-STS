using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenAllWillServeCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Raise, ForsakenHoverTips.Ghoul];


    private const int
        StartingRaise =
            1;

    public
        ForsakenAllWillServeCard()
        : base(
            cost: 1,
            type: CardType.Power,
            rarity: CardRarity.Rare,
            target: TargetType.Self)
    {
    }

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
// -------------------------------------------------
// VARIABLES
// -------------------------------------------------
    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new PowerVar<
                    ForsakenAllWillServePower>(
                    StartingRaise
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
            creature
            == null
        )
        {
            return;
        }

        await PowerCmd.Apply<
            ForsakenAllWillServePower>(
            ctx,
            creature,
            this.DynamicVars[
                nameof(ForsakenAllWillServePower)
            ].BaseValue,
            creature,
            this);
    }

// -------------------------------------------------
// UPGRADE
// -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this.AddKeyword(
            CardKeyword.Innate
        );
    }
}