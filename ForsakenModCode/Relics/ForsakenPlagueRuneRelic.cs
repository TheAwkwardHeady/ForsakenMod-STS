using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Relics;


public class ForsakenPlagueRuneRelic : ForsakenModRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new MaxHpVar(10M);
        }
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            yield return HoverTipFactory.Static(StaticHoverTip.Transform);
        }
    }

    public override async Task AfterObtained()
    {

        var player = this.Owner;
        var creature = player.Creature;

        // -------------------------------------------------
        // 1. Lose Max HP
        // -------------------------------------------------

        await CreatureCmd.LoseMaxHp(
            new ThrowingPlayerChoiceContext(),
            creature,
            this.DynamicVars.MaxHp.BaseValue,
            cardSource: null);

        // -------------------------------------------------
        // 2. Find all valid Strikes
        // -------------------------------------------------

        var strikes = PileType.Deck
            .GetPile(player)
            .Cards
            .Where(c => c.Tags.Contains(CardTag.Strike))
            .ToList();

        if (strikes.Count == 0)
            return;

        // -------------------------------------------------
        // 3. Pick up to 2 random Strikes
        // -------------------------------------------------

        var rng = player.PlayerRng.Transformations;

        var selected = strikes
            .OrderBy(_ => rng.NextFloat()) // shuffle
            .Take(2)
            .ToList();

        // -------------------------------------------------
        // 4. Build transformations
        // -------------------------------------------------

        var transformations = new List<CardTransformation>();

        foreach (var strike in selected)
        {
            var template = ModelDb.Card<ForsakenPlagueStrikeCard>();

            var scope = strike.CardScope;
            if (scope == null)
                continue;

            var newCard = scope.CreateCard(template, player);

            transformations.Add(new CardTransformation(
                strike,
                newCard
            ));
        }

        // -------------------------------------------------
        // 5. Execute transform
        // -------------------------------------------------

        await CardCmd.Transform(
            transformations,
            rng);

        this.Flash();
    }
}