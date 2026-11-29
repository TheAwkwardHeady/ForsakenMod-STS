using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenFesteringStrikeCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, HoverTipFactory.FromPower<NecroticPlaguePower>()];


    private const int
        BaseDamage =
            14;

    private const int
        UpgradeDamage =
            4;

    private const int
        BasePlague =
            8;

    private const int
        UpgradePlague =
            3;

    public
        ForsakenFesteringStrikeCard()
        : base(
            2,
            CardType.Attack,
            CardRarity.Uncommon,
            TargetType.AnyEnemy)
    {
    }

    // ------------------
    // TAGS
    // ------------------
    protected override
        HashSet<CardTag>
        CanonicalTags
        =>
        new()
        {
            CardTag
                .Strike
        };

    // ------------------
    // VARIABLES
    // ------------------
    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new DamageVar(
                    BaseDamage,
                    ValueProp.Move
                );

            yield return
                new DynamicVar(
                    "Plague",
                    BasePlague
                );
        }
    }

    // ------------------
    // PLAY
    // ------------------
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

        // ------------------
        // DAMAGE
        // ------------------
        await DamageCmd
            .Attack(
                this
                    .DynamicVars
                    .Damage
                    .BaseValue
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

        // ------------------
        // APPLY PLAGUE
        // ------------------
        await PowerCmd
            .Apply<
                NecroticPlaguePower>(
                ctx,
                target,
                this
                    .DynamicVars[
                        "Plague"
                    ]
                    .IntValue,
                this.Owner
                    .Creature,
                this
            );
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void
        OnUpgrade()
    {
        this
            .DynamicVars
            .Damage
            .UpgradeValueBy(
                UpgradeDamage
            );

        this
            .DynamicVars[
                "Plague"
            ]
            .UpgradeValueBy(
                UpgradePlague
            );
    }
}