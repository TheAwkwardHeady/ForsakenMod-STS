using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenInevitabilityCard
    : ForsakenModCard
{
    private const string
        TurnsKey =
            "Turns";

    private const int
        BaseBlock =
            3;

    private const int
        UpgradeBlock =
            1;

    public override bool
        GainsBlock
        => true;

    public
        ForsakenInevitabilityCard()
        : base(
            3,
            CardType.Skill,
            CardRarity.Rare,
            TargetType.Self)
    {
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
                CardKeyword
                    .Exhaust;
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
                new DynamicVar(
                    TurnsKey,
                    1
                );

            yield return
                new InevitabilityBlockVar(
                    BaseBlock
                );
        }
    }

    // -------------------------------------------------
    // HOVER
    // -------------------------------------------------
    protected override
        IEnumerable<IHoverTip>
        ExtraHoverTips
    {
        get
        {
            foreach (var tip in base.ExtraHoverTips)
                yield return tip;

            yield return
                HoverTipFactory
                    .Static(
                        StaticHoverTip
                            .Block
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
            creature == null
        )
        {
            return;
        }

        var blockVar = (InevitabilityBlockVar)DynamicVars[InevitabilityBlockVar.Key];
        decimal blockAmount = blockVar.GetBlockAmount(this);

        if (
            blockAmount <= 0
        )
        {
            return;
        }

        // ------------------
        // GAIN BLOCK
        // ------------------
        decimal gained =
            await CreatureCmd
                .GainBlock(
                    creature,
                    blockAmount,
                    ValueProp.Move,
                    play
                );

        // ------------------
        // NEXT TURN
        // ------------------
        (
                await PowerCmd
                    .Apply<
                        ForsakenInevitabilityPower>(
                        ctx,
                        creature,
                        this
                            .DynamicVars[
                                TurnsKey
                            ]
                            .BaseValue,
                        creature,
                        this
                    )
            )
            ?.SetBlock(
                gained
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
                InevitabilityBlockVar
                    .Key
            ]
            .UpgradeValueBy(
                UpgradeBlock
            );
    }
}