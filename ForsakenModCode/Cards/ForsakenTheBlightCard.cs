using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Models;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenTheBlightCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Virulent];


    private const int
        BaseDamage =
            4;

    private const int
        UpgradeDamage =
            2;

    public
        ForsakenTheBlightCard()
        : base(
            4,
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
                    BaseDamage,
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
            yield return
                CardKeyword
                    .Exhaust;

            if (
                this.IsUpgraded
            )
            {
                yield return
                    CardKeyword
                        .Retain;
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
        // FIND VIRULENT IN EXHAUST
        // -----------------------------
        var virulentCards =
            PileType
                .Exhaust
                .GetPile(
                    this.Owner
                )
                .Cards
                .Where(
                    c =>
                        c.Keywords
                            .Contains(
                                ForsakenKeywords
                                    .Virulent
                            )
                )
                .ToList();

        // -----------------------------
        // PLAY ALL VIRULENT
        // -----------------------------
        foreach (
            var card
            in virulentCards
        )
        {
            if (CombatManager.Instance.IsOverOrEnding || Owner.Creature.IsDead)
                return;

            if (card.Pile?.Type != PileType.Exhaust || card.Owner != Owner
                || !card.Keywords.Contains(ForsakenKeywords.Virulent))
                continue;

            await CardCmd
                .AutoPlay(
                    ctx,
                    card,
                    null
                );
        }

        // -----------------------------
        // VIRULENT COUNT
        // -----------------------------
        int triggerCount = CombatManager.Instance.History.CardPlaysFinished.Count(
            entry => entry.HappenedThisTurn(CombatState) && entry.CardPlay.Player == Owner
                && ForsakenKeywordModel.WasVirulent(entry.CardPlay));

        if (
            triggerCount <= 0
        )
        {
            return;
        }

        // -----------------------------
        // TARGET MAY HAVE DIED
        // -----------------------------
        if (
            !target.IsAlive || Owner.Creature.IsDead || CombatManager.Instance.IsOverOrEnding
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
            .WithHitCount(
                triggerCount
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
        this
            .DynamicVars
            .Damage
            .UpgradeValueBy(
                UpgradeDamage
            );
    }
}