using System.Threading.Tasks;

using ForsakenMod.ForsakenModCode.Character;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class
    ForsakenPandemicPower
    : ForsakenModPower
{
    public override
        PowerType Type
        => PowerType.Buff;

    public override
        PowerStackType StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // VIRULENT PLAYED
    // -------------------------------------------------
    public async Task
        OnVirulentPlayed(
            PlayerChoiceContext ctx,
            CardModel card)
    {

        this.Flash();

        await CreatureCmd
            .GainBlock(
                this.Owner,
                this.Amount,
                ValueProp.Unpowered,
                null
            );
    }
}