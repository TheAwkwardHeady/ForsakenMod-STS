using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Runs;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenBloodRitePower : ForsakenModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (creature != Owner || delta <= 0 || creature.Player is not { } player || creature.IsDead
            || creature.CombatState is not { } combat || CombatManager.Instance.IsOverOrEnding)
            return Task.CompletedTask;

        var run = RunManager.Instance;
        var currentAction = run.ActionExecutor.CurrentlyRunningAction;
        int cards = Amount;
        if (currentAction == null)
            return Draw(new BlockingPlayerChoiceContext(), player, cards);

        if (currentAction.OwnerId == player.NetId || LocalContext.NetId is not { } localId)
            return Draw(new GameActionPlayerChoiceContext(currentAction), player, cards);

       
        var synchronizer = run.ActionQueueSynchronizer;
        var action = synchronizer.GenerateHookAction(player.NetId, GameActionType.Combat);
        var holder = new HookPlayerChoiceContext(player, localId, GameActionType.Combat);
        _ = TaskHelper.RunSafely(holder.AssignTaskAndWaitForPauseOrCompletion(
            DrawAfterActionStarts(action, player, combat, cards)));
        action.SetChoiceContext(holder);
        if (localId == player.NetId)
            synchronizer.RequestEnqueueHookAction(action);

        return Task.CompletedTask;
    }

    private async Task DrawAfterActionStarts(GenericHookGameAction action, Player player, ICombatState combat, int cards)
    {
        // Skip an action canceled before it starts, and check that the heal still belongs to this combat.
        if (await Task.WhenAny(action.ExecutionStartedTask, action.CompletionTask) != action.ExecutionStartedTask
            || player.Creature.CombatState != combat || player.Creature.IsDead || CombatManager.Instance.IsOverOrEnding)
            return;

        await Draw(new GameActionPlayerChoiceContext(action), player, cards);
    }

    private async Task Draw(PlayerChoiceContext context, Player player, int cards)
    {
        context.PushModel(this);
        try
        {
            Flash();
            await CardPileCmd.Draw(context, cards, player);
        }
        finally
        {
            context.PopModel(this);
        }
    }
}
