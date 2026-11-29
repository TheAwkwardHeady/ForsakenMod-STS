using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Extensions;
using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenRestlessDeadCard
    : ForsakenModCard
{
    private const int BaseRaise = 4;
    private const int UpgradeRaise = 2;

    public ForsakenRestlessDeadCard()
        : base(
            cost: 1,
            type: CardType.Skill,
            rarity: CardRarity.Common,
            target: TargetType.Self)
    {
    }

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return new RaiseDynamicVar(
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
    // HOVER
    // -------------------------------------------------
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Ghoul];

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var creature = this.Owner?.Creature;
        if (creature == null)
            return;

        // ------------------
        // RAISE VALUE
        // ------------------
        int baseRaise =
            this.DynamicVars
                .Raise()
                .IntValue;

        int raiseAmount =
            RaiseHelper.GetModifiedRaise(
                creature,
                baseRaise
            );

        // ------------------
        // CHANNEL GHOUL
        // ------------------
        var queue =
            GhoulComponent.GetOrCreate(
                creature
            );

        await queue.Channel(
            new GhoulModel(
                raiseAmount
            ),
            ctx
        );

        // ------------------
        // NEXT TURN POWER
        // ------------------
        await PowerCmd.Apply<
            ForsakenRestlessDeadPower>(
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
    protected override void OnUpgrade()
    {
        this.DynamicVars
            .Raise()
            .UpgradeValueBy(
                UpgradeRaise
            );
    }
}