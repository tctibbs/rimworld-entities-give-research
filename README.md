# Entity Study Research

**Studying Anomaly entities also advances your research project.**

Time in the containment room is no longer time away from research: every study session pushes the current project forward, and dark study still gets its knowledge.

![A colonist studies a gorehulk: knowledge and research both go up](docs/media/study.gif)

## Features

### Study gives research
Each study adds knowledge × 25 research points to the current project, shown above the entity. A gorehulk session gives about 57. Points past a project's cost go to the next project in your queue.

![Basic +0.45 and Research +11 rise from a studied gorehulk](docs/media/motes.jpg)

### See what a study is worth
The entity's inspect pane and info card show the research a session gives.

![Research per study on the holding platform's inspect pane](docs/media/inspect.jpg)

### Fair by default

| At 25 per knowledge | Research |
|---|---|
| One study session (2 knowledge) | 50 points |
| One held entity, per day | ~25: 15% of a researcher |
| Four held entities, per day | ~100: 60% of a researcher |

It helps; it doesn't replace researchers. [Why 25](docs/balance.md).

| More | |
|---|---|
| Info card line next to Knowledge from study | ![Research from study on the info card](docs/media/info-card.jpg) |
| Typeable rate, what it gives a day, on/off switch | ![Mod settings](docs/media/settings.jpg) |

## Works with

| Mod | In HSK | You get |
|---|:-:|---|
| [Research Tree SK](https://steamcommunity.com/sharedfiles/filedetails/?id=1266570759) | Yes | Overflow follows your queue |
| Extended Research Requirements (no Workshop page) | Yes | Its requirements still apply |
| [Dark Study to Research](https://steamcommunity.com/sharedfiles/filedetails/?id=3738423008) | No | Not needed: it converts study only when no Anomaly project is set |

Any storyteller and difficulty. With no project selected, study gives knowledge only, as in vanilla.

## Needs

Anomaly (DLC), and:

| Mod | In HSK |
|---|:-:|
| [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077) | Yes |

## Install

Build with `tools\build.ps1 -Deploy`. Safe to add or remove mid-save: it stores nothing in the save.

[Balance](docs/balance.md) · [Developing](docs/DEVELOPING.md) · [Changelog](CHANGELOG.md)
