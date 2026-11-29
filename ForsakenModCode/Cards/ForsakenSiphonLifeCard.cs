using ForsakenMod.ForsakenModCode.Helpers;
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

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenSiphonLifeCard
    : ForsakenModCard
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
            return
                !HasValidTarget(
                    this.Owner
                );
        }
    }

    // -------------------------------------------------
    // GOLD GLOW
    // -------------------------------------------------
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            if (Pile?.Type != PileType.Hand)
                return false;

            var best = GetBestBloodCards(Owner).FirstOrDefault();

            return
                best
                    ?.EnergyCost
                    .GetResolved()
                >= 2;
        }
    }

    // -------------------------------------------------
    // HOVER PREVIEW
    // -------------------------------------------------
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            foreach (var tip in base.ExtraHoverTips)
                yield return tip;
            yield return ForsakenHoverTips.BloodCards;

            if (CombatState == null)
                yield break;

            foreach (var card in GetBestBloodCards(Owner).DistinctBy(card => (card.Id, card.IsUpgraded)))
            {
                if (card is not PlagueCard)
                    yield return HoverTipFactory.FromCard(card);
            }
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

        // -----------------------------
        // DAMAGE
        // -----------------------------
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

        // -----------------------------
        // FIND TARGET CARD
        // -----------------------------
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

        // -----------------------------
        // PLAY CARD
        // -----------------------------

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
    private static bool HasValidTarget(Player? owner) =>
        owner?.Creature.CombatState != null &&
        PileType.Draw.GetPile(owner).Cards.Any(card => card.Tags.Contains(ForsakenTags.Blood));

    private static CardModel? GetBestBloodCard(Player owner)
    {
        var candidates = GetBestBloodCards(owner);
        return candidates.Count == 0 ? null : owner.Creature.CombatState?.RunState.Rng.CombatTargets.NextItem(candidates);
    }

    private static IReadOnlyList<CardModel> GetBestBloodCards(Player owner)
    {
        if (owner.Creature.CombatState == null)
            return [];

        var bloodCards = PileType.Draw.GetPile(owner).Cards
            .Where(card => card.Tags.Contains(ForsakenTags.Blood)).ToArray();
        if (bloodCards.Length == 0)
            return [];

        int highestCost = bloodCards.Max(card => card.EnergyCost.GetResolved());
        var highest = bloodCards.Where(card => card.EnergyCost.GetResolved() == highestCost).ToArray();
        var upgraded = highest.Where(card => card.IsUpgraded).ToArray();
        return upgraded.Length > 0 ? upgraded : highest;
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