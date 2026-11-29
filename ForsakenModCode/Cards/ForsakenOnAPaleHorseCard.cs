using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class
    ForsakenOnAPaleHorseCard
    : ForsakenModCard
{
    public
        ForsakenOnAPaleHorseCard()
        : base(
            cost: 3,
            type: CardType.Attack,
            rarity: CardRarity.Rare,
            target: TargetType.AnyEnemy)
    {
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
                        PileType
                            .Discard
                            .GetPile(
                                card.Owner
                            )
                            .Cards
                            .Count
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
                "vfx/vfx_attack_blunt"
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
            .EnergyCost
            .UpgradeBy(
                -1
            );
    }
}