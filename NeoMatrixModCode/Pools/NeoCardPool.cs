using BaseLib.Abstracts;
using Godot;

namespace NeoMatrixMod.Pools;

public class NeoCardPool : CustomCardPoolModel
{
    public override string Title => "neo";
    public override Color DeckEntryCardColor => new("00FF41"); // Matrix digital rain green
    public override bool IsColorless => false;
}
