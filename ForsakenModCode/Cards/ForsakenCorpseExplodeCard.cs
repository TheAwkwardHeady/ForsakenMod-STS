using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenCorpseExplodeCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Ghoul];


    private const int
        BaseRaise =
           4;

    private const int
        BaseDamage =
            3;

    private const int
        UpgradeDamage =
            2;

    public
        ForsakenCorpseExplodeCard()
        : base(
            cost: 2,
            type: CardType.Power,
            rarity: CardRarity.Uncommon,
            target: TargetType.Self)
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
                new RaiseDynamicVar(
                    BaseRaise
                );

            yield return
                new DynamicVar(
                    "Damage",
                    BaseDamage
                );
        }
    }

    public override
        IEnumerable<CardKeyword>
        CanonicalKeywords
    {
        get
        {

            yield return
                ForsakenKeywords
                    .Raise;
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
        var creature =
            this.Owner
                ?.Creature;

        if (
            creature == null
        )
        {
            return;
        }

        // ------------------
        // CAST ANIMATION
        // ------------------
        await CreatureCmd
            .TriggerAnim(
                creature,
                "Cast",
                this.Owner
                    .Character
                    .CastAnimDelay
            );
        
        // ------------------
        // APPLY POWER
        // ------------------
        await PowerCmd
            .Apply<
                ForsakenCorpseExplodePower>(
                ctx,
                creature,
                this
                    .DynamicVars[
                        "Damage"
                    ]
                    .IntValue,
                creature,
                this
            );

        // ------------------
        // RAISE
        // ------------------
        int baseRaise =
            this
                .DynamicVars
                .Values
                .OfType<
                    RaiseDynamicVar>()
                .First()
                .IntValue;

        await RaiseHelper
            .Raise(
                creature,
                ctx,
                baseRaise
            );

  
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this
            .DynamicVars[
                "Damage"
            ]
            .UpgradeValueBy(
                UpgradeDamage
            );
    }
}