# Neo: The One — Slay the Spire 2 Mod

A playable **Neo** character mod for **Slay the Spire 2** (targeting Early Access **v0.111.1+ / v0.115.0 Beta** on **Godot 4.5.1 .NET 9.0** using **Alchyr.Sts2.BaseLib**).

## Prerequisites
1. **Slay the Spire 2** (Steam)
2. **Godot 4.5.1 (.NET / Mono)** and **.NET 9.0 SDK**
3. **BaseLib-StS2** (`Alchyr.Sts2.BaseLib`) installed in your `<Sts2Path>/mods/` folder.

## Build & Install
1. Open `NeoMatrixMod.csproj` and update `<Sts2Path>` to your local Slay the Spire 2 install directory.
2. Add your custom PNG art assets under `images/card_portraits/` (recommended `1000x760` or `250x190`, named in `snake_case.png` matching each card ID, e.g., `baba_yagas_pencil.png`).
3. Build the C# assembly:
   ```bash
   dotnet build -c Release
   ```
4. Open the project in **Godot 4.5.1 (.NET)** and export the `.pck` (`NeoMatrixMod.pck`) including `mod_manifest.json`, `localization/`, and `images/`.
5. Copy `NeoMatrixMod.dll`, `NeoMatrixMod.pck`, and `mod_manifest.json` into `<Sts2Path>/mods/NeoMatrixMod/`.
