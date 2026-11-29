using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class
    ForsakenDarkRitualCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Raise, ForsakenHoverTips.Ghoul];


    private const int
        RaiseAmount =
            4;

    private const int
        SlotGain =
            1;

    public
        ForsakenDarkRitualCard()
        : base(
            cost: 1,
            type: CardType.Power,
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
                new PowerVar<
                    ForsakenRaisePower>(
                    RaiseAmount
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
        // GAIN SLOT
        // ------------------
        var queue =
            GhoulComponent
                .GetOrCreate(
                    creature
                );

        queue.AddCapacity(
            SlotGain
        );

        int raiseAmount =
            this
                .DynamicVars
                .Values
                .OfType<
                    PowerVar<
                        ForsakenRaisePower>>()
                .First()
                .IntValue;

        await PowerCmd
            .Apply<
                ForsakenRaisePower>(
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
                PowerVar<
                    ForsakenRaisePower>>()
            .First()
            .UpgradeValueBy(
                2
            );
    }
}