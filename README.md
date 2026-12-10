# AR Sprinkler Selection & Coverage Training Simulator

UConn senior design project sponsored by The Hartford (Risk Engineering).
Team: Simon Adille, Luke Cruz, Charlotte Manolo, Alexandra Xu.

**Unity version:** 6000.6.7f1 (everyone must use this exact version)
**Platform:** Android (ARCore), AR Foundation 6.x

## Repository layout

```
seniordesign/
├── Assets/
│   └── _Project/
│       ├── Scenes/            # Luke: ARMain scene, integrated builds
│       ├── Prefabs/           # Shared: each person owns their own prefabs (Luke owns ScenarioRoot)
│       ├── Materials/         # Alexandra: materials and shaders for coverage visuals
│       ├── Models/            # Alexandra: warehouse and sprinkler models (.fbx, Git LFS)
│       ├── UI/                # Simon: training screens, feedback panels
│       └── Scripts/
│           ├── AR/            # Luke: tracking, placement, anchoring, interaction
│           ├── Scenario/      # Charlotte: scenario data, conditions, reference responses
│           ├── Assessment/    # Simon: training screens, feedback, scoring
│           └── Visualization/ # Alexandra: coverage effects, overlap, obstruction visuals
├── Packages/                  # Luke: package changes go through Luke (affects everyone)
├── ProjectSettings/           # Luke: build, XR, and player settings
├── docs/                      # Shared: setup notes, test logs, reports
├── .gitignore                 # Luke
└── .gitattributes             # Luke: Git LFS rules for large assets
```

## Folder owners

| Person | Owns |
| --- | --- |
| Luke Cruz | `Scripts/AR/`, `Scenes/`, `ScenarioRoot` prefab, `Packages/`, `ProjectSettings/`, repo setup |
| Charlotte Manolo | `Scripts/Scenario/` |
| Simon Adille | `Scripts/Assessment/`, `UI/` |
| Alexandra Xu | `Scripts/Visualization/`, `Models/`, `Materials/` |
| Everyone | `Prefabs/` (your own prefabs), `docs/` |

The owner reviews pull requests that change their folders. Ask the owner before editing files in someone else's folder.

## Getting started
1. Install Git LFS once: `git lfs install`
2. Clone this repo and open the folder in Unity Hub (Add project from disk) with Unity 6000.6.7f1.
3. Follow `docs/SETUP.md`.

## Rules
- All scenario content goes under the anchored `ScenarioRoot` object, never directly in world space.
- Work on a branch and open a pull request into `main`.
