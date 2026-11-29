using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenBlackDeathCard
    : ForsakenModCard
{
    private const string VarKey =
        "Power";

    public ForsakenBlackDeathCard()
        : base(
            3,
            CardType.Skill,
            CardRarity.Rare,
            TargetType.AnyEnemy)
    {
    }

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return new DynamicVar(
                VarKey,
                3
            );
        }
    }

    // -------------------------------------------------
    // KEYWORDS
    // -------------------------------------------------
    public override IEnumerable<CardKeyword>
        CanonicalKeywords
    {
        get
        {
            yield return CardKeyword.Sly;
        }
    }

    // -------------------------------------------------
    // HOVER TIPS
    // -------------------------------------------------
    protected override IEnumerable<IHoverTip>
        ExtraHoverTips
    {
        get
        {
            foreach (var tip in base.ExtraHoverTips)
                yield return tip;

            yield return HoverTipFactory
                .FromPower<WeakPower>();

            yield return HoverTipFactory
                .FromPower<VulnerablePower>();

            yield return HoverTipFactory
                .FromPower<PoisonPower>();

            yield return HoverTipFactory
                .FromPower<NecroticPlaguePower>();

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
                play.Target);

        var target =
            play.Target;

        var source =
            this.Owner
                .Creature;

        int amount =
            this.DynamicVars[
                VarKey]
                .IntValue;

        await PowerCmd.Apply<
            WeakPower>(
            ctx,
            target,
            amount,
            source,
            this);

        await PowerCmd.Apply<
            VulnerablePower>(
            ctx,
            target,
            amount,
            source,
            this);

        await PowerCmd.Apply<
            PoisonPower>(
            ctx,
            target,
            amount,
            source,
            this);

        await PowerCmd.Apply<
            NecroticPlaguePower>(
            ctx,
            target,
            amount,
            source,
            this);
        
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this.DynamicVars[
            VarKey]
            .UpgradeValueBy(
                3
            );
    }
}