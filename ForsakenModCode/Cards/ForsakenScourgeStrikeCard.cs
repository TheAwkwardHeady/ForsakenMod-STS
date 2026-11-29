using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenScourgeStrikeCard
    : ForsakenModCard
{
    private const string
        CalculatedHitsKey =
            "CalculatedHits";

    public
        ForsakenScourgeStrikeCard()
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

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            // Damage per hit
            yield return
                new DamageVar(
                    7,
                    ValueProp.Move
                );

            // Calculation display
            yield return
                new CalculationBaseVar(
                    0
                );

            yield return
                new CalculationExtraVar(
                    1
                );

            // Skills in hand
            yield return
                new CalculatedVar(
                    CalculatedHitsKey
                )
                .WithMultiplier(
                    (
                        card,
                        _
                    ) =>
                        PileType
                            .Hand
                            .GetPile(
                                card.Owner
                            )
                            .Cards
                            .Count(
                                c =>
                                    c.Type
                                    ==
                                    CardType
                                        .Skill
                            )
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

        int hitCount =
            (int)(
                (
                    CalculatedVar
                )
                this.DynamicVars[
                    CalculatedHitsKey
                ]
            )
            .Calculate(
                target
            );

        if (
            hitCount <= 0
        )
        {
            return;
        }

        await DamageCmd
            .Attack(
                this
                    .DynamicVars
                    .Damage
                    .BaseValue
            )
            .WithHitCount(
                hitCount
            )
            .FromCard(
                this,
                play
            )
            .Targeting(
                target
            )
            .WithHitFx(
                "vfx/vfx_attack_slash",
                tmpSfx:
                    "dagger_throw.mp3"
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
        this
            .DynamicVars
            .Damage
            .UpgradeValueBy(
                2
            );
    }
}