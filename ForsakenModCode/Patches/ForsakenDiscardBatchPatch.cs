using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch(typeof(CardCmd), nameof(CardCmd.DiscardAndDraw))]
internal static class ForsakenDiscardBatchPatch
{
    private static readonly AsyncLocal<DiscardBatch?> Current = new();

    private sealed class DiscardBatch(PlayerChoiceContext context, DiscardBatch? parent)
    {
        public PlayerChoiceContext Context { get; } = context;
        public DiscardBatch? Parent { get; } = parent;
        public bool IsCollecting { get; set; } = true;
        public List<Func<Task>> Reactions { get; } = new();
    }

    internal static bool TryDefer(PlayerChoiceContext context, Func<Task> reaction)
    {
        var batch = Current.Value;
        if (batch == null || !batch.IsCollecting || batch.Context != context)
            return false;

        batch.Reactions.Add(reaction);
        return true;
    }

    private static void Prefix(PlayerChoiceContext choiceContext, out DiscardBatch __state)
    {
        __state = new DiscardBatch(choiceContext, Current.Value);
        Current.Value = __state;
    }

    private static void Finalizer(DiscardBatch? __state, Exception? __exception, ref Task __result)
    {
        if (__state == null)
            return;

        // The native task captured this scope. Restore the caller's scope before returning its wrapped task.
        Current.Value = __state.Parent;
        if (__exception == null)
            __result = ResolveAfterDiscard(__result, __state);
        else
            __state.IsCollecting = false;
    }

    private static async Task ResolveAfterDiscard(Task discard, DiscardBatch batch)
    {
        try
        {
            // Let vanilla complete the batch, including its draw and Sly plays, before Dark Whispers.
            await discard;
        }
        finally
        {
            batch.IsCollecting = false;
        }

        foreach (var reaction in batch.Reactions)
            await reaction();
    }
}
