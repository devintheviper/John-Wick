using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using NeoMatrixMod.Pools;

namespace NeoMatrixMod.Cards;

[Pool(typeof(NeoCardPool))]
public abstract class NeoCardBase(int cost, CardType type, CardRarity rarity, TargetType target)
    : CustomCardModel(cost, type, rarity, target)
{
    public override string CustomPortraitPath =>
        $"res://NeoMatrixMod/images/card_portraits/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png";

    public override string PortraitPath =>
        $"res://NeoMatrixMod/images/card_portraits/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png";
}
