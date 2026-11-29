using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenDarkBargainCard
    : ForsakenModCard
{
    private const string
        ExtraCostKey =
            "ExtraCost";

    private const string
        WeakKey =
            "Weak";

    public
        ForsakenDarkBargainCard()
        : base(
            cost: 0,
            type: CardType.Skill,
            rarity: CardRarity.Common,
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
            // Energy gained
            yield return
                new EnergyVar(
                    3
                );

            // Cost increase
            yield return
                new EnergyVar(
                    ExtraCostKey,
                    1
                );

            // Self Weak
            yield return
                new DynamicVar(
                    WeakKey,
                    1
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
                this
                    .EnergyHoverTip;

            yield return
                HoverTipFactory
                    .FromPower<
                        WeakPower>();
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override
        async Task OnPlay(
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

        await CreatureCmd
            .TriggerAnim(
                creature,
                "Cast",
                this.Owner
                    .Character
                    .CastAnimDelay
            );

        // -----------------------------
        // SELF WEAK FIRST
        // -----------------------------
        await PowerCmd
            .Apply<
                WeakPower>(
                ctx,
                creature,
                this
                    .DynamicVars[
                        WeakKey
                    ]
                    .BaseValue,
                creature,
                this
            );

        // -----------------------------
        // GAIN ENERGY
        // -----------------------------
        await PlayerCmd
            .GainEnergy(
                this
                    .DynamicVars
                    .Energy
                    .BaseValue,
                this.Owner
            );

        // -----------------------------
        // COST INCREASE
// -----------------------------
        await PowerCmd
            .Apply<
                ForsakenDarkBargainPower>(
                ctx,
                creature,
                this
                    .DynamicVars[
                        ExtraCostKey
                    ]
                    .BaseValue,
                creature,
                this
            );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override
        void OnUpgrade()
    {
        this
            .DynamicVars
            .Energy
            .UpgradeValueBy(
                1
            );
    }
}