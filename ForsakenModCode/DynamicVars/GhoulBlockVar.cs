using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Ghouls;

namespace ForsakenMod.ForsakenModCode.DynamicVars;

public sealed class
    GhoulBlockVar
    : DynamicVar
{
    public const string
        Key =
            "GhoulBlock";

    public
        GhoulBlockVar()
        : base(
            Key,
            0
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
    // STRING DISPLAY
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
            return IntValue.ToString();
        }

        return GetBlockAmount(card).ToString();
    }

    // -------------------------------------------------
    // HELPER
    // -------------------------------------------------
    internal int GetBlockAmount(CardModel card)
    {
        return IntValue + GetGhoulBlock(card);
    }

    internal static int GetGhoulBlock(CardModel card)
    {
        var creature = card.IsMutable ? card.Owner?.Creature : null;
        return creature == null ? 0 : GhoulComponent.Get(creature)?.TotalRaise ?? 0;
    }
}