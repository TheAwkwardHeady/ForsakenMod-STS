using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace ForsakenMod.ForsakenModCode.Ghouls;

public static class GhoulComponent
{
    private static readonly ConditionalWeakTable<Creature, GhoulQueue> Queues = new();

    public static GhoulQueue GetOrCreate(Creature creature)
    {
        if (Get(creature) is { } queue)
            return queue;

        Queues.Remove(creature);
        return Queues.GetValue(creature, owner => new GhoulQueue(owner));
    }

    public static GhoulQueue? Get(Creature creature) =>
        Queues.TryGetValue(creature, out var queue) && queue.BelongsTo(creature.CombatState) ? queue : null;
}
