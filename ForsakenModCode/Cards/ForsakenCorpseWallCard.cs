using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenCorpseWallCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Ghoul];


    private const int
        UpgradeBlock =
            4;

    public override bool
        GainsBlock
        => true;

    public
        ForsakenCorpseWallCard()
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
    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new GhoulBlockVar();
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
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

        var blockVar = (GhoulBlockVar)DynamicVars[GhoulBlockVar.Key];
        int block = blockVar.GetBlockAmount(this);

        await CreatureCmd
            .GainBlock(
                creature,
                block,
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
        DynamicVars[GhoulBlockVar.Key].UpgradeValueBy(UpgradeBlock);
    }
}
