using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenBloodPactCard
    : ForsakenModCard
{
    private const int
        BaseBlock =
            5;

    private const int
        UpgradeBlock =
            3;

    private const int
        EmpowerCount =
            1;

    private const int
        Multiplier =
            2;

    public override bool
        GainsBlock
        => true;

    public
        ForsakenBloodPactCard()
        : base(
            1,
            CardType.Skill,
            CardRarity.Basic,
            TargetType.Self)
    {
    }

    // -------------------------------------------------
    // TAGS
    // -------------------------------------------------
    protected override
        HashSet<CardTag>
        CanonicalTags
    {
        get
        {
            return new()
            {
                ForsakenTags
                    .Blood
            };
        }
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
                new BlockVar(
                    BaseBlock,
                    ValueProp.Move
                );
        }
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
                    .Empower;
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
        // DRAW FIRST
        // ------------------
        await CardPileCmd
            .Draw(
                ctx,
                1,
                owner
            );

        // ------------------
        // BASE BLOCK
        // ------------------
        decimal totalBlock =
            this
                .DynamicVars
                .Block
                .BaseValue;

        // ------------------
        // EMPOWER
        // ------------------
        int empowerValue =
            await DiscardValueHelper
                .DiscardAndSum(
                    ctx,
                    owner,
                    EmpowerCount,
                    this
                );

        if (
            empowerValue > 0
        )
        {
            totalBlock +=
                empowerValue
                *
                Multiplier;
        }

        // ------------------
        // GAIN BLOCK
        // ------------------
        await CreatureCmd
            .GainBlock(
                creature,
                totalBlock,
                ValueProp.Move,
                play
            );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this
            .EnergyCost
            .UpgradeBy(
                -1
            );

        this
            .DynamicVars
            .Block
            .UpgradeValueBy(
                UpgradeBlock
            );
    }
}