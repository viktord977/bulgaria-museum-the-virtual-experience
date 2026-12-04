# Virtual Museum Bulgaria — website

Static, bilingual (Bulgarian default, English at `/en/`) promotional site. No frameworks, no runtime dependencies,
no cookies, no analytics, nothing loaded from other origins. The site is separate from the Unity project.

```
website/
  build.py              build: src/ -> dist/   (Python 3, standard library only)
  prep_assets.py        one-off: fonts (woff2 subset), WebP images, OG image, icons (needs Pillow, fontTools, brotli)
  src/
    index.template.html, privacy.template.html
    i18n/bg.json, en.json      ALL text lives here (keys must match; the build fails if they differ)
    css/site.css, js/site.js
    assets/                    fonts, img, icons
  dist/                 production build (generated, ready to upload)
  tests/test_site.py    Playwright tests
  screenshots/          desktop + mobile screenshots (BG and EN)
  LICENSES.md, RESEARCH-NOTES.md
```

## Local development

```powershell
python build.py                      # writes dist/
cd dist; python -m http.server 8765  # open http://127.0.0.1:8765/  (BG)  and /en/  (EN)
```

Edit text only in `src/i18n/*.json`. Add a language by adding a JSON file and a loop entry in `build.py`.

## Tests

With the server running on port 8765 (`pip install playwright axe-playwright-python`, Chromium installed):

```powershell
python tests/test_site.py
```

It checks, on desktop (1440 px) and mobile (375 px), BG and EN: no third-party requests, no cookies, empty web storage, no console
errors, no horizontal overflow or clipped elements, correct `lang`, anchors, external links, the download button target, language switch,
smooth-scroll button, lightbox (Enter, arrows, focus trap, Escape, focus return), mobile menu, reduced-motion and no-JS.

## Production build and deployment (Vercel)

Live at **https://virtual-museum-bulgaria.vercel.app** (Vercel project `virtual-museum-bulgaria`). The committed `dist/` folder is what is served: `vercel.json`
sets `outputDirectory: dist` with no build step. Rebuild and commit `dist/` after changing anything in `src/`:

```powershell
python build.py --base https://virtual-museum-bulgaria.vercel.app/
```

The base address makes canonical links, `hreflang` and the social-share image absolute. Paths are relative, so the site also works from a sub-folder.

**Automatic deployments:** the Vercel project is connected to `viktord977/bulgaria-museum-the-virtual-experience` with Root Directory `marketing/website`, production branch `main`.
`vercel.json` has `ignoreCommand: git diff --quiet HEAD^ HEAD -- dist vercel.json`, so a push that does not change `dist/` (for example Unity work) skips the build.
GitHub Pages is not used.

**Before going public:** confirm the privacy contact (it points to the repository's Issues page; a school or personal contact may be preferable) and have a native speaker proofread the Bulgarian text.

## The download button

It opens `https://github.com/viktord977/bulgaria-museum-the-virtual-experience`. On 4 December 2026 that repository had **no releases**, and its `FinalBuild/`
files are Git LFS pointers of an older build, so no working installer can be linked yet. The page says this plainly and shows how to build from source.
Once a release with `BulgariaVirtualMuseum-Windows.zip` exists, change `repo_url` in both JSON files to `.../releases/latest` and adjust `dl_p` (and drop the "when published" wording).

## Implemented features

BG/EN localisation with separate indexable pages and `hreflang`; responsive navigation with mobile menu; hero; About; Experience (3 halls, 5 features, platform);
Gallery with keyboard-accessible lightbox; Team; Download; Footer; privacy and cookies page (BG, EN); self-hosted Alegreya (Cyrillic checked); favicon (light/dark), apple-touch icon, Open Graph image;
reveal-on-scroll and hover transitions only, all disabled with `prefers-reduced-motion`; works without JavaScript.

## Measured

Initial transfer about 130–205 KB per page; largest contentful paint under 100 ms on localhost; axe-core: 0 violations on the four pages at both widths.

## Known limitations

- Screenshots are the six frames from the project documentation (Unity editor, Bulgarian interface, 1200×675). The hero is one of them, enlarged; sharper captures from a new build would improve it.
- The language choice is not remembered between visits (by design: it lives in the URL, so nothing is stored and no consent question arises).
- No release/installer exists to download (see above).

Automatic deploys: Vercel builds production from `main` when `marketing/website/dist` or `vercel.json` changes.
