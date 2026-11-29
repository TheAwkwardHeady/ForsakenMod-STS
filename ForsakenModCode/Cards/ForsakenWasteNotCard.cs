using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenWasteNotCard
    : ForsakenModCard
{
    private const int
        BaseDamage =
            9;

    private const int
        UpgradeDamage =
            3;

    public
        ForsakenWasteNotCard()
        : base(
            1,
            CardType.Attack,
            CardRarity.Common,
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

        var owner =
            this.Owner;

        if (
            owner == null
        )
        {
            return;
        }

        // ------------------
        // DAMAGE
        // ------------------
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

// ------------------
// SELECT CARD
// Survivor-style UI
// ------------------
        var selected =
            (
                await CardSelectCmd
                    .FromHandForDiscard(
                        ctx,
                        owner,
                        new CardSelectorPrefs(
                            this
                                .SelectionScreenPrompt,
                            1
                        ),
                        null,
                        this
                    )
            )
            .FirstOrDefault();

        // ------------------
        // TOP DECK
        // ------------------
        if (
            selected != null
        )
        {
            await CardPileCmd
                .Add(
                    selected,
                    PileType.Draw,
                    CardPilePosition.Top
                );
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
                UpgradeDamage
            );
    }
}