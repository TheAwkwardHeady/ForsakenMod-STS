using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.ValueProps;
using System.Linq;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.DynamicVars;

public sealed class
    InevitabilityBlockVar
    : DynamicVar
{
    public const string
        Key =
            "InevitabilityBlock";

    public
        InevitabilityBlockVar(
            decimal blockPerCard)
        : base(
            Key,
            blockPerCard
        )
    {
    }

    // -------------------------------------------------
    // PREVIEW
    // -------------------------------------------------
    public override void
        UpdateCardPreview(
            CardModel card,
            CardPreviewMode previewMode,
            Creature? target,
            bool runGlobalHooks)
    {
        decimal block = GetBlockAmount(card);
        this.PreviewValue = runGlobalHooks && card.CombatState is { } combat
            ? Hook.ModifyBlock(combat, card.Owner.Creature, block, ValueProp.Move, card, null, out _)
            : block;
    }

    // -------------------------------------------------
    // DISPLAY
    // -------------------------------------------------
    public override string
        ToString()
    {
        if (
            this._owner
            is not
            CardModel card
        )
        {
            return BaseValue
                .ToString();
        }

        return GetBlockAmount(card).ToString();
    }

    // -------------------------------------------------
    // HELPER
    // -------------------------------------------------
    internal decimal GetBlockAmount(CardModel card)
    {
        var owner = card.IsMutable ? card.Owner : null;
        if (owner?.Creature.CombatState == null)
        {
            return 0;
        }

        int createdCards =
            CombatManager
                .Instance
                .History
                .Entries
                .OfType<
                    CardGeneratedEntry>()
                .Count(
                    c =>
                        c.Creator
                        ==
                        owner
                );

        return
            createdCards
            *
            BaseValue;
    }
}