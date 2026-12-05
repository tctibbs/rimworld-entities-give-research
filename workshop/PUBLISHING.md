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
- [x] `About/Preview.png`: 1280×720, from the 0.2 study recording (2026-12-04).
- [x] `docs/media`: hero GIF, motes, inspect, info card, settings (0.2, 2026-12-04, Hardcore SK, quick-test colony).
- [ ] Re-shoot `motes.jpg`, `study.gif`, `inspect.jpg`, `info-card.jpg`, `settings.jpg` and `Preview.png` at the default rate 20 (shot at 25).
- [ ] Gallery: captioned 1600 px stills in `workshop/gallery/`.

## Workshop page
- [ ] Paste `workshop/description.bbcode` after replacing `{MEDIA}` with `https://raw.githubusercontent.com/tctibbs/entities-give-research/main/docs/media` and `{REPO}` with the repo URL. Never imgur (blocked in the UK).
- [ ] Tags: Mod, 1.6, Gameplay, Research (as available).
