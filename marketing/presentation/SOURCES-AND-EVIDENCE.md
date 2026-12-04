# Sources and evidence — presentation v2

| Slide claim | Status | Source |
|---|---|---|
| Authors, school, class, supervisor | Confirmed | HANDOFF.md (registration data) |
| Development February–June 2026 | Author-confirmed | Authors' message |
| Quest 2 and Quest 3S tested, stable 72 FPS; Windows PCVR; no standalone claim | Author-confirmed | Authors' message. Connection method (Link/Air Link/cable) NOT confirmed — not stated on slides |
| Flow MainMenu → Hub → three halls; five scenes | Verified | `ProjectSettings/EditorBuildSettings.asset`; `scene1Name..3Name` in `Assets/Scenes/Hub.unity`, `MainMenu.unity` |
| Hall mapping FirstScene=Шипка, SecondScene=Панагюрско, ThirdScene=ВСВ | Author-confirmed | Authors' message |
| Shared systems persist across scenes | Verified | `DontDestroyOnLoad` in `LanguageManager`, `GameSettings`, `MusicManager`, `PauseSystem` |
| OpenXR, XR Interaction Toolkit | Verified | `Packages/manifest.json` (OpenXR 1.16.0, XRI 3.2.2) |
| One narration at a time | Verified in code | `ExhibitionAudioManager.PlayExclusive` |
| Zone-triggered intro narration, button for detailed narration | Author-confirmed | Authors' message; `ExhibitionDetector`, `ExhibitNarrationPlayer` |
| Hall narration is 3D-positioned (not tuned) | Verified | AudioSource Spatial Blend = 1 on hall exhibit `Detector` sources, logarithmic rolloff, Max Distance 500 (default); Hub/MainMenu sources are 2D. Mentioned only in speaker notes |
| Vessel lift/return and glass-case logic | Verified | `MuseumArtifactReturnOnly`, `GlassBoxOpenCloseDetector` |
| Automated tests: pause passes, grab fails at "grab"; 3.12.2026, macOS, Unity 6000.6.9f1, no headset | Documented | Project documentation §4.5 |
| Licence wording | Verified | README.md "Licence" section |
| Vessel is an AI-made model, not an exact copy | Documented | Documentation §4.5, CREDITS.md |
| 1943 omission in hall III | Documented limitation | Documentation §4.5 (speaker notes only) |
| Cyrillic font atlas | Partly verified, NOT presented | Liberation Sans SDF + dynamic fallback exists; Baloo SDF has no Cyrillic glyphs |
| Learning improvement | Not measured | Stated as potential only |
| User/teacher testing | Not established | Stated as a future step |

Images: `assets/app/image1..6.jpeg` are unretouched captures of the application (editor captures extracted from the project documentation, cropped by the picture frame only). Flyer: `marketing/flyer/v2/VMB-flyer-A4-v2.png`. Logo: `marketing/brand/final-B/logo-bg/full-color-dark.png`. QR codes generated from the website and GitHub URLs.
Fonts: Alegreya and Alegreya SC (SIL OFL 1.1), converted from the website's woff2 files; Cyrillic verified (98 Cyrillic glyphs each).
