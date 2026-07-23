using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenEpidemicCard
    : ForsakenModCard
{
    private const string
        NecroticKey =
            "Necrotic";

    private const string
        EbonKey =
            "Ebon";

    private const int
        UpgradeAmount =
            2;

    public
        ForsakenEpidemicCard()
        : base(
            0,
            CardType.Skill,
            CardRarity.Common,
            TargetType.AllEnemies)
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
                    NecroticKey,
                    3
                );

            yield return
                new DynamicVar(
                    EbonKey,
                    1
                );
        }
    }

    // -------------------------------------------------
    // HOVER TIPS
    // -------------------------------------------------
    protected override
        IEnumerable<IHoverTip>
        ExtraHoverTips
    {
        get
        {
            yield return
                HoverTipFactory
                    .FromPower<
                        NecroticPlaguePower>();

            yield return
                HoverTipFactory
                    .FromPower<
                        EbonPlaguePower>();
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
    var owner =
        this.Owner;

    var creature =
        owner
            ?.Creature;

    var combat =
        this.CombatState;

    if (
        owner == null
        ||
        creature == null
        ||
        combat == null
    )
    {
        return;
    }

    // ------------------
    // DISCARD A CARD
    // ------------------
    var discarded =
        (
            await CardSelectCmd
                .FromHandForDiscard(
                    ctx,
                    owner,
                    new CardSelectorPrefs(
                        CardSelectorPrefs
                            .DiscardSelectionPrompt,
                        1,
                        1
                    ),
                    c =>
                        c != this,
                    this
                )
        )
        .FirstOrDefault();

    if (
        discarded != null
    )
    {
        await CardCmd
            .Discard(
                ctx,
                discarded
            );
    }

    // ------------------
    // SNAPSHOT ENEMIES
    // ------------------
    var enemies =
        combat
            .GetOpponentsOf(
                creature
            )
            .Where(
                e => e.IsAlive
            )
            .ToList();

    // ------------------
    // APPLY PLAGUES
    // ------------------
    foreach (
        var enemy
        in enemies
    )
    {
        await PowerCmd
            .Apply<
                NecroticPlaguePower>(
                ctx,
                enemy,
                this
                    .DynamicVars[
                        NecroticKey
                    ]
                    .IntValue,
                creature,
                this
            );

        await PowerCmd
            .Apply<
                EbonPlaguePower>(
                ctx,
                enemy,
                this
                    .DynamicVars[
                        EbonKey
                    ]
                    .IntValue,
                creature,
                this
            );
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this
            .DynamicVars[
                NecroticKey
            ]
            .UpgradeValueBy(
                UpgradeAmount
            );

        this
            .DynamicVars[
                EbonKey
            ]
            .UpgradeValueBy(
                UpgradeAmount
            );
    }
}