using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models.Powers;
using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenGhoulCallCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Ghoul, EnergyHoverTip];


    private const int
        BaseRaise =
            6;

    private const int
        UpgradeRaise =
            3;

    public
        ForsakenGhoulCallCard()
        : base(
            cost: 2,
            type: CardType.Skill,
            rarity: CardRarity.Uncommon,
            target: TargetType.None)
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

        var queue =
            GhoulComponent
                .GetOrCreate(
                    creature
                );

        int baseRaise =
            this
                .DynamicVars[
                    "Raise"
                ]
                .IntValue;

        await RaiseHelper
            .Raise(
                creature,
                ctx,
                baseRaise
            );
        // ------------------
        // NEXT SKILL COSTS 0
        // ------------------
        await PowerCmd.Apply<
            FreeSkillPower>(
            ctx,
            creature,
            1,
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
            .DynamicVars[
                "Raise"
            ]
            .UpgradeValueBy(
                UpgradeRaise
            );
    }
}