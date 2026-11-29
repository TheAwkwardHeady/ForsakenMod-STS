using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenUnholyAuraPower : ForsakenModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    private const string UpgradesPlaguesKey = "UpgradesPlagues";

    private BoolVar UpgradesPlagues => (BoolVar)DynamicVars[UpgradesPlaguesKey];
    public bool CreatesUpgradedPlagues => UpgradesPlagues.BoolVal;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BoolVar(UpgradesPlaguesKey)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [ForsakenHoverTips.Plagued];

    public void SetCreatesUpgradedPlagues(bool value)
    {
        UpgradesPlagues.BoolVal |= value;
        RefreshStrikes(Owner);
    }

    public override bool TryModifyKeywordsInCombat(CardModel card, ISet<CardKeyword> keywords) =>
        card.Owner == Owner.Player && card.Tags.Contains(CardTag.Strike) && keywords.Add(ForsakenKeywords.Plagued);

    public override Task AfterRemoved(Creature oldOwner)
    {
        RefreshStrikes(oldOwner);
        return Task.CompletedTask;
    }

    private static void RefreshStrikes(Creature owner)
    {
        if (owner.Player?.PlayerCombatState is not { } combat)
            return;

        foreach (var card in combat.AllCards.Where(card => card.Tags.Contains(CardTag.Strike)))
            card.InvokeKeywordsChanged();
    }
}
