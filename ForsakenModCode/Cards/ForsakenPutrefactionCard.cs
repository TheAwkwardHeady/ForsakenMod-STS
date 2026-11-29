using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class
    ForsakenPutrefactionCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, HoverTipFactory.FromPower<NecroticPlaguePower>()];


    public
        ForsakenPutrefactionCard()
        : base(
            cost: 0,
            type: CardType.Attack,
            rarity: CardRarity.Rare,
            target: TargetType.AnyEnemy)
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
                    .Plagued;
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
                new CalculationBaseVar(
                    0
                );

            yield return
                new ExtraDamageVar(
                    1
                );

            yield return
                new CalculatedDamageVar(
                    ValueProp.Move
                )
                .WithMultiplier(
                    (
                        card,
                        target
                    ) =>
                    {
                        if (
                            target == null
                        )
                        {
                            return 0;
                        }

                        var plague =
                            target
                                .GetPower<
                                    NecroticPlaguePower>();

                        return
                            plague?.Amount
                            ?? 0;
                    }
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
        if (
            play.Target
            is not
            {
                IsAlive: true
            } target
        )
        {
            return;
        }

        await DamageCmd
            .Attack(
                this
                    .DynamicVars
                    .CalculatedDamage
            )
            .FromCard(
                this,
                play
            )
            .Targeting(
                target
            )
            .WithHitFx(
                "vfx/vfx_attack_slash"
            )
            .Execute(
                ctx
            );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        // Upgraded plague generated
        // through PlaguedHelper.
    }
}