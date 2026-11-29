using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Runs;

namespace ForsakenMod.ForsakenModCode.Helpers;

internal static class ForsakenChoiceContext
{
    // A few engine hooks do not provide a context. Reuse the executing action when
    // there is one, otherwise finish any synchronized choice inside the turn hook.
    public static PlayerChoiceContext ForCurrentAction()
    {
        var action = RunManager.Instance.ActionExecutor.CurrentlyRunningAction;
        return action != null
            ? new GameActionPlayerChoiceContext(action)
            : new BlockingPlayerChoiceContext();
    }
}
