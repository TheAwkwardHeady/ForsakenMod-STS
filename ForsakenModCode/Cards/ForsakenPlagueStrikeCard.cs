using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Commands;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenPlagueStrikeCard
    : ForsakenModCard
{
    private const int
        Damage =
            10;

    private const int
        UpgradeDamage =
            2;

    public
        ForsakenPlagueStrikeCard()
        : base(
            1,
            CardType.Attack,
            CardRarity.Basic,
            TargetType.AnyEnemy)
    {
    }

    // ------------------
    // KEYWORDS
    // ------------------
    public override
        IEnumerable<CardKeyword>
        CanonicalKeywords
    {
        get
        {
            yield return
                ForsakenKeywords
                    .Plagued;
        }
    }
    

    // ------------------
    // VARIABLES
    // ------------------
    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new DamageVar(
                    Damage,
                    ValueProp.Move
                );
        }
    }

    // ------------------
    // TAGS
    // ------------------
    protected override
        HashSet<CardTag>
        CanonicalTags
        =>
        new()
        {
            CardTag
                .Strike
        };

    // ------------------
    // PLAY
    // ------------------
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
                this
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

    // ------------------
    // UPGRADE
    // ------------------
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