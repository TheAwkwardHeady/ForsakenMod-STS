using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

namespace ForsakenMod.ForsakenModCode.Helpers;

internal static class ForsakenHoverTips
{
    internal static IHoverTip Ghoul => Localized("GHOUL");
    internal static IHoverTip PoisonedGhoul => Localized("POISONED_GHOUL");
    internal static IHoverTip Consume => Localized("CONSUME_GHOUL");
    internal static IHoverTip PlagueCards => Localized("PLAGUE_CARDS");
    internal static IHoverTip BloodCards => Localized("BLOOD_CARDS");
    internal static IHoverTip Raise => HoverTipFactory.FromKeyword(ForsakenKeywords.Raise);
    internal static IHoverTip Empower => HoverTipFactory.FromKeyword(ForsakenKeywords.Empower);
    internal static IHoverTip Plagued => HoverTipFactory.FromKeyword(ForsakenKeywords.Plagued);
    internal static IHoverTip Virulent => HoverTipFactory.FromKeyword(ForsakenKeywords.Virulent);

    internal static IEnumerable<IHoverTip> PlagueDebuffs =>
        [HoverTipFactory.FromPower<EbonPlaguePower>(), HoverTipFactory.FromPower<NecroticPlaguePower>()];

    private static IHoverTip Localized(string name)
    {
        const string table = "static_hover_tips";
        string key = $"FORSAKENMOD-{name}";
        return new HoverTip(new LocString(table, key + ".title"), new LocString(table, key + ".description"));
    }
}
