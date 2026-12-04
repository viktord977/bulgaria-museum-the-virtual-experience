# Virtual Museum Bulgaria — Product Understanding

Sources inspected (Phase 0): the Unity Windows build and repo README at `Desktop/The-Virtual-Bulgaria-Museum` (git remote: yavor-nikolov-buditel-highschool/Virtual-Bulgaria-Museum), the project document `Documents/Bulgarian virutal musuem.docx` (actually an ODT, in Bulgarian), and the folder `Documents/Design/Poster` (a "Yam-Yam" snack poster — **unrelated to this project, ignored**). `C:\Sticker` itself was empty: no screenshots, logos or branding exist yet.

## What it is
A fully interactive educational **VR museum of Bulgarian history** (Unity 6, C#, XR Interaction Toolkit) for Meta Quest 2 / 3S, plus a Windows PCVR build run through Link cable or Virtual Desktop. A school project by students of ЧПГДН СофтУни „Будител“: Viktor Ramakrishna Devanathan (programming/VR systems), Yavor Yavorov Nikolov (3D environment/modelling); supervisor teacher Nikolay Nikolov Palashev (per the document).

## Problem and proposition
Textbooks and digital galleries give text and images but not spatial, hands-on viewing; a physical museum depends on place, time and access. The VR museum lets visitors explore at their own pace, see artefacts in 3D, and hear narration. It **complements, not replaces**, original artefacts and sources. No emphasis on points or game battles.
README claim: no widely accessible interactive VR solution for Bulgarian national history existed — author claim, *not independently verified*.

## Audience
Students, teachers, tourists, museum visitors, history enthusiasts (README + doc).

## Verified features (from README/doc)
- Start screen → Main Hub → themed hall selection; async scene loading with a loading indicator
- Three halls: **Shipka** (4 exhibits: painting, engraving, archival aerial view, modern Liberty Monument view); **Panagyurishte Gold Treasure** (discovery 1949, Thracian goldsmithing/royal rituals, interactive golden ceremonial vessel); **Bulgaria in WWII** (Tripartite Pact 1941, army, rescue of Bulgarian Jews + deportations from administered territories, 1944 shift)
- Bulgarian and English audio narration; short intro on proximity, detailed narration on a physical button
- Teleport + joystick locomotion; pick up/rotate/inspect artefact; settings (sound, music, language); pause menu
- Modular prefab architecture

## Claims needing caution (README vs. document disagree)
| Topic | README | Project doc |
|---|---|---|
| Performance | "stable ~70 FPS" | "no final measured result applied" |
| Exhibit count | not stated | 11 exhibition themes total |
| WWII hall | "fire a Mannlicher M95 rifle, particle effects" | doc says no combat/score emphasis; rifle appears only in README credits |
| Platform | Quest 2 and 3S | "targeted at Quest 2"; PCVR also built |
| Distribution | "Navigate to the build folder", launch exe | repo contains a Windows build; **no Quest APK/store listing found** |
Marketing must not claim Quest standalone store availability, 70 FPS, or shooting features until confirmed.

## Differentiators (usable)
Experience, not text; Bulgarian-first with English; real historical imagery/archival material; hands-on 3D artefact; motion-sickness-aware movement; student-built.

## Visual opportunities
Gold-vessel inspection (Panagyurishte), Shipka engraving/archival photo, hub-and-halls structure, VR headset POV captures from the real build. Real source images exist in `C:\Users\vikto` (Shipka photos/engravings) — **licences/provenance unverified**.

## Public links (README)
YouTube @virtualhistorybg · Instagram @vrhistorybg · TikTok @vr.history.bg · GitHub repo above.

## Unresolved questions for the user
1. Official name for branding: "Virtual Museum Bulgaria", "Virtual Museum of Bulgaria", or Bulgarian „Виртуален музей на българската история“? Primary language of materials: BG, EN or both?
2. How do people get it today (GitHub download only? Quest APK/SideQuest/App Lab)? What is the call to action and URL/QR target?
3. Do I have your OK to capture screenshots/footage by running the .exe (needs a headset or desktop mode)? Do you have existing in-VR captures?
4. Are you the project owner (the name on the school team)? Are the school/ЧПГДН СофтУни „Будител“ and teammates to be credited/logoed?
5. Image rights for Shipka photos/engravings and Panagyurishte treasure imagery; are narration/voices ElevenLabs-generated (doc says some are)?
6. Actual performance and Quest support status; is the WWII rifle interaction in the build?
7. Budget: any paid tools OK (fonts, stock, image-gen, domain)? Printer chosen for stickers/flyers?


---
## UPDATE 2026-12-04 — answers from the user + newest GitHub version
Newest repo: https://github.com/yavor-nikolov-buditel-highschool/bg-history-vr-museum (main, 2026-05-08; cloned to `marketing/references/latest-github`). The older `Virtual-Bulgaria-Museum` remote in the Desktop copy no longer exists; `BG-VR-History-Experience` (2026-05-07) holds the Windows build files. The new repo has **no CREDITS.md** — credits are the "Authors" and "3D Assets & Credits" sections of its README; its `beta` release has **no downloadable assets**.

**Decisions (user):** all materials bilingual EN + BG; call-to-action points to the GitHub repo for now; school + Yavor + Viktor credited; free image-generation tools only; permission to run the .exe.

**Authors per newest README (overrides my earlier reading of the local doc):**
- Yavor Yavorov Nikolov — technical development, programming, system architecture
- Viktor Ramakrishna Devanathan — historical research, audio script, visual organisation
- School: ЧПГДН "СофтУни Будител" (README says Class VIII)
- Supervisor: Nikolay Nikolov Palashev, Lecturer
- Contribution: vase body and weapon variants by Alexander Zahariev (portfolio contribution)
- 3D asset sources (Sketchfab, free licences): Mannlicher M95 rifle, vase base model, museum gallery environment
- LICENSE: GNU GPL v3, "Copyright (C) 2026 Yavor Yavorov Nikolov, Viktor Ramakrishna Devanathan". Note README badge says "Open" and README licence text says assets keep their own licences.
Note: the local project doc credits Viktor with programming and Yavor with 3D — it conflicts with the README. Following the newest GitHub as instructed; flagging in case it should be corrected.

**Claims now confirmed by newest README** (usable, with attribution to the project's own documentation): Quest 2 and 3S targets; "stable ~70 FPS on both target platforms" (README only — project doc says unmeasured, so phrase cautiously or omit); audio narration validated by a history teacher; M95 rifle particle effect in WWII hall; BG/EN audio.
**Confirmed NOT true yet:** Meta Quest Store publication is a roadmap item (unchecked box) — never say "available on Quest Store". Distribution today = GitHub only.
Remaining open: licensing/provenance of the Shipka/archive images used in the build; ElevenLabs/Meshy usage disclosure; whether the in-build WWII rifle should be shown in marketing.
