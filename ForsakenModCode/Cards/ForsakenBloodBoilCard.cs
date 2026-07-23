using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using Godot;
using MegaCrit.Sts2.Core.HoverTips;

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
                            .Virulent
                    );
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

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task
        OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        var owner =
            this.Owner;

        if (
            owner == null
        )
        {
            return;
        }

        // ------------------
        // INITIAL HIT
        // ------------------
        await HitAllEnemies(
            ctx
        );

        // ------------------
        // RESET TRACKER
        // ------------------
        VirulentTrackerHelper
            .Reset();

        // ------------------
        // CHAIN LOOP
        // ------------------
        while (true)
        {
            // DRAW
            await CardPileCmd
                .Draw(
                    ctx,
                    1,
                    owner
                );

            // ------------------
            // LET VIRULENT
            // RESOLVE
            // ------------------
            await Cmd
                .CustomScaledWait(
                    0.15f,
                    0.25f
                );

            int triggers =
                VirulentTrackerHelper
                    .GetTriggers();
            GD.Print(
                $"Tracker={VirulentTrackerHelper.GetTriggers()}"
            );
            if (
                triggers <= 0
            )
            {
                break;
            }

            // ------------------
            // RESET BEFORE LOOP
            // ------------------
            VirulentTrackerHelper
                .Reset();

            // ------------------
            // DAMAGE PER TRIGGER
            // ------------------
            for (
                int i = 0;
                i < triggers;
                i++
            )
            {
                await HitAllEnemies(
                    ctx
                );
            }

            await Cmd
                .CustomScaledWait(
                    0.1f,
                    0.2f
                );
        }
    }

    // -------------------------------------------------
    // DAMAGE
    // SIMULTANEOUS AOE
    // -------------------------------------------------
    private async Task
        HitAllEnemies(
            PlayerChoiceContext ctx)
    {
        var combat =
            this.CombatState;

        var creature =
            this.Owner
                ?.Creature;

        if (
            combat == null
            ||
            creature == null
        )
        {
            return;
        }

        await CreatureCmd
            .Damage(
                new BlockingPlayerChoiceContext(),
                combat
                    .HittableEnemies,
                this
                    .DynamicVars
                    .Damage
                    .BaseValue,
                DamageProps,
                creature,
                null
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