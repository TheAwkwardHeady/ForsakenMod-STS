using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace ForsakenMod.ForsakenModCode.Relics;

public sealed class ForsakenPlagueRelicUpgraded : ForsakenModRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner.Creature) || !PlaguedHelper.CanGenerate(Owner))
            return;

        Flash();
        await PlaguedHelper.AddRandomPlague(Owner, PileType.Hand);
    }
}
