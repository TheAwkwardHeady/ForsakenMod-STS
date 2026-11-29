using ForsakenMod.ForsakenModCode.Config;
using ForsakenMod.ForsakenModCode.Ghouls;
using Godot;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace ForsakenMod.ForsakenModCode.Helpers;

public sealed class GhoulUiHelper
{
    private const string GhoulIdMeta = "ghoul_id";
    private const string GhoulLayerMeta = "forsaken_ghoul_layer";
    private const float RemoteScale = 0.6f;
    private static PackedScene? _ghoulScene;
    
    private static readonly (Vector2 Position, int DepthOffset)[] SemicircleSlots =
    [
        (new Vector2(178f, 80f), 4),
        (new Vector2(186f, -174f), 0),
        (new Vector2(284f, -56f), 2),
        (new Vector2(402f, 80f), 4),
        (new Vector2(376f, -174f), 0),
        (new Vector2(506f, -56f), 2)
    ];

    private readonly Player _player;
    private readonly bool _isLocal;
    private readonly Node2D? _root;
    private readonly Node2D? _coopRenderRoot;
    private readonly Node2D? _slotLayer;
    private readonly Node2D? _ghoulLayer;
    private readonly List<Sprite2D> _slots = [];

    private GhoulQueue? _queue;
    private GhoulLayout _lastLayout;

    internal static Node2D? FindGhoulAnchor(Node root)
    {
        if (root is Node2D anchor && root.Name.ToString().Contains("GhoulAnchor"))
            return anchor;

        foreach (Node child in root.GetChildren())
        {
            if (FindGhoulAnchor(child) is { } found)
                return found;
        }

        return null;
    }

    internal static Node2D? FindGhoulLayer(Node root)
    {
        var anchor = FindGhoulAnchor(root);
        return anchor != null && anchor.HasMeta(GhoulLayerMeta)
            ? anchor.GetMeta(GhoulLayerMeta).AsGodotObject() as Node2D
            : null;
    }

    public GhoulUiHelper(Player player, NCreature creature)
    {
        _player = player;
        _isLocal = LocalContext.IsMe(player);
        _root = FindGhoulAnchor(creature);
        if (_root == null)
            return;

        if (player.RunState.Players.Count > 1 && creature.GetParent() is CanvasItem allyContainer)
        {
            // Share the players' draw layer and enter it before their sprites.
            var renderRoot = new Node2D { Name = "ForsakenGhoulVisuals" };
            allyContainer.AddChild(renderRoot);
            allyContainer.MoveChild(renderRoot, 0);
            renderRoot.GlobalTransform = _root.GlobalTransform;
            _root.AddChild(new RemoteTransform2D { RemotePath = renderRoot.GetPath() });
            _coopRenderRoot = renderRoot;
        }

        _slotLayer = new Node2D { Name = "SlotLayer", ZIndex = _coopRenderRoot == null ? 1 : 0, Visible = _isLocal };
        _ghoulLayer = new Node2D { Name = "GhoulLayer", ZIndex = _coopRenderRoot == null ? 2 : 0 };
        if (!_isLocal)
            _ghoulLayer.Modulate = new Color(1f, 1f, 1f, 0.72f);

        var renderParent = _coopRenderRoot ?? _root;
        renderParent.AddChild(_slotLayer);
        renderParent.AddChild(_ghoulLayer);
        _root.SetMeta(GhoulLayerMeta, _ghoulLayer);
        UpdateBinding();
    }

    public void UpdateBinding()
    {
        if (_root == null)
            return;

        var queue = GhoulComponent.Get(_player.Creature);
        if (queue == _queue)
            return;

        Unbind();
        _queue = queue;
        if (_queue == null)
            return;

        _queue.OnGhoulsChanged += Refresh;
        if (_isLocal)
            ForsakenConfig.GhoulSlotLayoutChanged += Refresh;

        Refresh();
    }

    public void Unbind()
    {
        if (_queue != null)
            _queue.OnGhoulsChanged -= Refresh;
        if (_isLocal)
            ForsakenConfig.GhoulSlotLayoutChanged -= Refresh;
        _queue = null;
    }

    public void Detach()
    {
        Unbind();
        if (GodotObject.IsInstanceValid(_root))
            _root!.RemoveMeta(GhoulLayerMeta);
        if (GodotObject.IsInstanceValid(_coopRenderRoot))
        {
            _coopRenderRoot!.Hide();
            _coopRenderRoot.QueueFree();
        }
    }

