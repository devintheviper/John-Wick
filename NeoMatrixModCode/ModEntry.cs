using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace NeoMatrixMod;

[ModInitializer(nameof(Initialize))]
public static class ModEntry
{
    public const string ModId = "NeoMatrixMod";

    public static void Initialize()
    {
        Log.Info($"[{ModId}] Jacking into the Spire... Neo (The One) mod loaded.");
    }
}
