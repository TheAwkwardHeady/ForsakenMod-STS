using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.HoverTips;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenPandemicCard
    : ForsakenModCard
{
    private const int
        BlockGain =
            3;

    public
        ForsakenPandemicCard()
        : base(
            1,
            CardType.Power,
            CardRarity.Uncommon,
            TargetType.Self)
    {
    }
    // -------------------------------------------------
    // KEYWORDS
    // -------------------------------------------------
    protected override
        IEnumerable<IHoverTip>
        ExtraHoverTips
    {
        get
        {
            yield return
                HoverTipFactory
                    .FromKeyword(
                        ForsakenKeywords
                            .Virulent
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

        await PowerCmd
            .Apply<
                ForsakenPandemicPower>(
                ctx,
                creature,
                BlockGain,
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
            .EnergyCost
            .UpgradeBy(
                -1
            );
    }
}