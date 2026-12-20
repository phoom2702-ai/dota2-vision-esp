# Architecture — dota2-vision-esp

The host process is a small WinExe that:

1. Attaches to `dota2.exe` via `DotaMemoryReader` (OpenProcess + ReadProcessMemory).
2. Loads every `Dota2Vision.Plugin.*.dll` from `<app>/plugins/` using a
   collectible `AssemblyLoadContext`, so hot-reloading plugins during dev is possible.
3. Runs the overlay window loop at ~1 kHz and calls `RenderFrame` on each
   registered `IOverlayVisual` with the current `EntitySnapshot`.

## Layers

- `Dota2Vision.Contracts` — plugin contracts, models, manifest DTOs. No deps.
- `Dota2Vision.PluginLoader` — assembly scanning, manifest scanning, registry.
- `Dota2Vision.Render` — built-in ESP renderer (boxes, health bars, snaplines).
- `Dota2Vision.Infrastructure` — process memory reader, native interop.
- `Dota2Vision.Host` — entry point, overlay window, hotkey loop.
- `plugins/*` — out-of-tree ESP / radar / aim-assist plugins.

## Adding a plugin

Create `plugins/<name>/Dota2Vision.Plugin.<Name>.csproj`, implement
`IOverlayVisual`, drop a `<name>.plugin.json` next to the DLL. No host rebuild
required.