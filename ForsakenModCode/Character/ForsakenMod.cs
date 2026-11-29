using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using ForsakenMod.ForsakenModCode.Cards;
using ForsakenMod.ForsakenModCode.Extensions;
using ForsakenMod.ForsakenModCode.Relics;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;

namespace ForsakenMod.ForsakenModCode.Character;

public class ForsakenMod : PlaceholderCharacterModel
{
    public const string CharacterId = "ForsakenMod";
    public static readonly Color ForsakenColor = new("A86A2A");
    public static readonly Color ForsakenDark = new("4E2E14");
    public static readonly Color ForsakenGreen = new("59FF72");
    public static readonly Color ForsakenGreenDark = new("163D1E");

    public override Color NameColor => ForsakenColor;
    public override Color EnergyLabelOutlineColor => ForsakenGreenDark;
    public override Color MapDrawingColor => new("9AF866");
    public override Color RemoteTargetingLineColor => ForsakenGreen;
    public override Color RemoteTargetingLineOutline => ForsakenGreenDark;
    
    
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 76;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<ForsakenStrikeCard>(),
        ModelDb.Card<ForsakenStrikeCard>(),
        ModelDb.Card<ForsakenStrikeCard>(),
        ModelDb.Card<ForsakenStrikeCard>(),
        ModelDb.Card<ForsakenDefendCard>(),
        ModelDb.Card<ForsakenDefendCard>(),
        ModelDb.Card<ForsakenDefendCard>(),
        ModelDb.Card<ForsakenDefendCard>(),
        ModelDb.Card<ForsakenBloodPactCard>(),
        ModelDb.Card<ForsakenPlagueStrikeCard>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<ForsakenPlagueRelic>()
    ];

    public override CardPoolModel CardPool =>
        ModelDb.CardPool<ForsakenModCardPool>();

    public override RelicPoolModel RelicPool =>
        ModelDb.RelicPool<ForsakenModRelicPool>();

    public override PotionPoolModel PotionPool =>
        ModelDb.PotionPool<ForsakenModPotionPool>();

    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }

    public override string CustomIconTexturePath =>
        "character_icon_char_name.png".CharacterUiPath();

    public override string CustomCharacterSelectIconPath =>
        "char_select_char_name.png".CharacterUiPath();

    public override string CustomCharacterSelectLockedIconPath =>
        "char_select_char_name_locked.png".CharacterUiPath();

    public override string CustomMapMarkerPath =>
        "map_marker_char_name.png".CharacterUiPath();

    public override string CustomEnergyCounterPath =>
        $"{MainFile.ResPath}/scenes/combat/energy_counters/forsaken_energy_counter.tscn";

    public override string CustomCharacterSelectTransitionPath =>
        $"{MainFile.ResPath}/materials/transitions/forsaken_skull_transition_mat.tres";

    public override string CustomVisualPath =>
        "res://ForsakenMod/scenes/creature_visuals/forsaken.tscn";
}