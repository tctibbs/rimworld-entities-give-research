# Publishing checklist

Nothing is published; the repo is private. Before the GitHub repo or a Workshop page goes public:

## Decide
- [x] **Licence.** MIT (2026-12-05).
- [x] **Name and package id.** Entities Give Research, `tctibbs.entitiesgiveresearch` (renamed from Entity Study Research before release, 2026-12-04); can't change after release.

## Update
- [ ] `About/About.xml`: drop "Private."; add `<url>` to the repo.
- [ ] Test once on plain 1.6 + Anomaly (no Hardcore SK) and note the result in the README.
- [ ] Translations: English only.

## Media
- [x] `About/Preview.png`: 1280×720, Site-Omega cell 1, rate 10 (2026-12-07).
- [x] `docs/media`: containment-log hero, study pulses, inspect, info card, settings, letter (rate 10, 2026-12-07, Hardcore SK, Site-Omega colony).
- [x] Gallery: captioned 1600×900 stills in `workshop/gallery/` (upload in file order).

## Workshop page
- [ ] Paste `workshop/description.bbcode` after replacing `{MEDIA}` with `https://raw.githubusercontent.com/tctibbs/entities-give-research/main/docs/media` and `{REPO}` with the repo URL. Never imgur (blocked in the UK).
- [ ] Tags: Mod, 1.6, Gameplay, Research (as available).
