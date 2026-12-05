# Changelog

## 0.2.3 (2026-12-05)

- Fixed: study points went to a project none of your benches could research, such as one needing a research terminal you don't have. The research tab lets you pick it, but researchers can't work on it; study no longer can either. The opt-in letter names what's missing.

## 0.2.2 (2026-12-05)

- Changed: the default rate is 10 research points per knowledge (was 20). A rate you set yourself stays.

## 0.2.1 (2026-12-05)

- Changed: the default rate is 20 research points per knowledge (was 25). A rate you set yourself stays.

## 0.2.0 (2026-12-04)

- Changed: renamed from Entity Study Research to Entities Give Research (new packageId `tctibbs.entitiesgiveresearch`; settings start fresh).
- Added: the inspect pane of a studiable entity (and its holding platform) shows the research a study gives.
- Added: the info card's Containment section has "Research from study" under "Knowledge gain from study".
- Added: points past a project's cost go to the next project in the queue.
- Added: the settings show what the rate gives a day, as a share of a researcher.
- Changed: the settings' rate field sits on the right, in line with the checkboxes.
- Changed: unused points are no longer a message; an opt-in letter (off by default) says so, and names its setting.
- Changed: a project that can't be researched yet (missing bench, techprint or prerequisite) gets no points.
- Changed: the "Research +N" mote starts above the knowledge mote, in a stronger blue.

## 0.1.0 (2026-12-04)

- Added: studying an Anomaly entity or object also adds knowledge × 25 research points to the current project (rate in the settings).
- Added: with no project selected, a message says how many points went unused (at most once a day).
