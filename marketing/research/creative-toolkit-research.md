# Creative Toolkit Research

Evidence tiers: **A** = independently corroborated, **B** = author-reported / directory listings only, **C** = untested. Stats from the public GitHub API on 2026-12-04. Web search found *no* independent Reddit/X user reports for any selected skill (only directory listings and one Reddit thread title for logo-design, content unread) — so all quality evidence below is B unless I tested it myself (marked **tested**).

| Skill/tool | Repo / site | What it does | Selected? | Evidence | Install | Deps | Limitations |
|---|---|---|---|---|---|---|---|
| brand-identity | github.com/fatihaydost/brand-identity-skill | 3–4 measured identity sets (logo+type+palette), identity cards, guideline kit PDF | **Yes** (guidelines kit, measured contrast/fonts) | B: 533★, MIT, pushed 2026-12-03, 2 open issues; repo ships tests/evals. Tested: `brand.py` runs, deps import | copied `skills/brand-identity` to `~/.claude/skills` (plugin route: `/plugin install brand-identity@brand-identity-skill`) | Python 3.10+, fonttools, uharfbuzz, skia-pathops, Chromium browser | Some Google-Fonts fetching (see its "Network and privacy"); name clashes with other brand-identity skills |
| logo-design | github.com/kaankiziltug/logo-design-skill | Logo craft, SVG audit, concept sheets, export variants, 1,400-logo library | **Yes** (logo construction/export) | B: 8.5k★ (listings disagree 125–7.4k; treat as unreliable), MIT. **Tested**: render_png via Edge, svg_audit gave sane output | copied `skills/logo-design` (plugin: `/plugin marketplace add kaankiziltug/logo-design-skill`) | none required; Edge/Chrome; optional cairosvg | Overlaps brand-identity; used for the mark, brand-identity for system/guidelines |
| motion-graphics | github.com/cskwork/motion-graphics-skill | HTML frame-accurate video via Playwright + ffmpeg, launch video/Shorts formats | **Yes** (video) | C/B: 1★, created 2026-10-05, MIT — very thin evidence; selected because workflow is deterministic, inspected, and matches ffmpeg/Playwright stack | copied `skills/motion-graphics` | Node 18+, ffmpeg, Playwright Chromium (installed) | Unproven by community; expects real app captures |
| landing-page | github.com/Aston1690/claude-skill-landing-page | Landing page build with research, browser QA, Vercel step | **Yes** (website) | C: 0★, MIT. Its install.sh targets Hermes, so I copied SKILL.md + references manually | manual copy | none | unproven; will be supervised |
| deploy-to-vercel | github.com/vercel-labs/agent-skills | Official Vercel preview/prod deploy | **Yes** | B+: Vercel org, 35k★, 211 open issues, no license field | copied `skills/deploy-to-vercel` | Vercel CLI (installed 68.6.0) | needs login |
| web-design-guidelines | same repo | UI/accessibility review | **Yes** (QA) | same | copied | none | review only |
| app-launch-page | 2002Bishwajeet/app-launch-page | landing spec for TanStack + waitlist | Rejected | 0★; waitlist/SaaS-oriented, wrong fit; duplicates landing-page | — | | |
| claudestory motion-graphics | JulianVolodia/claudestory_motion-graphics-skills | 30–45s SaaS launch video prompts, brand-intake | Rejected | 0★; SaaS-launch template; overlaps motion-graphics; target length <60s | — | | |
| vercel-deploy plugin | vercel/vercel-deploy-claude-code-plugin | thin deploy wrapper | Rejected | stale (Dec 2025), 16★, redundant with official skill | — | | |
| Remotion | remotion.dev | React video | Rejected for now | requires company licence for commercial use above small-team threshold (verify at remotion.dev before use) | | | |
| FFmpeg | gyan.dev build 9.1 | encode/convert | **Installed, tested** | winget Gyan.FFmpeg | | | |
| ImageMagick | imagemagick.org 7.1.2-36 | raster conversion | **Installed** | winget | | | |
| Playwright 1.65.2 | playwright.dev | browser testing/frame capture | **Installed** (Chromium installed) | | | | |
| Inkscape | inkscape.org | vector editing, PDF/CMYK-ish export | **Install failed** (UAC cancelled) | | `winget install Inkscape.Inkscape` | | optional; fallback = Chromium PDF + Ghostscript/ImageMagick |
| cairosvg | pip | SVG→PNG | installed but **non-functional** (no libcairo DLL); skill falls back to Edge | | | | |
| Image generation | — | | **Not installed**: paid APIs need your approval; Blender MCP can generate images at a cost | | | | |
