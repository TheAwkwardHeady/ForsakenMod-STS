using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenSimulacrumPower : ForsakenModPower
{
    private bool _isGenerating;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if (Owner.Player is not { } player || creator != player || card.Owner != player || _isGenerating
            || CombatManager.Instance.IsOverOrEnding)
            return;

        _isGenerating = true;
        try
        {
            Flash();
            var copy = card.CreateClone();
            var result = await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Draw, creator: null);
            CardCmd.PreviewCardPileAdd(result);
        }
        finally
        {
            _isGenerating = false;
        }
    }
}
