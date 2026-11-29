using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Models.Powers;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Ghouls;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenBlightedLegionCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [
            .. base.ExtraHoverTips,
            ForsakenHoverTips.Ghoul,
            ForsakenHoverTips.PoisonedGhoul,
            HoverTipFactory.FromPower<PoisonPower>(),
        ];


    private const string
        RaiseKey =
            "Raise";

    private const int
        BaseRaise =
            2;

    private const int
        UpgradeRaise =
            2;

    public
        ForsakenBlightedLegionCard()
        : base(
            1,
            CardType.Skill,
            CardRarity.Rare,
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
                new RaiseDynamicVar(
                    BaseRaise
                );
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override
        async Task OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        var creature =
            this.Owner
                ?.Creature;

        if (
            creature == null
        )
        {
            return;
        }

        var queue =
            GhoulComponent
                .Get(
                    creature
                );

        if (
            queue == null
            ||
            queue.Ghouls.Count
            == 0
        )
        {
            return;
        }

        int raiseBonus =
            this
                .DynamicVars[
                    RaiseKey
                ]
                .IntValue;

        // -----------------------------
        // +RAISE TO ALL GHOULS
        // -----------------------------
        queue
            .AddStacksToAll(
                raiseBonus
            );

        // -----------------------------
        // POISON ALL GHOULS
        // -----------------------------
        queue
            .SetModeForAll(
                GhoulMode
                    .Poisoned
            );

        await Task
            .CompletedTask;
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override
        void OnUpgrade()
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