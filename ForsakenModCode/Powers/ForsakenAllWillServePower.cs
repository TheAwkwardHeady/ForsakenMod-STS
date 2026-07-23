using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class
    ForsakenAllWillServePower
    : ForsakenModPower
{
    public const int
        DeathThreshold =
            3;

    public override
        PowerType Type
        => PowerType.Buff;

    public override
        PowerStackType StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // DISPLAY
    // SHOW PROGRESS
    // -------------------------------------------------
    public override int
        DisplayAmount
        =>
        this
            .GetInternalData<Data>()
            .GhoulDeaths;

    // -------------------------------------------------
    // INTERNAL DATA
    // -------------------------------------------------
    protected override object
        InitInternalData()
    {
        return
            new Data();
    }

    // -------------------------------------------------
    // GHOUL DIED
    // -------------------------------------------------
    public async Task
        OnGhoulDeath(
            PlayerChoiceContext ctx)
    {
        var data =
            this
                .GetInternalData<Data>();

        // ------------------
        // COUNT DEATHS
        // ------------------
        data.GhoulDeaths++;

        // ------------------
        // NOT READY
        // ------------------
        if (
            data.GhoulDeaths
            < DeathThreshold
        )
        {
            this
                .InvokeDisplayAmountChanged();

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
        // RESET COUNTER
        // ------------------
        data.GhoulDeaths
            %=
            DeathThreshold;

        this
            .InvokeDisplayAmountChanged();

        await Task
            .CompletedTask;
    }

    // -------------------------------------------------
    // INTERNAL DATA
    // -------------------------------------------------
    private sealed class
        Data
    {
        public int
            GhoulDeaths;
    }
}