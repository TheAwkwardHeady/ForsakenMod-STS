using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Helpers;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class
    ForsakenCreepingRotCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, .. ForsakenHoverTips.PlagueDebuffs];


    public
        ForsakenCreepingRotCard()
        : base(
            3,
            CardType.Power,
            CardRarity.Rare,
            TargetType.Self)
    {
    }

    protected override async Task
        OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        await PowerCmd
            .Apply<
                ForsakenCreepingRotPower>(
                ctx,
                this.Owner
                    ?.Creature,
                1,
                this.Owner
                    ?.Creature,
                this);
    }

    protected override void
        OnUpgrade()
    {
        this
            .EnergyCost
            .UpgradeBy(
                -1
            );
    }
}