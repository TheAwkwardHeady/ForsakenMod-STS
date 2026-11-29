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
    ForsakenExhumeCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Raise];


    private const string
        RaiseKey =
            "Raise";

    private const int
        BaseRaise =
            3;

    private const int
        UpgradeRaise =
            2;

    public
        ForsakenExhumeCard()
        : base(
            1,
            CardType.Skill,
            CardRarity.Common,
            TargetType.Self)
    {
    }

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
                    RaiseKey,
                    BaseRaise
                );
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task
        OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        await PowerCmd
            .Apply<
                ForsakenTemporaryRaisePower>(
                ctx,
                this.Owner.Creature,
                this
                    .DynamicVars[
                        RaiseKey
                    ]
                    .IntValue,
                this.Owner.Creature,
                this
            );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this
            .DynamicVars[
                RaiseKey
            ]
            .UpgradeValueBy(
                UpgradeRaise
            );
    }
}