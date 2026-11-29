using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenArmyOfTheDeadCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Ghoul];


    public
        ForsakenArmyOfTheDeadCard()
        : base(
            2,
            CardType.Skill,
            CardRarity.Uncommon,
            TargetType.None)
    {
    }

    // -------------------------------------------------
    // DYNAMIC VARS
    // -------------------------------------------------
    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new RaiseDynamicVar(
                    4
                );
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
                CardKeyword
                    .Exhaust;
            
            yield return
                ForsakenKeywords
                    .Raise;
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

        var queue =
            GhoulComponent
                .GetOrCreate(
                    creature
                );

        // -------------------------------
        // +2 CAPACITY
        // -------------------------------
        queue.AddBaseCapacity(
            2
        );

        // -------------------------------
        // MODIFIED RAISE
        // -------------------------------
        int raise =
            RaiseHelper
                .GetModifiedRaise(
                    creature,
                    this
                        .DynamicVars[
                            "Raise"
                        ]
                        .IntValue
                );

        // -------------------------------
        // CHANNEL 2 GHOULS
        // -------------------------------
        await queue
            .Channel(
                new GhoulModel(
                    raise
                ),
                ctx
            );

        await queue
            .Channel(
                new GhoulModel(
                    raise
                ),
                ctx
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
                3
            );
    }
}