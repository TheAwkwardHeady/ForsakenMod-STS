using System.Runtime.CompilerServices;
using ForsakenMod.ForsakenModCode.Character;
using Godot;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.HoverTips;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class ForsakenUIHelper
{
    private const string CounterName = "ForsakenVirulentCounter";
    private const string CounterScene = "res://ForsakenMod/scenes/creature_visuals/forsaken_resource_ui.tscn";
    private const string NativeBadgePath = "CountContainer";
    private static readonly Vector2 TooltipOffset = new(50f, 0f);
    private static readonly ConditionalWeakTable<NCombatUi, Action> CombatBindings = new();

    public static void Bind(NCombatUi ui, Player player)
    {
        if (CombatBindings.TryGetValue(ui, out var previousBinding))
            previousBinding();

        if (player.PlayerCombatState is not { } combat || GD.Load<PackedScene>(CounterScene) is not { } scene)
            return;

        var draw = BindCounter(ui.DrawPile, combat.DrawPile, scene,
            () => ForsakenResourceHelper.GetVirulentDrawCount(player), false, "VIRULENT_DRAW_COUNT");
        var discard = BindCounter(ui.DiscardPile, combat.DiscardPile, scene,
            () => ForsakenResourceHelper.GetVirulentCount(player), true, "VIRULENT_DISCARD_COUNT");
        if (draw == null && discard == null)
            return;

        var watchedCards = new HashSet<CardModel>();
        bool revealed = false;

        void Reveal()
        {
            if (revealed)
                return;

            revealed = true;
            draw?.Refresh();
            discard?.Refresh();
            draw?.Node.Show();
            discard?.Node.Show();
        }

        void OnKeywordsChanged()
        {
            if (!revealed && combat.AllCards.Any(HasVirulent))
                Reveal();

            if (revealed)
            {
                draw?.Refresh();
                discard?.Refresh();
            }
        }

        void WatchCard(CardModel card)
        {
            if (watchedCards.Add(card))
                card.KeywordsChanged += OnKeywordsChanged;
            if (!revealed && HasVirulent(card))
                Reveal();
        }

        void UnwatchCard(CardModel card)
        {
            // A delayed removal notification can arrive after a card has already joined another pile.
            if (card.Pile is { } currentPile && combat.AllPiles.Contains(currentPile))
                return;

            if (watchedCards.Remove(card))
                card.KeywordsChanged -= OnKeywordsChanged;
        }

        void Unbind()
        {
            foreach (var pile in combat.AllPiles)
            {
                pile.CardAdded -= WatchCard;
                pile.CardRemoved -= UnwatchCard;
            }
            foreach (var card in watchedCards)
                card.KeywordsChanged -= OnKeywordsChanged;
            watchedCards.Clear();
            ui.TreeExiting -= Unbind;
            CombatBindings.Remove(ui);
        }

        foreach (var pile in combat.AllPiles)
        {
            pile.CardAdded += WatchCard;
            pile.CardRemoved += UnwatchCard;
        }
        ui.TreeExiting += Unbind;
        CombatBindings.Add(ui, Unbind);

        foreach (var card in combat.AllCards)
            WatchCard(card);
    }

    private static bool HasVirulent(CardModel card) => card.Keywords.Contains(ForsakenKeywords.Virulent);

    private sealed record Counter(Control Node, Action Refresh);

    private static Counter? BindCounter(NCombatCardPile button, CardPile pile, PackedScene scene,
        Func<int> getCount, bool mirrored, string tooltipKey)
    {
        if (button.GetNodeOrNull<Control>(CounterName) is { } previous)
        {
            button.RemoveChild(previous);
            previous.QueueFree();
        }

        var pileIcon = button.GetNodeOrNull<Control>("Icon");
        var pileBadge = button.GetNodeOrNull<Control>(NativeBadgePath);
        if (pileIcon == null || pileBadge == null)
            return null;

        // Use the live scene's artwork, theme overrides and layout without its signal connections.
        var badge = (Control)pileBadge.Duplicate((int)Node.DuplicateFlags.Scripts);
        if (badge.GetNodeOrNull<MegaLabel>("Count") is not { } label)
        {
            badge.Free();
            return null;
        }

        var counter = scene.Instantiate<Control>();
        counter.Hide();
        var icon = counter.GetNode<TextureRect>("Icon");
        var iconSize = icon.Size;
        icon.FlipH = mirrored;
        IgnoreMouse(badge);
        counter.AddChild(badge);
        button.AddChild(counter);
        badge.SetAnchorsPreset(Control.LayoutPreset.TopLeft);
        var labelMinimum = label.CustomMinimumSize;
        bool usesNativeContainerLayout = badge is Container;
        var authoredBadgeSize = pileBadge.Size;
        float badgePadding = Mathf.Max(0f, authoredBadgeSize.X - pileBadge.GetNode<Label>("Count").Size.X);
        if (!usesNativeContainerLayout)
        {
            // A free-form badge needs its background and count to follow horizontal growth.
            foreach (var child in badge.GetChildren().OfType<Control>())
            {
                child.SetAnchor(Side.Left, 0f);
                child.SetAnchor(Side.Right, 1f);
            }
        }
        var countOffset = new Vector2(mirrored ? 89f : 11f, 80f);
        string? lastCountText = null;

        void Layout()
        {
            Vector2 badgeSize = badge.Size;
            // Keep the outside edge fixed so wider counts grow toward the center of the screen.
            Vector2 badgePosition = countOffset - new Vector2(mirrored ? badgeSize.X : 0f, badgeSize.Y * 0.5f);
            var bounds = new Rect2(Vector2.Zero, iconSize).Merge(new Rect2(badgePosition, badgeSize));
            Vector2 iconPosition = pileIcon.Position
                + new Vector2((pileIcon.Size.X - iconSize.X) * 0.5f, -iconSize.Y - 10f);

            counter.Position = iconPosition + bounds.Position;
            counter.Size = bounds.Size;
            icon.Position = -bounds.Position;
            badge.Position = badgePosition - bounds.Position;
        }

        void Refresh()
        {
            string text = getCount().ToString();
            if (text == lastCountText)
                return;
            lastCountText = text;

            var font = label.GetThemeFont("font");
            int fontSize = label.AutoSizeEnabled ? label.MaxFontSize : label.GetThemeFontSize("font_size");
            float textWidth = Mathf.Ceil(font.GetStringSize(text, fontSize: fontSize).X);
            label.CustomMinimumSize = labelMinimum with { X = Mathf.Max(labelMinimum.X, textWidth) };
            label.SetTextAutoSize(text);
            if (usesNativeContainerLayout)
                badge.ResetSize();
            else
            {
                // Respect the scene's minimum while expanding a manually laid out badge.
                var requiredSize = new Vector2(label.CustomMinimumSize.X + badgePadding, authoredBadgeSize.Y);
                badge.Size = requiredSize.Max(badge.GetCombinedMinimumSize());
            }
            Layout();
        }

        void ShowTooltip()
        {
            const string table = "static_hover_tips";
            string key = $"FORSAKENMOD-{tooltipKey}";
            var tip = new HoverTip(new LocString(table, key + ".title"), new LocString(table, key + ".description"));
            var hover = NHoverTipSet.CreateAndShow(counter, tip);
            if (hover == null)
                return;

            hover.GlobalPosition = counter.GlobalPosition + TooltipOffset;
            // Keep the Fool's offset while following the owner and applying vanilla's viewport fitting.
            hover.SetFollowOwner();
            hover.SetAlignment(counter, HoverTipAlignment.None);
        }

        void HideTooltip() => NHoverTipSet.Remove(counter);

        void HideTooltipIfInvisible()
        {
            if (!counter.IsVisibleInTree())
                HideTooltip();
        }

        void Unbind()
        {
            pile.ContentsChanged -= Refresh;
            pileIcon.Resized -= Layout;
            HideTooltip();
        }

        pile.ContentsChanged += Refresh;
        pileIcon.Resized += Layout;
        badge.Resized += Layout;
        counter.MouseEntered += ShowTooltip;
        counter.MouseExited += HideTooltip;
        counter.VisibilityChanged += HideTooltipIfInvisible;
        counter.TreeExiting += Unbind;
        Refresh();
        return new Counter(counter, Refresh);
    }

    private static void IgnoreMouse(Control control)
    {
        control.MouseFilter = Control.MouseFilterEnum.Ignore;
        control.FocusMode = Control.FocusModeEnum.None;
        foreach (var child in control.GetChildren().OfType<Control>())
            IgnoreMouse(child);
    }
}
