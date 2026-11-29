using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenObliterateCard
    : ForsakenModCard
{
    private const int
        BaseCost =
            10;

    public
        ForsakenObliterateCard()
        : base(
            BaseCost,
            CardType.Attack,
            CardRarity.Rare,
            TargetType.AnyEnemy)
    {
    }

    // -----------------------------
    // VARIABLES
    // -----------------------------
    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new DamageVar(
                    35M,
                    ValueProp.Move
                );
        }
    }

    // -----------------------------
    // PLAY
    // -----------------------------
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

    // -----------------------------
    // UPGRADE
    // -----------------------------
    protected override void
        OnUpgrade()
    {
        this
            .DynamicVars
            .Damage
            .UpgradeValueBy(
                10M
            );
    }

    // -----------------------------
    // COST
    // Reduced by discard pile size
    // -----------------------------
    public override bool
        TryModifyEnergyCostInCombat(
            CardModel card,
            decimal currentCost,
            out decimal modifiedCost)
    {
        modifiedCost =
            currentCost;

        if (
            card != this
        )
        {
            return false;
        }

        var discardPile =
            PileType
                .Discard
                .GetPile(
                    this.Owner
                );


        int discardCount =
            discardPile
                .Cards
                .Count;

        decimal reducedCost =
            BaseCost
            - discardCount;

        modifiedCost =
            decimal.Max(
                0,
                decimal.Min(
                    currentCost,
                    reducedCost
                )
            );

        return true;
    }
}