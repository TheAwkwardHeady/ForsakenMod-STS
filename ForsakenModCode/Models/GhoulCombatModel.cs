using BaseLib.Abstracts;
using ForsakenMod.ForsakenModCode.Ghouls;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace ForsakenMod.ForsakenModCode.Models;

public sealed class GhoulCombatModel() : CustomSingletonModel(CustomSingletonModel.HookType.Combat)
{
    internal static void SetUpQueues(CombatState state)
    {
        foreach (var player in state.Players)
        {
            if (player.Character is Character.ForsakenMod)
                GhoulComponent.GetOrCreate(player.Creature).ResetForCombatEnd();
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext context, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player)
            return;

        foreach (var creature in participants)
        {
            if (CombatManager.Instance.IsOverOrEnding)
                break;

            if (creature.IsDead || creature.Player is not { } owner || GhoulComponent.Get(creature) is not { } queue)
                continue;

            if (LocalContext.NetId is not { } localId || context.OwnerId == owner.NetId)
            {
                await queue.BeforeTurnEnd(context);
                continue;
            }

            // The singleton's default context belongs to the first player in the party.
            var ownerContext = new HookPlayerChoiceContext(owner, localId, GameActionType.Combat);
            await ownerContext.AssignTaskAndWaitForPauseOrCompletion(queue.BeforeTurnEnd(ownerContext));
            await ownerContext.WaitForCompletion();
        }
    }

    public override Task AfterDeath(PlayerChoiceContext context, Creature creature, CardModel? source,
        bool wasRemovalPrevented, float deathAnimLength)
    {
        if (creature.IsPlayer && creature.IsDead)
            GhoulComponent.Get(creature)?.ClearGhouls();

        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        foreach (var player in room.CombatState.Players)
            GhoulComponent.Get(player.Creature)?.ResetForCombatEnd();

        return Task.CompletedTask;
    }
}
