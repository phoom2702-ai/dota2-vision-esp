# Contributing to dota2-vision-esp

Thanks for wanting to help! A few ground rules:

- **Offsets first.** If a new Dota 2 patch broke the ESP, that's the most
  valuable PR you can send. Include your `offsets.json` diff and the game
  build number.
- **Plugins live in `plugins/`.** Don't add new features to the host — add a
  new `IOverlayVisual` plugin instead. The host should stay tiny.
- **No native code in the host.** Native interop belongs in
  `Dota2Vision.Infrastructure`.
- **Keep `Dota2Vision.Contracts` dependency-free.** Any new dep there will
  ripple into every plugin.

## Dev loop

```powershell
dotnet build
dotnet test tests/Dota2Vision.Tests
scripts/build.ps1 -Publish
```

Run `dota2-vision-esp.exe` from `artifacts/publish/` while Dota 2 is running.

## Commit style

`<area>: <short summary>` — e.g. `offsets: bump to 7.38c`,
`radar: fix dire color`, `loader: skip malformed manifests`.