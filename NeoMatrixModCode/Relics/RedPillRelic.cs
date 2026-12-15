using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using NeoMatrixMod.Pools;
using NeoMatrixMod.Powers;

namespace NeoMatrixMod.Relics;

[Pool(typeof(NeoRelicPool))]
public class RedPillRelic : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override async Task BeforeCombatStart()
    {
        Flash();
        await PowerCmd.Apply<BulletTimePower>(
            new ThrowingPlayerChoiceContext(),
            Owner.Creature,
            1,
            Owner.Creature,
            null);
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner && Owner.Creature.CombatState?.RoundNumber == 1)
        {
            Flash();
            await CardPileCmd.Draw(choiceContext, 1, Owner);
        }
    }
}
