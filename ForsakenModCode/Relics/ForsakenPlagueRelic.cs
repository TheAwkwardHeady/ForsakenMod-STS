using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Relics;

public sealed class ForsakenPlagueRelic : ForsakenModRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override RelicModel GetUpgradeReplacement() => ModelDb.Relic<ForsakenPlagueRelicUpgraded>();

    public override async Task BeforeCombatStart()
    {
        if (!PlaguedHelper.CanGenerate(Owner))
            return;

        Flash();
        await PlaguedHelper.AddRandomPlague(Owner, PileType.Hand);
    }
}
