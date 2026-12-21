# Papa's Series Game Launcher

[简体中文](README.md)

A Windows desktop launcher for organizing and playing the "Papa's" series of
games: large rounded-corner icon cards, an acrylic (frosted-glass) UI,
bilingual interface with matching bilingual game payloads, and Flash titles
run through [Ruffle](https://ruffle.rs/).

> **Important: this repository contains only the launcher itself.**
> No game files, SWFs, original game artwork/icons, or Ruffle binaries are
> included or distributed with this repository. Bring your own legally
> obtained game files and place them as described under "Payload folders".
> The games and related artwork and names are © **Flipline Studios**;
> see "Copyright" at the end.

## Features

- **Game library cards**: large rounded-corner icon cards (Deluxe-style
  radius, outline and shadow) with filters (All / Flash / Deluxe /
  ★ Favorites / Recently played) and search.
- **Acrylic UI**: Windows 11 system acrylic material, Windows 10 acrylic
  blur, automatic fallback to a solid background when unsupported;
  can be turned off in Settings.
- **Bilingual (简体中文 / English)**: UI language and game payload language
  switch together — the Chinese UI launches payloads from `Payload\`,
  the English UI from `PayloadEn\`; card names follow, and save data for
  the two languages is kept separate. The installer picks its wizard
  language from the system UI language and pre-writes the initial language
  setting (existing settings are never overwritten).
- **Favorites & stats**: star a card to favorite it; per-game launch count,
  total play time and last-played time, with a summary and reset in Settings.
- **Today's Menu**: a random game recommendation — launch it or re-roll.
- **Themes**: Auto (follow Windows) / Light / Dark, applied immediately.
- **Save-friendly**: games are mapped to a fixed cache path
  (`%LOCALAPPDATA%\PapasLauncher\cache\games\`) before launching, so saves
  survive moving, upgrading or reinstalling. Clearing the cache does not
  affect settings, favorites, stats or saves.
- **No runtime install needed**: self-contained single-file publish with the
  .NET 10 runtime bundled; runs on machines without .NET 10 installed.

## Requirements

- Windows 10 / Windows 11 (64-bit)
- No .NET pre-install required (self-contained); Settings → Runtime shows
  the actual runtime version.

## Getting started

### Option 1: Installer (recommended)

Run the installer from the releases page (named like
`老爹系列启动器3.0_Setup.exe`) and choose in the wizard:

- **Install location**: any drive/path (e.g. `D:\PapasLauncher`).
  Defaults to the per-user folder
  (`%LOCALAPPDATA%\Programs\老爹系列启动器`), no admin rights needed;
  if you install into a protected folder such as `Program Files`,
  run the installer as administrator.
- **Shortcuts**: desktop and Start Menu shortcuts are optional.

> Note: this open-source repository ships no game payloads. Whether a
> third-party installer bundle includes payloads depends on whoever built
> it; only download from sources you trust and make sure any game files
> in it were obtained legally.

### Option 2: Portable

Put the launcher exe and the payload folders side by side and run the exe:

```
PapasLauncher/
├─ 老爹系列启动器.exe    launcher executable
├─ Payload/              Simplified Chinese payloads (*.swf, bring your own)
└─ PayloadEn/            English payloads (*.swf, bring your own)
```

In portable mode with no settings file, the launcher picks its initial UI
language from the system UI language (Chinese system → 简体中文,
anything else → English).

## Payload folders (bring your own game files)

The launcher loads payloads by game id, with fixed file names `{id}.swf`:

| Folder | Contents |
|---|---|
| `Payload\` | Simplified Chinese payloads, `{id}.swf` |
| `PayloadEn\` | English original payloads, `{id}.swf` |

- You may provide only one of the two folders: switching to a language
  whose payloads are missing shows a "payload missing" message; switch
  back to the language you have and play as usual.
- Use game files you obtained **legally** (e.g. copies you purchased).
  This project does not provide or link to downloads of any game files.
- `Payload/`, `PayloadEn/` and `*.swf` are excluded via `.gitignore`;
  do not commit game files to this repository.

## Settings, cache and saves

| Data | Location |
|---|---|
| Settings / favorites / stats | `%LOCALAPPDATA%\PapasLauncher\settings.json` |
| Unpack cache | `%LOCALAPPDATA%\PapasLauncher\cache\` (size + one-click clear in Settings) |
| Game saves | `%APPDATA%\ruffle\SharedObjects\` (written by Ruffle) |

- Saves are not interchangeable with Adobe Flash Player saves (different
  location): old Flash Player saves won't load here and vice versa.
  They are not lost — switch back to the original player to continue.
- Uninstalling removes the install folder and shortcuts and asks whether
  to also delete settings/favorites/stats/cache; **game saves are always kept**.

## Uninstall

Uninstall "老爹系列游戏启动器" from Windows Settings → Apps or Control Panel,
or run the uninstaller in the install folder.

## Troubleshooting

- **"Payload missing" when launching a game**: make sure the launcher and
  the `Payload` / `PayloadEn` folders are in the same directory and the
  `{id}.swf` for that language exists, or switch back in Settings to the
  language you have.
- **Acrylic rendering glitches** (Remote Desktop, some GPU drivers):
  turn off "Acrylic effect" in Settings to fall back to a solid UI.
- **Antivirus flags the exe**: a self-contained single-file app extracts its
  runtime to a temp folder on first run, which some AV products dislike;
  add the install folder to the allow-list.

## Building from source

See [docs/BUILD.md](docs/BUILD.md) for .NET 10 build steps, supplying your
own payloads and Ruffle, and packaging the NSIS installer.

## Repository layout

```
papas-launcher/
├─ src/            launcher source (WPF / .NET 10)
├─ installer/      NSIS installer script (setup.nsi)
├─ docs/           build and other docs
├─ README.md       Chinese README
├─ README.en.md    this file
└─ LICENSE         MIT (launcher code only)
```

## Copyright

- The "Papa's" series games, their names, artwork and related intellectual
  property belong to **Flipline Studios**. This repository contains **no**
  game files, SWFs or original game icons and claims no rights over them;
  users must supply their own legally obtained game files.
- Ruffle is an independent open-source project, © its authors, distributed
  under its own license. This repository contains no Ruffle binaries;
  obtain it yourself when building and follow its license terms.
- The launcher code in this repository is open-sourced under the
  [MIT License](LICENSE) (Copyright © 2026 aiTT816). The MIT license covers
  only the launcher code — not the games, Ruffle, or any other third-party
  content.
- This is an unofficial fan project, not affiliated with or endorsed by
  Flipline Studios.
