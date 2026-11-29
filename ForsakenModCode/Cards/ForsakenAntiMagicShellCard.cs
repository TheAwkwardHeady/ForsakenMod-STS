using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenAntiMagicShellCard
    : ForsakenModCard
{
    private const int
        BaseBlock =
            8;

    private const int
        UpgradeBlock =
            4;

    public override bool
        GainsBlock
        => true;

    public
        ForsakenAntiMagicShellCard()
        : base(
            cost: 1,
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
            yield return
                new BlockVar(
                    BaseBlock,
                    ValueProp.Move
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
            foreach (var tip in base.ExtraHoverTips)
                yield return tip;

            yield return
                HoverTipFactory
                    .FromPower<
                        WeakPower>();

            yield return
                HoverTipFactory
                    .FromPower<
                        VulnerablePower>();

            yield return
                HoverTipFactory
                    .FromPower<
                        FrailPower>();
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (Owner?.Creature is not { } creature)
            return;

        await CreatureCmd.GainBlock(creature, DynamicVars.Block, play);

        if (creature.HasPower<VulnerablePower>())
            await PowerCmd.Remove<VulnerablePower>(creature);

        if (creature.HasPower<FrailPower>())
            await PowerCmd.Remove<FrailPower>(creature);

        if (creature.HasPower<WeakPower>())
            await PowerCmd.Remove<WeakPower>(creature);
    }

    // -------------------------------------------------
    // RED GLOW
    // HAS DEBUFF TO CLEANSE
    // -------------------------------------------------
    protected override bool
        ShouldGlowRedInternal
    {
        get
        {
            var creature =
                this.Owner
                    ?.Creature;

            if (
                creature == null
            )
            {
                return false;
            }

            return
                creature
                    .HasPower<
                        WeakPower>()
                ||
                creature
                    .HasPower<
                        VulnerablePower>()
                ||
                creature
                    .HasPower<
                        FrailPower>();
        }
    }

    // -------------------------------------------------
    // GOLD GLOW
    // 2+ DEBUFFS ACTIVE
    // -------------------------------------------------
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            if (Pile?.Type != PileType.Hand)
                return false;

            var creature =
                this.Owner
                    ?.Creature;

            if (
                creature == null
            )
            {
                return false;
            }

            int debuffCount =
                0;

            if (
                creature
                    .HasPower<
                        WeakPower>()
            )
            {
                debuffCount++;
            }

            if (
                creature
                    .HasPower<
                        VulnerablePower>()
            )
            {
                debuffCount++;
            }

            if (
                creature
                    .HasPower<
                        FrailPower>()
            )
            {
                debuffCount++;
            }

            return
                debuffCount
                >= 2;
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this
            .DynamicVars
            .Block
            .UpgradeValueBy(
                UpgradeBlock
            );
    }
}

