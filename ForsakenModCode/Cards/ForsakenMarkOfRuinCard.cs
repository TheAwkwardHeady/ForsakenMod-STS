using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;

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
    // HOVER TIPS
    // References Corrupted,
    // but is not itself Corrupted
    // -------------------------------------------------
    protected override
        IEnumerable<IHoverTip>
        ExtraHoverTips
    {
        get
        {
            yield return
                HoverTipFactory
                    .FromKeyword(
                        ForsakenKeywords
                            .Corrupted
                    );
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
                this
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

        // ------------------
        // DON'T TARGET SELF
        // ------------------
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

        // ------------------
        // PREFER NON-ZERO COST
        // ------------------
        var preferred =
            candidates
                .Where(
                    c =>
                        !c.EnergyCost
                            .CostsX
                        &&
                        c.EnergyCost
                            .GetWithModifiers(
                                CostModifiers.All
                            )
                        > 0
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

        // ------------------
        // CORRUPT
        // ------------------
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