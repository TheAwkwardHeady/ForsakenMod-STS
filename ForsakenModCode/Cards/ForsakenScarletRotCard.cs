using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenScarletRotCard : ForsakenModCard
{
    private int _empowerCount = 1;

    public ForsakenScarletRotCard()
        : base(
            2,
            CardType.Skill,
            CardRarity.Rare,
            TargetType.None)
    {
    }


    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Empower;
            yield return CardKeyword.Exhaust;
        }
    }
    
    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var combat = this.CombatState;
        if (combat == null)
            return;

        // ------------------
        // EMPOWER
        // ------------------
        int empowerValue = await DiscardValueHelper.DiscardAndSum(
            ctx,
            this.Owner,
            _empowerCount,
            this);

        if (empowerValue <= 0)
            return;

        // ------------------
        // CREATE BLOOD PLAGUES (into discard)
        // ------------------
        for (int i = 0; i < empowerValue && PlaguedHelper.CanGenerate(Owner); i++)
        {
            CardCmd.PreviewCardPileAdd(
                await CardPileCmd.AddGeneratedCardToCombat(
                    combat.CreateCard<ForsakenBloodPlagueCard>(this.Owner),
                    PileType.Discard,
                    this.Owner));

            await Cmd.Wait(0.2f);
        }
    }

    protected override void OnUpgrade()
    {
        _empowerCount = 2;
    }
}
