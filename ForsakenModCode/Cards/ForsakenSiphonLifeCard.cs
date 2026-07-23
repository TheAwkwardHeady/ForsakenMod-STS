using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Interfaces;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenSiphonLifeCard
    : ForsakenModCard,
      IGoldGlowProvider
{
    public
        ForsakenSiphonLifeCard()
        : base(
            2,
            CardType.Attack,
            CardRarity.Rare,
            TargetType.AnyEnemy)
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
                new DamageVar(
                    11,
                    ValueProp.Move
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
            if (
                this.IsUpgraded
            )
            {
                yield return
                    CardKeyword
                        .Innate;
            }
        }
    }

    // -------------------------------------------------
    // RED GLOW
    // -------------------------------------------------
    protected override bool
        ShouldGlowRedInternal
    {
        get
        {
            if (
                !this.IsMutable
            )
            {
                return false;
            }

            return
                !HasValidTarget(
                    this.Owner
                );
        }
    }

    // -------------------------------------------------
    // GOLD GLOW
    // -------------------------------------------------
    public bool
        ShouldApplyGoldGlow(
            CardModel card)
    {
        if (
            !this.IsMutable
        )
        {
            return false;
        }

        var best =
            GetBestBloodCard(
                this.Owner
            );

        return
            best
                ?.EnergyCost
                .GetResolved()
            >= 2;
    }

    // -------------------------------------------------
    // HOVER PREVIEW
    // -------------------------------------------------
    protected override
        IEnumerable<IHoverTip>
        ExtraHoverTips
    {
        get
        {
            if (
                !this.IsMutable
            )
            {
                yield break;
            }

            var preview =
                GetPreviewBloodCard(
                    this.Owner
                );

            if (
                preview == null
            )
            {
                yield break;
            }

            yield return
                HoverTipFactory
                    .FromCard(
                        preview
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

        var targetCard =
            GetBestBloodCard(
                this.Owner
            );

        if (
            targetCard == null
        )
        {
            return;
        }

        await CardCmd
            .AutoPlay(
                ctx,
                targetCard,
                null
            );
    }

    // -------------------------------------------------
    // PLAYABILITY
    // -------------------------------------------------
    public bool
        CanPlay(
            PlayerChoiceContext ctx)
    {
        return
            HasValidTarget(
                this.Owner
            );
    }

    // -------------------------------------------------
    // HELPERS
    // -------------------------------------------------
    private static bool
        HasValidTarget(
            Player? owner)
    {
        if (
            owner == null
        )
        {
            return false;
        }

        return
            PileType
                .Draw
                .GetPile(
                    owner
                )
                .Cards
                .Any(
                    c =>
                        c.Tags.Contains(
                            ForsakenTags
                                .Blood
                        )
                );
    }

    // -------------------------------------------------
    // GAMEPLAY TARGET
    // -------------------------------------------------
    private static CardModel?
        GetBestBloodCard(
            Player? owner)
    {
        if (
            owner == null
        )
        {
            return null;
        }

        var bloodCards =
            PileType
                .Draw
                .GetPile(
                    owner
                )
                .Cards
                .Where(
                    c =>
                        c.Tags.Contains(
                            ForsakenTags
                                .Blood
                        )
                )
                .ToList();

        if (
            bloodCards.Count
            == 0
        )
        {
            return null;
        }

        int highestCost =
            bloodCards
                .Max(
                    c =>
                        c.EnergyCost
                            .GetResolved()
                );

        var highest =
            bloodCards
                .Where(
                    c =>
                        c.EnergyCost
                            .GetResolved()
                        == highestCost
                )
                .ToList();

        var upgraded =
            highest
                .Where(
                    c =>
                        c.IsUpgraded
                )
                .ToList();

        var pool =
            upgraded.Count > 0
                ? upgraded
                : highest;

        var combatState =
            owner
                .Creature
                ?.CombatState;

        if (
            combatState == null
        )
        {
            return pool
                .FirstOrDefault();
        }

        return combatState
            .RunState
            .Rng
            .CombatTargets
            .NextItem(
                pool
            );
    }

    // -------------------------------------------------
    // HOVER PREVIEW
    // -------------------------------------------------
    private static CardModel?
        GetPreviewBloodCard(
            Player? owner)
    {
        if (
            owner == null
        )
        {
            return null;
        }

        return
            PileType
                .Draw
                .GetPile(
                    owner
                )
                .Cards
                .Where(
                    c =>
                        c.Tags.Contains(
                            ForsakenTags
                                .Blood
                        )
                )
                .OrderByDescending(
                    c =>
                        c.EnergyCost
                            .GetResolved()
                )
                .ThenByDescending(
                    c =>
                        c.IsUpgraded
                )
                .FirstOrDefault();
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
                4
            );
    }
}