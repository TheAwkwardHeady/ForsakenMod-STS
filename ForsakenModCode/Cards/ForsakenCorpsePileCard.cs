using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Saves.Runs;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenCorpsePileCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Ghoul];


    private const int
        BaseRaise =
            4;

    private const int
        UpgradeRaisePerDeath =
            2;

    private int
        _currentRaise =
            BaseRaise;

    // -------------------------------------------------
    // SAVED VALUE
    // -------------------------------------------------
    [SavedProperty]
    public int
        CurrentRaise
    {
        get =>
            _currentRaise;

        set
        {
            this.AssertMutable();

            _currentRaise =
                value;

            this
                .DynamicVars
                .Values
                .OfType<
                    RaiseDynamicVar>()
                .First()
                .BaseValue =
                    value;
        }
    }

    public
        ForsakenCorpsePileCard()
        : base(
            1,
            CardType.Skill,
            CardRarity.Rare,
            TargetType.Self)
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
                    .Raise;
        }
    }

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
        await RaiseHelper
            .Raise(
                this.Owner
                    ?.Creature,
                ctx,
                this.CurrentRaise
            );
    }

    // -------------------------------------------------
    // GHOUL DIED
    // -------------------------------------------------
    public void
        OnGhoulDeath()
    {
        int increase =
            this.IsUpgraded
                ? UpgradeRaisePerDeath
                : 1;

        this.CurrentRaise +=
            increase;

        if (
            this.DeckVersion
            is ForsakenCorpsePileCard
                deckVersion
        )
        {
            deckVersion
                .CurrentRaise +=
                    increase;
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
    }
}