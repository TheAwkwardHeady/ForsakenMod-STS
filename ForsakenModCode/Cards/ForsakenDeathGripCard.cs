using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenDeathGripCard
    : ForsakenModCard
{
    private const int
        EmpowerCount =
            1;

    private const int
        BaseWeak =
            2;

    private const int
        UpgradeWeak =
            2;

    public
        ForsakenDeathGripCard()
        : base(
            1,
            CardType.Skill,
            CardRarity.Uncommon,
            TargetType.AnyEnemy)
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
                ForsakenKeywords
                    .Empower;

            yield return
                CardKeyword
                    .Exhaust;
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
                new DynamicVar(
                    "Weak",
                    BaseWeak
                );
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
            foreach (var tip in base.ExtraHoverTips)
                yield return tip;

            yield return
                HoverTipFactory
                    .FromPower<
                        StrengthPower>();

            yield return
                HoverTipFactory
                    .FromPower<
                        WeakPower>();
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
        ArgumentNullException
            .ThrowIfNull(
                play.Target
            );

        var target =
            play.Target;

        // ------------------
        // DRAW FIRST
        // ------------------
        await CardPileCmd
            .Draw(
                ctx,
                1,
                this.Owner
            );

        // ------------------
        // EMPOWER
        // ------------------
        int value =
            await DiscardValueHelper
                .DiscardAndSum(
                    ctx,
                    this.Owner,
                    EmpowerCount,
                    this
                );

        if (
            value <= 0
        )
        {
            return;
        }

// ------------------
// TEMP STR DOWN
// ------------------
        await PowerCmd
            .Apply<
                ForsakenTempStrengthLossPower>(
                ctx,
                target,
                value,
                this.Owner
                    .Creature,
                this
            );

// ------------------
// WEAK
// ------------------
        await PowerCmd
            .Apply<
                WeakPower>(
                ctx,
                target,
                this
                    .DynamicVars[
                        "Weak"
                    ]
                    .BaseValue,
                this.Owner
                    .Creature,
                this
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
                "Weak"
            ]
            .UpgradeValueBy(
                UpgradeWeak
            );

        this.AddKeyword(
            CardKeyword
                .Retain
        );
    }
}