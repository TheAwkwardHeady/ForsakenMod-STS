using ForsakenMod.ForsakenModCode.Helpers;
using System.Threading.Tasks;
using System.Collections.Generic;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.HoverTips;

using ForsakenMod.ForsakenModCode.Ghouls;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenDeathPactCard : ForsakenModCard
{
    public ForsakenDeathPactCard()
        : base(
            1,
            CardType.Skill,
            CardRarity.Uncommon,
            TargetType.Self)
    {
    }

    // -------------------------------------------------
    // KEYWORDS (EXHAUST)
    // -------------------------------------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return CardKeyword.Exhaust;
        }
    }

    // -------------------------------------------------
    // HOVER (Plating tooltip)
    // -------------------------------------------------
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [
            .. base.ExtraHoverTips,
            ForsakenHoverTips.Consume,
            ForsakenHoverTips.Ghoul,
            HoverTipFactory.FromPower<PlatingPower>(),
        ];

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var player = this.Owner!;
        var creature = player.Creature;

        var queue = GhoulComponent.Get(creature);
        if (queue == null)
            return;

        // -------------------------------
        // CONSUME LARGEST GHOUL
        // -------------------------------
        int value = await queue.ConsumeLargestGhoul(ctx);

        if (value <= 0)
            return;

// -------------------------------
// APPLY PLATING
// -------------------------------
        await PowerCmd.Apply<PlatingPower>(
            ctx,
            creature,
            value,
            creature,
            this);
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.EnergyCost.UpgradeBy(-1);
    }
}