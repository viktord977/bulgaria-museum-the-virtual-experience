# PROGRESS
- [x] Phase 0 product investigation → research/product-understanding.md
- [x] Phase 1 toolkit research/install → research/creative-toolkit-research.md, toolkit/installation-report.md
- [ ] Phase 2 logo/brand — user answers received 2026-12-04 (see product-understanding.md update); next: capture footage from .exe, then logo directions
Stages 3–6 not started. No approvals yet.
- 2026-12-04: Launched the .exe once (it opens an OpenXR window that does not show on the desktop; Virtual Desktop streamer is running). A full-screen grab captured unrelated private browser content, so it was deleted immediately and not used; app closed. Footage capture needs a method that records only the app window / headset view — pending user choice.
- 2026-12-04: Window-only capture works (toolkit/capture-game.ps1, game-input.ps1). Captured start menu + hub in references/captures. Desktop mode: PLAY works, console arrows (FirstRoom/SecondRoom) work by mouse, but Enter/clicking the board did not enter a hall; halls not yet captured. Visuals in the build are placeholder-grey; 'Activate Windows' watermark appears in captures (must be cropped). Game closed.
- 2026-12-04: User supplied 7 in-game screenshots (rooms 1-3) → references/captures. Low-res (~1340px wide), flat grey rooms; usable as UI/product evidence, not hero imagery. User authorised continuing to Phase 2 without further permission; approval checkpoints still apply.
- 2026-12-04: Phase 2 round 1 built with brand-identity skill (work folder brand/vmb; generator brand/src/make_sets.py). Three directions: A Threshold (nested arches, Sofia Sans Condensed + Source Serif 4, slate+vermilion, recommended), B Vessel (amphora, Alegreya SC, green+gold), C Accession (tag, Unbounded + IBM Plex Mono, blue+magenta). All fonts OFL, pass Bulgarian coverage. Known warnings: A link-colour heuristic; B vessel handles clog at 16px; C derived dark-mode blue/magenta vibrate. Working name still unconfirmed. STOPPED at approval checkpoint; stickers/flyer/website/video not started.
- 2026-12-04: User picked B. Vessel redrawn as one silhouette (old version had junction slivers and read as a jug); text font corrected to Alegreya (was SC); misuses added; full kit built: brand/final-B. Directions A and C archived in brand/vmb (not deleted). Stopped for review before Phase 3 (stickers). Note: BG guidelines PDF not produced; BG lockups provided as SVG/PNG only.
- 2026-12-04: Identity v1.0 approved. Phase 3 started: researched printers (no BG printer found; conflicting bleed advice 2–3 mm), drafted PRINT-SPEC-PROPOSAL.md, built 6 concept stickers (stickers/concepts). Known issues: hall-badge captions too small for print; headset concept weak. Stopped for user selection.
- 2026-12-04: Stickers 1,2,3 kept; 4a regenerated (text inside safe zone, EN caption 8 px of 124 ≈ 6.9 pt at Ø38 mm). v3 sheet in approvals. No production files yet — waiting on printer/bleed/quantity approval.
- 2026-12-04: Checked freshcopy.bg price list: no sticker product, no published file specs; closest lines = foil print 26 €/m², laminate 11 €/m², vinyl 21 €/m², cut foil 30 €/m², min 0.5 m² for vinyl/cut foil. Estimated total ≈ 4–35 € excl. contour cutting (unknown). Drafted BG enquiry (not sent). Waiting for approval before production files.

## 2026-12-04 - Printer changed to Копирни Услуги
- Copy Center FRESH was WRONG; all FRESH specs/files moved to stickers/_superseded-fresh/ (kept, not used).
- New basis: A4 self-adhesive PAPER (EUR 0.20/sheet), colour print A4 EUR 0.40 / A3 EUR 0.80, no laminate unless confirmed, cutting unconfirmed.
- Draft: all 20 stickers fit on ONE A4 landscape sheet (stickers/draft-layout/). Draft only - CMYK recipes not yet applied, cut method unconfirmed.
- Waiting on user to confirm shop answers before final files. Shop NOT contacted.

## 2026-12-04 - Phase 4 flyer draft (A4 + A3)
- Built flyer/VMB-flyer-A4.pdf + A3.pdf (same vector art, A3 = A4 x sqrt2), previews, QR to GitHub repo (decodes at 300 dpi). Text outlined, CMYK.
- Light paper ground, no full-bleed (laser can't print to edge): all ink >= 10 mm from the edge, so no bleed/crop needed.
- Awaiting user approval of design + native-speaker proofread of BG copy. Not yet copied to FLASH-DRIVE.

## 2026-12-04 - Flyer v2 (editorial redesign, user request)
- Installed skills (global): frontend-design (anthropics/skills); product-marketing, copywriting, copy-editing (coreyhaines31/marketingskills).
- flyer/v2/: HTML source + A4 PDF + PNG (300 dpi). Same palette; panel inset so ink stays >= 9 mm from edge. Verified: all required EN/BG strings in PDF text, QR decodes, no overflow. Awaiting approval; BG copy needs native proofread.
- Flyer v2 approved; A3 built; FLASH-DRIVE now has stickers-3mm-border + flyers.

## 2026-12-04 - Phase 5 website built (not deployed)
- website/: static BG (default) + EN site, privacy/cookies pages, self-hosted fonts, no cookies/tracking. dist/ is the production build; tests/test_site.py all pass; axe 0 violations; screenshots in website/screenshots/.
- Download button -> viktord977/bulgaria-museum-the-virtual-experience (no releases exist; FinalBuild is LFS pointers/older build; page says so).
- Facts from the newer repo docs: Quest 2 only (Link/Air Link), roles Devanathan=programming, Nikolov=3D. Flyers/stickers still say "Quest 2 and 3S" and QR -> BG-VR-History-Experience (to fix).
- Not committed/pushed (see push problem). Not deployed to Vercel/GitHub Pages: needs user approval.
- Flyers updated: Quest 2 only, QR -> viktord977 repo, 'Find it on GitHub'; FLASH-DRIVE/flyers refreshed (A4/A3 + CMYK alt).
