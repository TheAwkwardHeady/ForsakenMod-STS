using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Powers;
using Godot;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class PlaguedHelper
{
    // -------------------------------------------------
    // TRIGGER PLAGUED
    // -------------------------------------------------
    public static async Task
        TriggerIfPlagued(
            PlayerChoiceContext ctx,
            CardModel card)
    {
        var owner =
            card.Owner;

        var creature =
            owner?.Creature;

        var runState =
            creature
                ?.CombatState
                ?.RunState;

        if (
            owner == null
            || creature == null
            || runState == null
        )
        {
            return;
        }

        var plagues =
            PlagueRegistry
                .GetAllPlagues()
                .ToList();

        if (
            plagues.Count == 0
        )
        {
            return;
        }

        var template =
            runState
                .Rng
                .CombatCardGeneration
                .NextItem(
                    plagues
                );

        if (
            template == null
        )
        {
            return;
        }

        var drawPile =
            PileType
                .Draw
                .GetPile(
                    owner
                );

        var discardPile =
            PileType
                .Discard
                .GetPile(
                    owner
                );

        var sourceCard =
            drawPile
                .Cards
                .FirstOrDefault()

            ??

            discardPile
                .Cards
                .FirstOrDefault();

        if (
            sourceCard
                ?.CardScope
            == null
        )
        {
            return;
        }

        var newCard =
            sourceCard
                .CardScope
                .CreateCard(
                    template,
                    owner
                );

        bool shouldUpgrade =
            card.IsUpgraded;

        var aura =
            creature
                .GetPower<
                    ForsakenUnholyAuraPower>();

        if (
            aura != null
            &&
            aura
                .ShouldUpgradeGeneratedPlagues()
        )
        {
            shouldUpgrade =
                true;
        }

        if (
            shouldUpgrade
        )
        {
            CardCmd
                .Upgrade(
                    newCard
                );
        }
        GD.Print(
            $"CREATING PLAGUE: {template.GetType().Name}"
        );
        await CardPileCmd
            .AddGeneratedCardToCombat(
                newCard,
                PileType.Hand,
                owner
            );
    }

    // -------------------------------------------------
    // CREATE RANDOM PLAGUE
    // -------------------------------------------------
    public static CardModel?
        CreateRandomPlague(
            CardModel source,
            PileType destination,
            bool autoAdd = true)
    {
        var owner =
            source.Owner;

        var creature =
            owner?.Creature;

        var runState =
            creature
                ?.CombatState
                ?.RunState;

        if (
            owner == null
            || creature == null
            || runState == null
        )
        {
            return null;
        }

        var plagues =
            PlagueRegistry
                .GetAllPlagues()
                .ToList();

        if (
            plagues.Count == 0
        )
        {
            return null;
        }

        var template =
            runState
                .Rng
                .CombatCardGeneration
                .NextItem(
                    plagues
                );

        if (
            template == null
        )
        {
            return null;
        }

        var drawPile =
            PileType
                .Draw
                .GetPile(
                    owner
                );

        var discardPile =
            PileType
                .Discard
                .GetPile(
                    owner
                );

        var sourceCard =
            drawPile
                .Cards
                .FirstOrDefault()

            ??

            discardPile
                .Cards
                .FirstOrDefault();

        if (
            sourceCard
                ?.CardScope
            == null
        )
        {
            return null;
        }

        var newCard =
            sourceCard
                .CardScope
                .CreateCard(
                    template,
                    owner
                );

        bool shouldUpgrade =
            source
                .IsUpgraded;

        var aura =
            creature
                .GetPower<
                    ForsakenUnholyAuraPower>();

        if (
            aura != null
            &&
            aura
                .ShouldUpgradeGeneratedPlagues()
        )
        {
            shouldUpgrade =
                true;
        }

        if (
            shouldUpgrade
        )
        {
            CardCmd
                .Upgrade(
                    newCard
                );
        }

        if (
            autoAdd
        )
        {
            var pile =
                destination
                    .GetPile(
                        owner
                    );

            // Existing behavior preserved.
            CardPileCmd
                .Add(
                    newCard,
                    pile
                );
        }

        return newCard;
    }

    // -------------------------------------------------
    // CREATE RANDOM PLAGUE WITH PREVIEW
    // -------------------------------------------------
    public static async Task<
        CardPileAddResult?>
        CreateRandomPlagueWithPreview(
            CardModel source,
            PileType destination)
    {
        var owner =
            source.Owner;

        var creature =
            owner?.Creature;

        var runState =
            creature
                ?.CombatState
                ?.RunState;

        if (
            owner == null
            || creature == null
            || runState == null
        )
        {
            return null;
        }

        var plagues =
            PlagueRegistry
                .GetAllPlagues()
                .ToList();

        if (
            plagues.Count == 0
        )
        {
            return null;
        }

        var template =
            runState
                .Rng
                .CombatCardGeneration
                .NextItem(
                    plagues
                );

        if (
            template == null
        )
        {
            return null;
        }

        var drawPile =
            PileType
                .Draw
                .GetPile(
                    owner
                );

        var discardPile =
            PileType
                .Discard
                .GetPile(
                    owner
                );

        var sourceCard =
            drawPile
                .Cards
                .FirstOrDefault()

            ??

            discardPile
                .Cards
                .FirstOrDefault();

        if (
            sourceCard
                ?.CardScope
            == null
        )
        {
            return null;
        }

        var newCard =
            sourceCard
                .CardScope
                .CreateCard(
                    template,
                    owner
                );

        bool shouldUpgrade =
            source
                .IsUpgraded;

        var aura =
            creature
                .GetPower<
                    ForsakenUnholyAuraPower>();

        if (
            aura != null
            &&
            aura
                .ShouldUpgradeGeneratedPlagues()
        )
        {
            shouldUpgrade =
                true;
        }

        if (
            shouldUpgrade
        )
        {
            CardCmd
                .Upgrade(
                    newCard
                );
        }

        return await CardPileCmd
            .AddGeneratedCardToCombat(
                newCard,
                destination,
                owner
            );
    }

    // -------------------------------------------------
    // KEYWORD CHECK
    // -------------------------------------------------
    public static bool
        HasKeyword(
            CardModel card,
            CardKeyword keyword)
    {
        return
            card
                .CanonicalKeywords
                .Contains(
                    keyword
                );
    }
}