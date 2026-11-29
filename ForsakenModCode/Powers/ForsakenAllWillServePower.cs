using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class
    ForsakenAllWillServePower
    : ForsakenModPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ForsakenHoverTips.Raise, ForsakenHoverTips.Ghoul];

    private const string
        DeathsLeftKey =
            "DeathsLeft";

    private const int
        BaseDeaths =
            3;

    public override
        PowerType Type
        => PowerType.Buff;

    public override
        PowerStackType StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // DISPLAY
    // SHOW COUNTDOWN
    // -------------------------------------------------
    public override int
        DisplayAmount
        =>
        this
            .DynamicVars[
                DeathsLeftKey
            ]
            .IntValue;

    public bool
        IsInstanced
        => true;

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new DynamicVar(
                    DeathsLeftKey,
                    BaseDeaths
                );
        }
    }

    // -------------------------------------------------
    // GHOUL DIED
    // -------------------------------------------------
    public async Task
        OnGhoulDeath(
            PlayerChoiceContext ctx)
    {
        // ------------------
        // COUNT DOWN
        // ------------------
        this
            .DynamicVars[
                DeathsLeftKey
            ]
            .BaseValue--;

        this
            .InvokeDisplayAmountChanged();

        // ------------------
        // NOT READY
        // ------------------
        if (
            this
                .DynamicVars[
                    DeathsLeftKey
                ]
                .IntValue
            > 0
        )
        {
            return;
        }

        // ------------------
        // PROC
        // ------------------
        this.Flash();

        this.SetAmount(
            this.Amount
            + 1
        );

        // ------------------
        // RESET
        // ------------------
        this
            .DynamicVars[
                DeathsLeftKey
            ]
            .BaseValue =
                BaseDeaths;

        this
            .InvokeDisplayAmountChanged();

        await Task
            .CompletedTask;
    }
}