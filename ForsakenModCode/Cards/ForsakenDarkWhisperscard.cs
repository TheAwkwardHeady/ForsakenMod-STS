using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.Combat;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenDarkWhispersCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Virulent];


    private const int
        BaseEmpower =
            1;

    public
        ForsakenDarkWhispersCard()
        : base(
            cost: 2,
            type: CardType.Skill,
            rarity: CardRarity.Uncommon,
            target: TargetType.Self)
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
            foreach (
                var variable
                in base
                    .CanonicalVars
            )
            {
                yield return
                    variable;
            }

            yield return
                new DynamicVar(
                    "Empower",
                    BaseEmpower
                );
        }
    }

    // -------------------------------------------------
    // KEYWORDS
    // -------------------------------------------------
    public override
        IEnumerable<CardKeyword>
        CanonicalKeywords
    {
        get
        {
            yield return
                ForsakenKeywords
                    .Empower;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var owner = Owner;
        var creature = owner.Creature;
        var power = await PowerCmd.Apply<ForsakenDarkWhispersPower>(context, creature, 1, creature, this);
        if (power != null)
            await power.PlayEarlierDiscards(context);

        if (creature.IsDead || CombatManager.Instance.IsOverOrEnding)
            return;

        int drawAmount = await DiscardValueHelper.DiscardAndSum(context, owner, DynamicVars["Empower"].IntValue, this);
        if (drawAmount > 0 && creature.IsAlive && !CombatManager.Instance.IsOverOrEnding)
            await CardPileCmd.Draw(context, drawAmount, owner);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
        DynamicVars["Empower"].UpgradeValueBy(1);
    }
}