    private void Refresh()
    {
        if (_queue is not { } queue || _slotLayer == null || _ghoulLayer == null
            || !GodotObject.IsInstanceValid(_slotLayer) || !GodotObject.IsInstanceValid(_ghoulLayer))
            return;

        var layout = _isLocal ? ForsakenConfig.GhoulSlotLayout : GhoulLayout.Default;
        if (_slots.Count != queue.Capacity || _lastLayout != layout)
        {
            BuildSlots(_slotLayer, queue.Capacity, layout);
            _lastLayout = layout;
        }

        for (var i = 0; i < _slots.Count; i++)
        {
            bool occupied = i < queue.Ghouls.Count;
            _slots[i].Modulate = new Color(1f, 1f, 1f, occupied ? 0.9f : 0.35f);
        }

        _ghoulScene ??= GD.Load<PackedScene>("res://ForsakenMod/scenes/creature_visuals/ghoul_entry.tscn");
        if (_ghoulScene == null)
            return;

        var existing = _ghoulLayer.GetChildren()
            .OfType<Node2D>()
            .Where(node => !node.IsQueuedForDeletion() && !node.HasMeta(GhoulAnimationHelper.LeavingMeta)
                && node.HasMeta(GhoulIdMeta))
            .ToDictionary(node => node.GetMeta(GhoulIdMeta).AsString());

        float scale = _isLocal ? 1f : RemoteScale;
        var occupiedSlots = Enumerable.Range(0, Math.Min(queue.Ghouls.Count, _slots.Count));
        if (_coopRenderRoot != null)
            occupiedSlots = occupiedSlots.OrderBy(i => GetSlotPlacement(i, _slots.Count, _isLocal, layout).DepthOffset);
        foreach (var i in occupiedSlots)
        {
            var ghoul = queue.Ghouls[i];
            var id = ghoul.Id.ToString();
            var slot = _slots[i];
            var destination = slot.Position;
            if (!existing.Remove(id, out var node))
            {
                node = _ghoulScene.Instantiate<Node2D>();
                node.SetMeta(GhoulIdMeta, id);
                _ghoulLayer.AddChild(node);
                AnimateSummon(node, destination, scale);
            }
            else
            {
                node.CreateTween().TweenProperty(node, "position", destination, 0.15f);
            }
            node.ZIndex = slot.ZIndex;
            if (_coopRenderRoot != null && node.GetIndex() != _ghoulLayer.GetChildCount() - 1)
                _ghoulLayer.MoveChild(node, _ghoulLayer.GetChildCount() - 1);

            if (node.GetNodeOrNull<Control>("Visual") is { } visual)
            {
                visual.Modulate = ghoul.Mode switch
                {
                    GhoulMode.Poisoned => new Color(0.45f, 1f, 0.45f),
                    GhoulMode.Plagued => new Color(0.8f, 0.45f, 1f),
                    _ => Colors.White
                };
            }

            if (node.GetNodeOrNull<Label>("Visual/Label") is { } label)
            {
                label.Visible = _isLocal;
                if (_isLocal)
                    label.Text = ghoul.Stacks.ToString();
            }
        }

        foreach (var node in existing.Values)
            node.QueueFree();
    }

    private static void AnimateSummon(Node2D node, Vector2 destination, float scale)
    {
        node.Position = destination + Vector2.Down * (100f * scale);
        node.Modulate = Colors.Black;
        node.Scale = Vector2.One * (0.85f * scale);

        var tween = node.CreateTween().SetParallel(true);
        tween.TweenProperty(node, "position", destination, 0.35f);
        tween.TweenProperty(node, "modulate", Colors.White, 0.35f);
        tween.TweenProperty(node, "scale", Vector2.One * scale, 0.25f);
    }

    private void BuildSlots(Node2D slotLayer, int capacity, GhoulLayout layout)
    {
        foreach (var slot in _slots)
        {
            slotLayer.RemoveChild(slot);
            slot.QueueFree();
        }
        _slots.Clear();

        var texture = GD.Load<Texture2D>("res://ForsakenMod/images/ghoulslot.png");
        for (var i = 0; i < capacity; i++)
        {
            var (position, depthOffset) = GetSlotPlacement(i, capacity, _isLocal, layout);
            var slot = new Sprite2D
            {
                Texture = texture,
                Position = position,
                ZIndex = _coopRenderRoot == null ? depthOffset : 0,
                Scale = Vector2.One * (_isLocal ? 0.5f : 0.5f * RemoteScale)
            };
            slotLayer.AddChild(slot);
            _slots.Add(slot);
        }
    }

    private static (Vector2 Position, int DepthOffset) GetSlotPlacement(
        int index, int capacity, bool isLocal, GhoulLayout layout)
    {
        if (!isLocal)
        {
            // Put the compact rows next to the teammate's body, filling the center first.
            int column = (index % 3) switch { 1 => -1, 2 => 1, _ => 0 };
            return (new Vector2(220f + column * 92f, -20f - (index / 3) * 110f), 0);
        }

        if (layout == GhoulLayout.Semicircle)
            return SemicircleSlots[index];

        // Preserve the original spread and slot order for the local player's default.
        int leftCount = capacity / 2;
        bool isLeft = index < leftCount;
        int sideCount = isLeft ? leftCount : capacity - leftCount;
        int sideIndex = isLeft ? index : index - leftCount;
        float x = 190f + (sideIndex == sideCount / 2 ? 125f : 0f);
        float y = -100f + (sideIndex - (sideCount - 1) / 2f) * 100f;
        return (new Vector2(isLeft ? -x : x, y), 0);
    }
}
