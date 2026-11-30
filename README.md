# Sky Dodge — Unity iPhone game

A real, playable 2D iOS game in a complete Unity 2022.3 LTS project. No downloaded art or audio: every sprite, the starfield and all sound effects are generated in C# at runtime.

## The game

- **Goal:** survive the meteor shower and score as high as you can.
- **Controls:** drag/touch anywhere to steer the ship left and right. Tap to start and to restart.
- **Loop:** dodge red meteors, collect gold gems (`+10`), gain `+1` per second alive. You have 3 lives. Speed and spawn rate ramp up with your score. Best score is saved in `PlayerPrefs`.
- **Feedback:** hit flashes, synthesized coin/hit/start tones, portrait-only layout with safe-area friendly uGUI.

## Repository layout

```
Assets/Scenes/Game.unity     minimal scene, registered for builds
Assets/Scripts/              gameplay, procedural art, audio and HUD
Assets/Editor/BuildScript.cs optional "Tools > Sky Dodge > Build iOS" menu
Packages/manifest.json       packages (uGUI + core modules)
ProjectSettings/             Unity 2022.3.22f1 player settings, portrait iOS
.github/workflows/           GitHub Actions iOS build
scripts/validate-project.sh  structure check that runs in CI
```

## Open it in Unity

1. Install Unity **2022.3.22f1** with the **iOS Build Support** module.
2. Open this repository root as the project folder.
3. Open `Assets/Scenes/Game.unity` and press Play. The `[RuntimeInitializeOnLoadMethod]` bootstrap builds the whole game even from an empty scene.
4. To produce an Xcode project locally, use **Tools → Sky Dodge → Build iOS** (output: `build/iOS`).

## GitHub Actions iOS build

`.github/workflows/build-ios.yml` runs on every push and pull request:

1. `validate` checks the project structure and package manifest (no Unity license needed).
2. `build-ios` uses [GameCI unity-builder](https://game.ci/docs/github/builder) to build the registered scene for `iOS` with the version pinned in `ProjectVersion.txt`, then uploads the generated **Xcode project** as the `SkyDodge-iOS-Xcode` artifact.

### Enabling the actual Unity build

Unity requires a license inside CI. Add **Actions secrets** in this repository (Settings → Secrets and variables → Actions → New repository secret):

- **Unity Personal:** `UNITY_LICENSE` (the license `.ulf` file contents). See [GameCI activation](https://game.ci/docs/github/activation).
- **Unity Pro / serial:** `UNITY_SERIAL`, `UNITY_EMAIL`, `UNITY_PASSWORD`.

Optional: `UNITY_EMAIL` and `UNITY_PASSWORD` are also useful with Personal for license reactivation.

Without one of those secret sets the workflow still passes: it reports a notice and skips only the Unity build step. Add the secrets and re-run the workflow — the Xcode project will then be attached to the run.

### From Xcode project to .ipa

Download the artifact, open `Unity-iPhone.xcodeproj` on a Mac with Xcode, choose your team/signing, and archive. GameCI's Linux build produces the Xcode project; signing and App Store upload need your Apple developer credentials.
