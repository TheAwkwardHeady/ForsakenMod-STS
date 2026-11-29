using ForsakenMod.ForsakenModCode.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenPlagueWardCard : ForsakenModCard
{
    private const int BaseBlock = 9;
    private const int UpgradeBlock = 4;

    public ForsakenPlagueWardCard()
        : base(
            cost: 2,
            type: CardType.Skill,
            rarity: CardRarity.Uncommon,
            target: TargetType.Self)
    {
    }


    // -------------------------------------------------
    // BLOCK
    // -------------------------------------------------
    public override bool GainsBlock => true;

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new BlockVar(
                BaseBlock,
                ValueProp.Move
            );
        }
    }

    // -------------------------------------------------
    // HOVER
    // -------------------------------------------------
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, .. ForsakenHoverTips.PlagueDebuffs];

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        // ------------------
        // BLOCK
        // ------------------
        await CreatureCmd.GainBlock(
            this.Owner.Creature,
            this.DynamicVars.Block,
            play
        );

        // ------------------
        // POWER
        // ------------------
        await PowerCmd.Apply<ForsakenPlagueWardPower>(
            ctx,
            this.Owner.Creature,
            1,
            this.Owner.Creature,
            this
        );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars.Block.UpgradeValueBy(
            UpgradeBlock
        );
    }
}