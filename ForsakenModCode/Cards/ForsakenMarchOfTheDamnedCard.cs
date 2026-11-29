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
    ForsakenMarchOfTheDamnedCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Ghoul];


    private const int
        TempSlots =
            3;

    private const int
        BaseRaise =
            1;

    private const int
        UpgradeRaise =
            1;

    public
        ForsakenMarchOfTheDamnedCard()
        : base(
            cost: 1,
            type: CardType.Skill,
            rarity: CardRarity.Rare,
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
        var creature =
            this.Owner
                ?.Creature;

        if (
            creature
            == null
        )
        {
            return;
        }

        // ------------------
        // TEMP SLOTS
        // ------------------
        await PowerCmd
            .Apply<
                ForsakenTemporaryGhoulSlotsPower>(
                ctx,
                creature,
                TempSlots,
                creature,
                this
            );

        var queue =
            GhoulComponent
                .GetOrCreate(
                    creature
                );

        // ------------------
        // OPEN SLOTS
        // ------------------
        int openSlots =
            queue.Capacity
            -
            queue.Ghouls.Count;

        if (
            openSlots
            <= 0
        )
        {
            return;
        }

        // ------------------
        // BASE RAISE
        // ------------------
        int baseRaise =
            this
                .DynamicVars
                .Values
                .OfType<
                    RaiseDynamicVar>()
                .First()
                .IntValue;

        // ------------------
        // FILL EMPTY SLOTS
        // ------------------
        for (
            int i = 0;
            i < openSlots;
            i++
        )
        {
            await RaiseHelper
                .Raise(
                    creature,
                    ctx,
                    baseRaise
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
            .Values
            .OfType<
                RaiseDynamicVar>()
            .First()
            .UpgradeValueBy(
                UpgradeRaise
            );
    }
}