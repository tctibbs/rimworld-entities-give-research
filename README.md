# Entity Study Research

**Studying Anomaly entities also advances your research project.**

![A colonist studies an entity: knowledge and research both go up](docs/media/study.gif)

## Features

### Study gives research
Each study adds knowledge × 25 research points to the current project. Anomaly knowledge is gained as usual. [Why 25](docs/balance.md).

### No project, no points
If no project is selected, a message says how many points went unused (at most once a day).

![No research project message](docs/media/no-project.jpg)

| More | |
|---|---|
| Rate is a typeable number, with an on/off switch | ![Mod settings](docs/media/settings.jpg) |

## Works with

| Mod | In HSK | You get |
|---|:-:|---|
| [Dark Study to Research](https://steamcommunity.com/sharedfiles/filedetails/?id=3738423008) | No | Not needed: that one converts study only when no Anomaly project is set; this adds on top |

## Needs

| Mod | In HSK |
|---|:-:|
| [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077) | Yes |

## Install

`tools\build.ps1 -Deploy` ([Developing](docs/DEVELOPING.md)). Safe to add or remove mid-save.
