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
using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenDeathAuraCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Ghoul];


    private const int
        BaseRaise =
            2;

    private const int
        UpgradeRaise =
            2;

    private const int
        SlotGain =
            1;

    public
        ForsakenDeathAuraCard()
        : base(
            cost: 1,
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
        var owner =
            this.Owner;

        var creature =
            owner
                ?.Creature;

        if (
            owner == null
            ||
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
                owner
                    .Character
                    .CastAnimDelay
            );

        // ------------------
        // GAIN SLOT
        // ------------------
        var queue =
            GhoulComponent
                .GetOrCreate(
                    creature
                );

        queue
            .AddCapacity(
                SlotGain
            );

        // ------------------
        // MODIFIED RAISE
        // ------------------
        int raiseAmount =
            RaiseHelper
                .GetModifiedRaise(
                    creature,
                    this
                        .DynamicVars
                        .Values
                        .OfType<
                            RaiseDynamicVar>()
                        .First()
                        .IntValue
                );

        // ------------------
        // APPLY POWER
        // ------------------
        await PowerCmd
            .Apply<
                ForsakenDeathAuraPower>(
                ctx,
                creature,
                raiseAmount,
                creature,
                this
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
            .Values
            .OfType<
                RaiseDynamicVar>()
            .First()
            .UpgradeValueBy(
                UpgradeRaise
            );
    }
}