using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenUnholyAuraCard : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Plagued];


    public ForsakenUnholyAuraCard()
        : base(
            2,
            CardType.Power,
            CardRarity.Rare,
            TargetType.Self)
    {
    }
    

    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var power = await PowerCmd.Apply<ForsakenUnholyAuraPower>(
            ctx,
            this.Owner.Creature,
            1,
            this.Owner.Creature,
            this);

        if (power != null)
        {
            power.SetCreatesUpgradedPlagues(this.IsUpgraded);
        }
    }

    protected override void OnUpgrade()
    {
        // Upgrade enables upgraded plague generation
    }
}