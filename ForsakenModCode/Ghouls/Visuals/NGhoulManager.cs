using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace ForsakenMod.ForsakenModCode.Ghouls.Visuals;

internal static class NGhoulManager
{
    private const string ViewAttached = "forsaken_ghoul_view_attached";

    public static void Attach(NCreature creature, Player player)
    {
        if (creature.HasMeta(ViewAttached))
            return;

        // Keep the view in managed code and let the existing native creature own its lifetime.
        var view = new GhoulUiHelper(player, creature);
        creature.SetMeta(ViewAttached, true);
        CombatManager.Instance.CombatSetUp += OnCombatSetUp;
        creature.TreeExiting += Detach;

        void OnCombatSetUp(CombatState _) => view.UpdateBinding();

        void Detach()
        {
            creature.TreeExiting -= Detach;
            CombatManager.Instance.CombatSetUp -= OnCombatSetUp;
            creature.RemoveMeta(ViewAttached);
            view.Detach();
        }
    }
}
