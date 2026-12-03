# Виртуален музей на българската история
## Bulgaria Virtual History Museum

A bilingual (Bulgarian / English) VR museum built with Unity for PCVR on Meta Quest 2.
Entry for the National Autumn IT Tournament „Джон Атанасов“ 2026/2027, software applications, grades VIII–X.

**Authors:** Виктор Рамакрищна Деванатан, Явор Яворов Николов
**Supervisor:** Николай Николов Палашев · ЧПГДН „СофтУни БУДИТЕЛ“, Sofia

| Hall | Theme |
|---|---|
| I | The defence of Shipka Peak |
| II | The Panagyurishte golden treasure |
| III | Bulgaria during the Second World War |

## Requirements

- Windows PC capable of PCVR
- Meta Quest 2 with controllers, connected with Quest Link or Air Link

## Install and uninstall

Take the package `BulgariaVirtualMuseum-Windows.zip` (made by the build step below).

1. Extract the whole zip.
2. Run `Install.cmd`. It copies the program to your user profile (no administrator rights) and creates shortcuts.
3. To remove it, run `Uninstall.cmd` in the installed folder, or use Windows Settings → Apps. This also deletes the saved settings.

> **The `FinalBuild/` folder is the old build.** It does not contain the changes made for this version
> (Bulgarian interface, new music, new font, installer). Rebuild before distributing the program.

## Build from source

1. Install [Unity 6000.2.14f1](https://unity.com/releases/editor/archive) with Windows Build Support, and [Git LFS](https://git-lfs.com).
2. `git lfs install`, then `git clone` this repository.
3. On Windows, run `build-windows.cmd`, or open the project in Unity and choose **Museum → Build Windows**.
4. The program appears in `Build/Windows/`; the script also makes `Build/BulgariaVirtualMuseum-Windows.zip`.

## Repository layout

| Path | Contents |
|---|---|
| `Assets/Scenes/` | Main menu, hub and the three halls |
| `Assets/scripts/` | The project's C# code |
| `Assets/Tests/` | PlayMode tests |
| `Assets/Editor/` | Windows build tool |
| `Installer/` | Install and uninstall scripts shipped with the build |
| `Documentation/` | Project documentation, flyer and presentation |
| `Tools/` | Script that generated the background music, the wood texture and three narrations |
| `CREDITS.md` | Authors, licences and AI tools |
| `SUBMISSION.md` | What is still to be done before the tournament |

Adding a Bulgarian translation for a new on-screen text takes one line in `Assets/scripts/UiLocalizer.cs`.

## Licence

Copyright © 2026 Виктор Рамакрищна Деванатан and Явор Яворов Николов.

The authors' own source code and original media are free software under the
[GNU General Public License](LICENSE), version 3 or any later version. They come without any warranty.

Additional permission under GPL version 3 section 7: you may combine or link this program with the
Unity runtime, the Unity packages listed in `Packages/manifest.json` and the third-party assets listed in
`CREDITS.md`, and distribute the result, without those parts having to be licensed under the GPL.

**The licence does not cover third-party material.** Models, images, fonts, sounds and packages keep their own
terms; see [CREDITS.md](CREDITS.md). The documents in `Docmuments/` are not licensed for reuse.
