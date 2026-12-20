<p align="center"><img src="docs/screenshots/dota2-vision-esp-main.png" alt="DOTA VISION ESP 1.0.12" width="100%" /></p>
<p align="center"><sub>DOTA VISION ESP 1.0.12 — [x] ESP  [ ] Aimbot  smoothing 1.15  key VK_XBUTTON2  [ ] showWards  |  attached: .exe  |  config.json hot-reload OK</sub></p>

# Dota2 Vision Esp

**dota2-vision-esp** is a Dota 2 hack that draws enemy heroes, creeps, and neutral camps on top of the game window using an external overlay. It reads entity data through a usermode process attach, renders ESP boxes with distance in world units, and offers an aimbot that tracks target bone positions from `m_vecOrigin`. Ships as a standalone `.exe` for Windows.

![Platform](https://img.shields.io/badge/platform-Windows-blue)
![License](https://img.shields.io/badge/license-MIT-lightgrey)
![Status](https://img.shields.io/badge/status-active-brightgreen)

- [Download](#download)
- [Features](#features)
- [Requirements](#requirements)
- [Installation](#installation)
- [Usage](#usage)
- [Configuration](#configuration)
- [Links](#links)
- [Building from source](#building-from-source)
- [Roadmap](#roadmap)
- [Disclaimer](#disclaimer)
- [License](#license)
- [Contributing](#contributing)

## Download

**[Get Dota2 Hack](../../releases/latest)**


**[Get Dota2 Hack](../../releases/latest)**


**[Get Dota2 Hack](../../releases/latest)**


**[Get Dota2 Hack](../../releases/latest)**


All downloads are published on the official page.

**../../releases/latest**

1. Open the releases page linked above.
2. Click the latest asset under Downloads.
3. Extract the archive and run the `.exe` as administrator.

> [!NOTE]
> The page always points to the latest stable build. Third-party mirrors may be unsafe; only grab the `.exe` from the link above.

**[Get Dota2 Hack](../../releases/latest)**

## Features

- **ESP overlay**: draws boxes for heroes, creeps, and neutral camps in a transparent overlay window layered above the game.
- **Hero names and distance**: labels each target with the internal hero short name (`npc_dota_hero_*`) and distance in units.
- **Aimbot**: moves the cursor toward the target bone origin read from `m_vecOrigin`, with configurable smoothing and hotkey.
- **Auto-cast range**: shows whether a target sits inside your ability range (per-hero proxy radius).
- **Enemy-only filtering**: skips allies and your own hero; wards are toggled separately under `showWards`.
- **Fog of war toggle**: reads the visible flag and colors hidden targets red instead of white.
- **Item reader**: lists active cooldowns for common items (Blink Dagger, Black King Bar, Healing Salve).
- **HP/MP bars**: per-target resource bars drawn beside the ESP box, scaled from the health percent field.
- **Config hot-reload**: watches `config.json` for changes and applies new values on the next tick without restarting.
- **Menu overlay**: an in-game panel toggled with `Insert` holds the ESP and aimbot checkboxes plus the enable switch.
- **Activation check**: refuses to attach if the process name is not `.exe` and logs the mismatch to `dota2-vision-esp.log`.
- Writes nothing to the game directory; the only output file is the log next to the `.exe`.

> [!WARNING]
> Using overlays or aimbot the way this tool does violates the Dota 2 terms and can result in a permanent account ban. Run it only in lobbies you control or offline with bots.

## Requirements

- Windows 10 or 11, 64-bit.
- Administrator rights (the overlay layer and process attach require elevation).
- `.NET` 8 desktop runtime for the overlay example project if you build from source.
- The Visual C++ 2015–2022 redistributable is installed with the packaged build.

## Installation

1. Open the releases page at the link in [Download](#download).
2. Download the `.zip` from the latest release.
3. Extract to a folder you control, not inside the Steam or game directory.
4. Right-click the `.exe` and choose Run as administrator.
5. Follow the prompts on the menu overlay, then launch Dota 2.

## Usage

1. Start Dota 2 and wait for the main menu.
2. Launch the `.exe` as administrator; it attaches to `.exe` and confirms in the log.
3. Press `Insert` to show the on-screen menu.
4. Enable ESP, keep aimbot off until you are set up, and pick a smoothing value.
5. Set our aim key binding and close the menu with `Insert`.

```text
DOTA VISION ESP  ,  1.0.12
[ ] Check in inventory read disabled
[ ] Read entity data from only engine (auto-detect)
[ ] Use  (commented read session. need no writes)
...
[ ] Lower-timing collision to only slow (enabled, flag open-list)
[ ] Lower flag (auto-matched to hero, for checking item checks)
[ ] Lower index (comment part in any process checks)
[ ] Show items on ground (safe open-to-edge warning disabled)
[[ "config file load" ] is auto-display from  profile
(take one only, no target then ? to turn "Item reader" OFF?!!
```

## Configuration

Settings are stored in `config.json` next to the executable.

```json
{
  "esp": true,
  "aimbot": false,
  "aimSmoothing": 1.15,
  "aimKey": "VK_XBUTTON2",
  "showWards": false,
  "espColor": "#33ff88"
}
```

## Links

- Downloads: ../../releases/latest
- Source code: https://github.com/phoom2702-ai/dota2-vision-esp
- Issue tracker: https://github.com/phoom2702-ai/dota2-vision-esp/issues

## Building from source

Source is published for transparency; end users should use the ready build.

```bash
git clone https://github.com/phoom2702-ai/dota2-vision-esp.git
cd dota2-vision-esp
msbuild dota2-vision-esp.sln /p:Configuration=Release /p:Platform=x64
```

## Roadmap

- [x] Basic ESP boxes and hero name labels
- [x] Config hot-reload from `config.json`
- [x] Aim key rebinding via `aimKey`
- [ ] Ward and talisman filtering per team
- [ ] Item cooldown reader for Aghanim-based items
- [ ] Multi-monitor overlay DPI fix
- [ ] Not planned: support for Valve-nonstandard engine builds, since offset tables break per patch
- [x] Known issue: aim smoothing reads in ticks before the next patch changes the cursor offset; most comments with reset
  unless the pattern parse fails. Aim in `auto` may less track if we console (first), right? "3C not higher"

## Disclaimer

This tool is provided as is with no warranty. Using it on Dota 2 violates Valve's terms of service, and you are responsible for how you run it. Any account actions taken as a result are on the user.

**[Get Dota2 Hack](../../releases/latest)**

## License

MIT License, see the LICENSE file.

## Contributing

Open an issue before a pull request. Follow the existing code style in the repo (Google C++ naming, 4-space indent, one feature per PR).