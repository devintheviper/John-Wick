using System.Collections.Generic;
using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using NeoMatrixMod.Cards;
using NeoMatrixMod.Pools;
using NeoMatrixMod.Relics;

namespace NeoMatrixMod.Characters;

public class NeoCharacter : CustomCharacterModel
{
    public override Color NameColor => new("00FF41");
    public override Color DialogueColor => new("00CC33");
    public override Color MapDrawingColor => new("008F11");

    public override CharacterGender Gender => CharacterGender.Masculine;
    public override int StartingHp => 75;
    public override int StartingGold => 99;
    public override int MaxEnergy => 3;

    public override CardPoolModel CardPool => ModelDb.CardPool<NeoCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<NeoRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<NeoPotionPool>();

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<NeoStrike>(),
        ModelDb.Card<NeoStrike>(),
        ModelDb.Card<NeoStrike>(),
        ModelDb.Card<NeoStrike>(),
        ModelDb.Card<NeoDefend>(),
        ModelDb.Card<NeoDefend>(),
        ModelDb.Card<NeoDefend>(),
        ModelDb.Card<NeoDefend>(),
        ModelDb.Card<ThereIsNoSpoon>(),
        ModelDb.Card<BabaYagasPencil>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<RedPillRelic>()
    ];
}
