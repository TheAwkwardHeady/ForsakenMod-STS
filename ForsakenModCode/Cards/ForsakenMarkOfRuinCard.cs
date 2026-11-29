using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Commands;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class
    ForsakenMarkOfRuinCard
    : ForsakenModCard
{
    private const int
        Damage =
            15;

    private const int
        UpgradeDamage =
            4;

    public
        ForsakenMarkOfRuinCard()
        : base(
            cost: 1,
            type: CardType.Attack,
            rarity: CardRarity.Common,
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
                    .Corrupted;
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
                new DamageVar(
                    Damage,
                    ValueProp.Move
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
        // HAND
        // ------------------
        var hand =
            PileType
                .Hand
                .GetPile(
                    this.Owner
                );

        // Don't target self
        var candidates =
            hand.Cards
                .Where(
                    c =>
                        c != this
                )
                .ToList();

        if (
            candidates.Count
            == 0
        )
        {
            return;
        }

        // Prefer non-zero-cost cards
        var preferred =
            candidates
                .Where(
                    c =>
                        !c.EnergyCost.CostsX
                        &&
                        c.EnergyCost.GetWithModifiers(
                            CostModifiers.All
                        ) > 0
                )
                .ToList();

        var pool =
            preferred.Count > 0
                ? preferred
                : candidates;

        var targetCard =
            this.Owner
                .RunState
                .Rng
                .CombatCardSelection
                .NextItem(
                    pool
                );

        if (
            targetCard
            == null
        )
        {
            return;
        }

        CorruptedHelper
            .Apply(
                targetCard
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
                UpgradeDamage
            );
    }
}