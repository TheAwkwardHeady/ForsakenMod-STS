using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenMiasmaPower : ForsakenModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [ForsakenHoverTips.PlagueCards];

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext context, ICombatState combatState)
    {
        if (player != Owner.Player || !PlaguedHelper.CanGenerate(player))
            return;

        Flash();
        for (int i = 0; i < Amount && PlaguedHelper.CanGenerate(player); i++)
            await PlaguedHelper.AddRandomPlague(player, PileType.Hand);
    }
}
