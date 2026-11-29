using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class
    ForsakenDanceMacabreCard
    : ForsakenModCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, HoverTipFactory.FromCard<ForsakenStrikeCard>()];


    private const int
        BaseDamage =
            10;

    private const int
        BaseEmpower =
            1;

    private const int
        UpgradeEmpower =
            1;

    public
        ForsakenDanceMacabreCard()
        : base(
            2,
            CardType.Attack,
            CardRarity.Uncommon,
            TargetType.AnyEnemy)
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
                new DamageVar(
                    BaseDamage,
                    ValueProp.Move
                );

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

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (play.Target is not { IsAlive: true } target)
            return;

        var owner = Owner;
        var (discarded, empowerBonus) = await DiscardValueHelper.DiscardAndMeasure(
            ctx, owner, DynamicVars["Empower"].IntValue, this);

        if (target.IsAlive)
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue + empowerBonus)
                .FromCard(this, play)
                .Targeting(target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(ctx);
        }

        foreach (var card in discarded)
        {
            if (CombatManager.Instance.IsOverOrEnding || owner.Creature.IsDead)
                break;

            if (card.Owner != owner || !card.Tags.Contains(CardTag.Strike)
                || card.Pile?.Type is not (PileType.Discard or PileType.Exhaust))
                continue;

            await CardCmd.AutoPlay(ctx, card, target.IsAlive ? target : null);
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
                "Empower"
            ]
            .UpgradeValueBy(
                UpgradeEmpower
            );
    }
}