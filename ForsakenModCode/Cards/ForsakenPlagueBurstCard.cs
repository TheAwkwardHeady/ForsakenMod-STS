using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenPlagueBurstCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, .. ForsakenHoverTips.PlagueDebuffs];


    private const string
        SplashDamageKey =
            "Splash";

    public
        ForsakenPlagueBurstCard()
        : base(
            2,
            CardType.Attack,
            CardRarity.Uncommon,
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
            // Primary hit
            yield return
                new DamageVar(
                    7,
                    ValueProp.Move
                );

            // AoE per plague
            yield return
                new DamageVar(
                    SplashDamageKey,
                    2,
                    ValueProp.Move
                );
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (play.Target is not { IsAlive: true } target || CombatState is not { } combat)
            return;

        var creature = Owner.Creature;
        int plagueStacks = target.Powers.OfType<PlaguePower>().Sum(power => power.Amount);
        decimal splashDamage = DynamicVars[SplashDamageKey].BaseValue * plagueStacks;

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, play)
            .Targeting(target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(ctx);

        if (splashDamage > 0 && creature.IsAlive && creature.CombatState == combat
            && !CombatManager.Instance.IsOverOrEnding)
        {
            await CreatureCmd.Damage(ctx, combat.HittableEnemies, splashDamage,
                ValueProp.Move | ValueProp.Unpowered, creature, this, play);
        }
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

        this
            .DynamicVars[
                SplashDamageKey
            ]
            .UpgradeValueBy(
                2
            );
    }
}