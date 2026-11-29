using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class
    ForsakenMiasmaCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.PlagueCards];


    private const string
        PowerKey =
            "Power";

    public
        ForsakenMiasmaCard()
        : base(
            1,
            CardType.Power,
            CardRarity.Uncommon,
            TargetType.Self)
    {
    }

    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new DynamicVar(
                    PowerKey,
                    1
                );
        }
    }

    protected override async Task
        OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        await PowerCmd
            .Apply<
                ForsakenMiasmaPower>(
                ctx,
                this.Owner.Creature,
                this
                    .DynamicVars[
                        PowerKey]
                    .IntValue,
                this.Owner.Creature,
                this
            );
    }

    protected override void
        OnUpgrade()
    {
        this
            .DynamicVars[
                PowerKey]
            .UpgradeValueBy(
                1
            );
    }
}