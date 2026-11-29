using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenBloodAuraCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, HoverTipFactory.FromPower<RegenPower>()];


    public ForsakenBloodAuraCard()
        : base(
            2,
            CardType.Power,
            CardRarity.Rare,
            TargetType.Self)
    {
    }

    // -------------------------------------------------
    // TAGS
    // -------------------------------------------------
    protected override
        HashSet<CardTag>
        CanonicalTags =>
            new()
            {
                ForsakenTags.Blood
            };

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
                new HealVar(
                    4
                );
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
                .Creature;

        // -----------------------------
        // HP LOSS
        // -----------------------------
        await CreatureCmd
            .Damage(
                ctx,
                creature,
                5,
                ValueProp
                    .Unblockable
                | ValueProp
                    .Unpowered
                | ValueProp
                    .Move,
                this,
                play
            );

        // -----------------------------
        // APPLY REGEN
        // -----------------------------
        await PowerCmd
            .Apply<
                RegenPower>(
                ctx,
                creature,
                this
                    .DynamicVars
                    .Heal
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
        this.DynamicVars
            .Heal
            .UpgradeValueBy(
                1
            );
    }
}