# AR anchoring starter: scene setup

The repo root is the Unity project. Scripts live in `Assets/_Project/Scripts/`, one folder per workstream.

## 1. Packages (Window > Package Manager)
- AR Foundation
- Google ARCore XR Plugin
- Input System (say **Yes** when Unity asks to restart / enable the new input backend)
- TextMeshPro (import "TMP Essentials" when prompted)

## 2. Project settings
- Edit > Project Settings > XR Plug-in Management > Android tab: tick **Google ARCore**.
- Desktop tab: tick **XR Simulation** (lets you test in the editor).
- File > Build Profiles: switch platform to **Android**.
- Project Settings > Player > Android > Other Settings: Minimum API Level per ARCore requirements; Graphics APIs: OpenGLES3 (remove Vulkan if ARCore warns).
- Project Settings > Editor: Asset Serialization = **Force Text** (better Git merges).

## 3. Scene
1. In a new scene, delete the default Main Camera.
2. GameObject > XR > **AR Session**.
3. GameObject > XR > **XR Origin (Mobile AR)**.
4. On the XR Origin, add components: **AR Plane Manager** (assign the default AR plane prefab, GameObject > XR > AR Default Plane, saved as a prefab), **AR Raycast Manager**, **AR Anchor Manager**.
5. Also on the XR Origin: **ARPlacementController**, **SceneManipulator**, **SprinklerSelector**. Drag the XR Origin into the `placement` field of the last two.
6. Create a prefab named `ScenarioRoot` (an empty object with a placeholder warehouse floor and one sprinkler cube that has **SelectableSprinkler** + a Box Collider). Assign it to ARPlacementController's `Scenario Root Prefab`.
7. UI: GameObject > UI > Canvas. Add a TextMeshPro text (hint label) with **TrackingStatusUI** on it; assign the label and the XR Origin. Add a **Reset** button whose OnClick calls `ARPlacementController.ResetScene`.

## 4. Run
- Editor: press Play with XR Simulation enabled.
- Phone: connect the Pixel (USB debugging on), File > Build Profiles > **Build and Run**.

## For teammates
- Put all content under `ScenarioRoot`, never directly in world space.
- Subscribe to `ARPlacementController.ScenePlaced` / `SceneReset` and `SprinklerSelector.SprinklerSelected`.
