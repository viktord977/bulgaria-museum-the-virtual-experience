# Research notes (4 December 2026)

## Privacy and cookies — decisions
- The site is built so that **no consent is needed**: no cookies, no localStorage/sessionStorage, no analytics, no third-party requests (fonts self-hosted, no embeds). The test suite asserts this.
- Language is kept in the URL (`/` Bulgarian, `/en/` English), not stored.
- Fonts are self-hosted because hotlinking Google Fonts transfers visitors' IP addresses to Google; a Munich court (LG München I, 20 Jan 2022, 3 O 17493/20) awarded damages for that and named self-hosting as the fix. It is one first-instance ruling, not binding elsewhere. ([The Register](https://www.theregister.com/2022/01/31/website_fine_google_fonts_gdpr/), [The Hacker News](https://thehackernews.com/2022/01/german-court-rules-websites-embedding.html))
- Bulgarian rules: ePrivacy Directive Art. 5(3) is implemented in Bulgarian law (Electronic Commerce Act and Electronic Communications Act); secondary sources disagree on opt-in vs opt-out, the newer one says opt-in with a strictly-necessary exemption. The regulator is the Commission for Personal Data Protection (cpdp.bg). I could not read the statutory articles themselves, so **check the statute and CPDP guidance before relying on this**. ([ConsentStack](https://www.consentstack.io/regulations/bg-eca), [DLA Piper](https://www.dlapiperdataprotection.com/?t=law&c=BG), [Linklaters](https://www.linklaters.com/en/insights/data-protected/data-protected---bulgaria))
- Language-preference storage is generally treated as exempt interface customisation (CNIL), but exemptions are read narrowly, so the simpler design avoids the question. ([CNIL](https://www.cnil.fr/fr/cookies-et-autres-traceurs/regles/cookies/FAQ?lang=en))
- The policy covers: no cookies, hosting-provider server logs (legitimate interest, Art. 6(1)(f) GDPR), outbound GitHub links, data-subject rights and the CPDP complaint route. This is not legal advice.

## Templates and inspiration
- A single search surfaced open-source Astro landing templates (e.g. astro-landing-page by ttntm, MIT; astro-linksplash, MIT; Syntro, GPL-3.0). **None was used.** Reusing code would add a framework and licence obligations for little gain; the site is hand-written.
- The search returned nothing useful about indie VR game or museum sites, so the design comes from the brief, the project's brand and the real content, not from copied layouts.

## Sources of facts
Repository README, `CREDITS.md` and the project documentation (`Documentation/*.docx`) of `viktord977/bulgaria-museum-the-virtual-experience`.
Where the older project README disagreed (hardware: "Quest 2 and 3S", "Virtual Desktop", ~70 FPS, rifle effect; team roles), the newer documentation was used.
Personal phone numbers and e-mail addresses in the documentation were deliberately not published.
