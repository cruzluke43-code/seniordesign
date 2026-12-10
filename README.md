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
│       ├── Scenes/          # Unity scenes
│       ├── Prefabs/         # ScenarioRoot, sprinkler heads, UI prefabs
│       ├── Materials/
│       ├── Models/          # Blender exports (.fbx, tracked with Git LFS)
│       ├── UI/
│       └── Scripts/
│           ├── AR/            # Luke: tracking, placement, anchoring, interaction
│           ├── Scenario/      # Charlotte: scenario data, conditions, reference responses
│           ├── Assessment/    # Simon: training screens, feedback, scoring
│           └── Visualization/ # Alexandra: coverage effects, overlap, obstruction visuals
├── Packages/                # created by Unity
├── ProjectSettings/         # created by Unity
├── docs/                    # setup notes, test logs, reports
├── .gitignore
└── .gitattributes           # Git LFS rules for large assets
```

## Getting started
1. Install Git LFS once: `git lfs install`
2. Clone this repo and open the folder in Unity Hub (Add project from disk) with Unity 6000.6.7f1.
3. Follow `docs/SETUP.md`.

## Rules
- All scenario content goes under the anchored `ScenarioRoot` object, never directly in world space.
- Work on a branch and open a pull request into `main`.
