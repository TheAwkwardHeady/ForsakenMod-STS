using System.Linq;
using System.Threading.Tasks;

using BaseLib.Abstracts;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Models;

public sealed class
    ForsakenCardPlayedModel
    : CustomSingletonModel
{
    public
        ForsakenCardPlayedModel()
        : base(
            receiveCombatHooks: true,
            receiveRunHooks: false)
    {
    }

    // -------------------------------------------------
    // CARD PLAYED
    // -------------------------------------------------
    public override async Task
        AfterCardPlayed(
            PlayerChoiceContext ctx,
            CardPlay cardPlay)
    {
        var card =
            cardPlay?.Card;

        if (
            card == null
        )
        {
            return;
        }

        var player =
            card.Owner;

        var creature =
            player?.Creature;

        if (
            player == null
            || creature == null
        )
        {
            return;
        }

        // ------------------
        // PLAGUED
        // Runtime keywords
        // supported (Rotten Touch)
        // ------------------
        if (
            card.Keywords.Contains(
                ForsakenKeywords.Plagued
            )
        )
        {
            await PlaguedHelper
                .TriggerIfPlagued(
                    ctx,
                    card
                );
        }

        // ------------------
        // VIRULENT
        // Runtime keywords
        // supported (Rotten Touch)
        // ------------------
        if (
            card.Keywords.Contains(
                ForsakenKeywords.Virulent
            )
        )
        {
            // Blood Boil tracking
            VirulentTrackerHelper
                .MarkTriggered();

            // Pandemic
            var pandemicPowers =
                creature
                    .Powers
                    .OfType<
                        ForsakenPandemicPower>()
                    .ToList();

            foreach (
                var power
                in pandemicPowers
            )
            {
                await power
                    .OnVirulentPlayed(
                        ctx,
                        card
                    );
            }
        }

        // ------------------
        // UI
        // ------------------
        ForsakenUIHelper
            .Refresh(
                player
            );
    }
}