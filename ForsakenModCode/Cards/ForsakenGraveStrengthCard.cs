using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using System.Collections.Generic;
using System.Threading.Tasks;

using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenGraveStrengthCard : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Empower, HoverTipFactory.FromPower<StrengthPower>()];


    private int _empowerCount = 1;

    public ForsakenGraveStrengthCard()
        : base(
            2,
            CardType.Skill,
            CardRarity.Uncommon,
            TargetType.None)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return CardKeyword.Exhaust;
        }
    }

    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        int totalCost = await DiscardValueHelper.DiscardAndSum(
            ctx,
            this.Owner,
            _empowerCount,
            this);

        int strength = totalCost;

        if (strength <= 0)
            return;

        await PowerCmd.Apply(
            ctx,
            ModelDb.Power<StrengthPower>().ToMutable(),
            this.Owner.Creature,
            strength,
            this.Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        _empowerCount = 2;
    }
}