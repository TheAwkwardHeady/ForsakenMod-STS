using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using System;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using System.Collections.Generic;
using BaseLib.Utils;

namespace ForsakenMod.ForsakenModCode.Cards;

[Pool(typeof(TokenCardPool))]
public sealed class ForsakenNecroPlagueCard : PlagueCard
{
    private const int BaseStacks = 5;
    private const int UpgradeStacks = 3;

    public ForsakenNecroPlagueCard()
        : base(
            cost: 3,
            type: CardType.Skill,
            rarity: CardRarity.Common,
            target: TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DynamicVar("Stacks", BaseStacks);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        await PowerCmd.Apply<NecroticPlaguePower>(
            ctx,
            play.Target,
            this.DynamicVars["Stacks"].IntValue,
            this.Owner.Creature,
            this
        );
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            foreach (var tip in base.ExtraHoverTips)
                yield return tip;

            yield return HoverTipFactory.FromPower<NecroticPlaguePower>();
        }
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars["Stacks"].UpgradeValueBy(UpgradeStacks);
    }
}