using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenDeathnDecayCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Empower];


    private const int
        BaseEmpower =
            2;

    private const int
        UpgradeEmpower =
            1;

    private const int
        EmpowerMultiplier =
            2;

    public
        ForsakenDeathnDecayCard()
        : base(
            3,
            CardType.Attack,
            CardRarity.Rare,
            TargetType.AllEnemies)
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
            foreach (
                var variable
                in base
                    .CanonicalVars
            )
            {
                yield return
                    variable;
            }

            yield return
                new DamageVar(
                    8M,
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
    // PLAY
    // -------------------------------------------------
    protected override async Task
        OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        var combat =
            this.CombatState;

        var owner =
            this.Owner;

        if (
            combat == null
            ||
            owner == null
        )
        {
            return;
        }

        // ------------------
        // EMPOWER
        // ------------------
        int empower =
            this
                .DynamicVars[
                    "Empower"
                ]
                .IntValue;

        int totalCost =
            await DiscardValueHelper
                .DiscardAndSum(
                    ctx,
                    owner,
                    empower,
                    this
                );

        // ------------------
        // DOUBLE VALUE
        // ------------------
        totalCost *=
            EmpowerMultiplier;

        decimal damage =
            this
                .DynamicVars
                .Damage
                .BaseValue
            +
            totalCost;

        await DamageCmd.Attack(damage)
            .FromCard(this, play)
            .TargetingAllOpponents(combat)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(ctx);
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
                4M
            );

        this
            .DynamicVars[
                "Empower"
            ]
            .UpgradeValueBy(
                UpgradeEmpower
            );
    }
}