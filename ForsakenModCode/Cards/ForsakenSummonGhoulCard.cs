using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Ghouls;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenSummonGhoulCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Ghoul];


    private const int
        BaseDamage =
            4;

    private const int
        BaseEmpower =
            1;

    private const int
        UpgradeEmpower =
            1;

    public
        ForsakenSummonGhoulCard()
        : base(
            cost: 0,
            type: CardType.Attack,
            rarity: CardRarity.Uncommon,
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
                new DamageVar(
                    BaseDamage,
                    ValueProp.Move
                );

            yield return
                new DynamicVar(
                    "Empower",
                    BaseEmpower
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
                ForsakenKeywords
                    .Empower;
            yield return
                ForsakenKeywords
                    .Raise;
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (Owner is not { } owner || play.Target is not { IsAlive: true } target)
            return;

        var creature = owner.Creature;
        var combat = creature.CombatState;
        int discardedCost = await DiscardValueHelper.DiscardAndSum(
            ctx, owner, DynamicVars["Empower"].IntValue, this);

        if (target.IsAlive)
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue + discardedCost)
                .FromCard(this, play)
                .Targeting(target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(ctx);
        }

        if (discardedCost > 0 && combat != null && creature.CombatState == combat
            && creature.IsAlive && !CombatManager.Instance.IsOverOrEnding)
        {
            var queue = GhoulComponent.GetOrCreate(creature);
            int openSlots = queue.Capacity - queue.Ghouls.Count;
            await RaiseHelper.RaiseMultiple(creature, ctx, discardedCost, openSlots);
        }
    }

    protected override bool
        ShouldGlowRedInternal
    {
        get
        {
            var creature =
                this.Owner
                    ?.Creature;

            if (
                creature == null
            )
            {
                return false;
            }

            var queue =
                GhoulComponent
                    .Get(
                        creature
                    );

            if (
                queue == null
            )
            {
                return false;
            }

            return
                queue.Ghouls.Count
                >=
                queue.Capacity;
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this
            .DynamicVars[
                "Empower"
            ]
            .UpgradeValueBy(
                UpgradeEmpower
            );
    }
}
