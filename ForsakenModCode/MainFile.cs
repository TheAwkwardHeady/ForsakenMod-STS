using System.Reflection;
using BaseLib.Config;
using ForsakenMod.ForsakenModCode.Config;
using Godot;
using Godot.Bridge;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Combat;
using ForsakenMod.ForsakenModCode.Models;

namespace ForsakenMod.ForsakenModCode;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "ForsakenMod"; //Used for resource filepath
    public const string ResPath = $"res://{ModId}";

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        // ------------------
        // REGISTER GODOT SCRIPTS (FIXES UI SCRIPT ISSUE)
        // ------------------
        var assembly = Assembly.GetExecutingAssembly();
        ScriptManagerBridge.LookupScriptsInAssembly(assembly);

        // ------------------
        // HARMONY
        // ------------------
        Harmony harmony =
            new(ModId);

        harmony.PatchAll();
        ModConfigRegistry.Register(ModId, new ForsakenConfig());
        CombatManager.Instance.CombatSetUp += GhoulCombatModel.SetUpQueues;
        CombatManager.Instance.CombatSetUp += CorruptedModel.InitializeCombatDecks;

        int count = 0;

        foreach (
            var method
            in harmony.GetPatchedMethods()
        )
        {
            count++;

            Logger.Info(
                $"PATCHED: {method.DeclaringType?.Name}.{method.Name}",
                1
            );
        }

        Logger.Info(
            $"TOTAL PATCHED: {count}",
            1
        );
    }
}
