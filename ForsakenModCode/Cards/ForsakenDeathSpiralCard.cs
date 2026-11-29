using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenDeathSpiralCard
    : ForsakenModCard
{
    private const int
        EmpowerCount =
            2;

    public
        ForsakenDeathSpiralCard()
        : base(
            2,
            CardType.Attack,
            CardRarity.Uncommon,
            TargetType.AnyEnemy)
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
                    .Empower;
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
                    4,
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

        // -----------------------------
        // EMPOWER
        // -----------------------------
        int hitCount =
            await DiscardValueHelper
                .DiscardAndSum(
                    ctx,
                    this.Owner,
                    EmpowerCount,
                    this
                );

        if (
            hitCount <= 0 || !target.IsAlive
        )
        {
            return;
        }

        // -----------------------------
        // MULTI HIT
        // -----------------------------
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
                3
            );
    }
}