using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenBloodScytheCard
    : ForsakenModCard
{
    public
        ForsakenBloodScytheCard()
        : base(
            2,
            CardType.Attack,
            CardRarity.Uncommon,
            TargetType.AllEnemies)
    {
    }

    // -------------------------------------------------
    // TAGS
    // -------------------------------------------------
    protected override
        HashSet<CardTag>
        CanonicalTags
        =>
        new()
        {
            ForsakenTags
                .Blood
        };

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return new CardsVar(2);
            yield return
                new DamageVar(
                    15,
                    ValueProp.Move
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
        var combat =
            this.CombatState;

        var owner =
            this.Owner;

        if (
            combat == null
            || owner == null
        )
        {
            return;
        }

        // -----------------------------
        // DAMAGE ALL ENEMIES
        // -----------------------------
        await DamageCmd
            .Attack(
                this
                    .DynamicVars
                    .Damage
                    .BaseValue
            )
            .FromCard(
                this,
                play
            )
            .TargetingAllOpponents(
                combat
            )
            .WithHitFx(
                "vfx/vfx_attack_slash"
            )
            .Execute(
                ctx
            );

        if (!PlaguedHelper.CanGenerate(owner))
            return;

        // -----------------------------
        // CREATE BLOOD PLAGUES
        // -----------------------------
        var previews =
            new List<CardPileAddResult>();

        for (
            int i = 0;
            i < DynamicVars.Cards.IntValue && PlaguedHelper.CanGenerate(owner);
            i++
        )
        {
            var bloodPlague =
                combat
                    .CreateCard<
                        ForsakenBloodPlagueCard>(
                        owner
                    );

            if (
                this.IsUpgraded
            )
            {
                CardCmd
                    .Upgrade(
                        bloodPlague
                    );
            }

            var result =
                await CardPileCmd
                    .AddGeneratedCardToCombat(
                        bloodPlague,
                        PileType.Discard,
                        owner
                    );

            previews
                .Add(
                    result
                );
        }

        // -----------------------------
        // SHOW PREVIEW
        // -----------------------------
        CardCmd
            .PreviewCardPileAdd(
                previews
            );

        // -----------------------------
        // PAUSE
        // -----------------------------
        await Cmd
            .CustomScaledWait(
                1.25f,
                1.75f
            );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this
            .DynamicVars
            .Damage
            .UpgradeValueBy(
                4
            );

        DynamicVars.Cards.UpgradeValueBy(1);
    }
}
