using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Models;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenBloodBoilCard
    : ForsakenModCard
{
    private const int
        BaseDamage =
            6;

    private const int
        UpgradeDamage =
            3;

    private const ValueProp
        DamageProps =
            ValueProp.Move;

    public
        ForsakenBloodBoilCard()
        : base(
            1,
            CardType.Attack,
            CardRarity.Uncommon,
            TargetType.AllEnemies)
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
                    .Virulent;
        }
    }
    // -------------------------------------------------
    // TAGS
    // -------------------------------------------------
    protected override
        HashSet<CardTag>
        CanonicalTags
        =>
        new()
        {
            ForsakenTags
                .Blood
        };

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
                    BaseDamage,
                    DamageProps
                );
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await HitAllEnemies(context, play);
        if (Owner.Creature.IsAlive && !CombatManager.Instance.IsOverOrEnding)
            await ForsakenKeywordModel.DrawForBloodBoil(context, Owner, () => HitAllEnemies(context, play));
    }

    private async Task HitAllEnemies(PlayerChoiceContext context, CardPlay play)
    {
        if (CombatState is { } combat && Owner.Creature.IsAlive && !CombatManager.Instance.IsOverOrEnding)
            await CreatureCmd.Damage(context, combat.HittableEnemies, DynamicVars.Damage.BaseValue,
                DamageProps, Owner.Creature, this, play);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
}
