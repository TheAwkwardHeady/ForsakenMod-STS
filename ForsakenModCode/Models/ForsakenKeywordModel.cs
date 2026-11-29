using System.Runtime.CompilerServices;
using BaseLib.Abstracts;
using ForsakenMod.ForsakenModCode.Cards;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Models;

public sealed class ForsakenKeywordModel() : CustomSingletonModel(CustomSingletonModel.HookType.Combat)
{
    // History holds the mutable card, so remember the keyword on each individual play.
    private static readonly ConditionalWeakTable<CardPlay, object> VirulentPlays = new();
    private static readonly object Virulent = new();

    // An individual Blood Boil draw has one callback. Nested card effects have their own draws.
    private static readonly AsyncLocal<BloodBoilDraw?> PendingDraw = new();
    private sealed record BloodBoilDraw(PlayerChoiceContext Context, Player Owner, int HistoryStart, Func<Task> Hit)
    {
        public bool Claimed { get; set; }
    }

    public static bool WasVirulent(CardPlay play) => VirulentPlays.TryGetValue(play, out _);

    public override Task BeforeCardPlayed(CardPlay play)
    {
        if (play.Card.Keywords.Contains(ForsakenKeywords.Virulent))
            VirulentPlays.GetValue(play, _ => Virulent);

        return Task.CompletedTask;
    }

    public override bool TryModifyKeywordsInCombat(CardModel card, ISet<CardKeyword> keywords)
    {
        return keywords.Contains(ForsakenKeywords.Virulent) && keywords.Add(CardKeyword.Exhaust);
    }

    internal static async Task DrawForBloodBoil(PlayerChoiceContext context, Player player, Func<Task> hit)
    {
        var previous = PendingDraw.Value;
        PendingDraw.Value = new BloodBoilDraw(context, player, CombatManager.Instance.History.Entries.Count(), hit);
        try
        {
            await CardPileCmd.Draw(context, 1, player);
        }
        finally
        {
            PendingDraw.Value = previous;
        }
    }

    public override async Task AfterCardDrawnEarly(PlayerChoiceContext context, CardModel card, bool fromHandDraw)
    {
        var owner = card.Owner;
        var pending = PendingDraw.Value;
        var history = CombatManager.Instance.History;
        var drawEntry = history.Entries.OfType<CardDrawnEntry>().LastOrDefault(entry => entry.Card == card);
        if (drawEntry == null)
            return;

        int plaguesPlayed = PlagueDrawChain.ClaimReplacement(context, owner, drawEntry);

        if (pending is { Claimed: false } && pending.Context == context && pending.Owner == owner
            && history.Entries.Skip(pending.HistoryStart).OfType<CardDrawnEntry>()
                .FirstOrDefault(entry => entry.Actor == owner.Creature) == drawEntry)
        {
            pending.Claimed = true;
        }
        else
        {
            pending = null;
        }

        var combat = card.CombatState;
        if (combat == null || CombatManager.Instance.IsOverOrEnding || owner.Creature.IsDead
            || !card.Keywords.Contains(ForsakenKeywords.Virulent))
            return;

        bool CompletedAutoPlay() => history.Entries.SkipWhile(entry => !ReferenceEquals(entry, drawEntry))
            .OfType<CardPlayFinishedEntry>()
            .Any(entry => entry.CardPlay.Card == card && entry.CardPlay.Player == owner && entry.CardPlay.IsAutoPlay);

        bool isPlague = card.Tags.Contains(ForsakenTags.Plague);

        // Hellraiser and other early draw listeners can already have played this card.
        if (!CompletedAutoPlay())
        {
            if (card.Pile?.Type != PileType.Hand)
                return;

            await PlagueDrawChain.AutoPlay(context, card, isPlague && plaguesPlayed >= PlagueDrawChain.NormalPlagueCount);
        }

        if (owner.Creature.CombatState != combat || owner.Creature.IsDead || CombatManager.Instance.IsOverOrEnding
            || !CompletedAutoPlay())
            return;

        if (isPlague)
            plaguesPlayed++;

        if (pending == null)
        {
            await PlagueDrawChain.DrawReplacement(context, owner, plaguesPlayed, () => CardPileCmd.Draw(context, 1, owner));
            return;
        }

        await pending.Hit();
        if (owner.Creature.CombatState == combat && !owner.Creature.IsDead && !CombatManager.Instance.IsOverOrEnding)
            await PlagueDrawChain.DrawReplacement(context, owner, plaguesPlayed, () => DrawForBloodBoil(context, owner, pending.Hit));
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        var owner = play.Player;
        var card = play.Card;
        if (!card.Keywords.Contains(ForsakenKeywords.Plagued))
            return;

        int count = (card as ForsakenModCard)?.PlaguedCount ?? 1;
        bool upgrade = card is ForsakenModCard modCard ? modCard.GeneratesUpgradedPlagues :
            card.IsUpgraded || (card.Tags.Contains(CardTag.Strike)
                && owner.Creature.GetPower<ForsakenUnholyAuraPower>()?.CreatesUpgradedPlagues == true);
        for (int i = 0; i < count && PlaguedHelper.CanGenerate(owner); i++)
            await PlaguedHelper.AddRandomPlague(owner, PileType.Hand, upgrade);
    }
}
