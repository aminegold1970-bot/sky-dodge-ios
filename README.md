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

`.github/workflows/build-ios.yml` runs on every push, pull request and manual dispatch:

1. `validate` checks the project structure and package manifest (no license needed).
2. `build-xcode` uses [GameCI unity-builder](https://game.ci/docs/github/builder) to build the registered scene for `iOS` with the version pinned in `ProjectVersion.txt`, then uploads `build/iOS` as the `SkyDodge-iOS-Xcode` artifact.
3. `build-ipa` runs on a macOS runner, imports your Apple signing material, archives with `xcodebuild`, and uploads `SkyDodge.ipa` as an artifact **and** attaches it to a GitHub Release (`skydodge-<run number>`).

### Enabling the build

Both a Unity license and Apple signing secrets are required. Add them in **Settings → Secrets and variables → Actions → New repository secret**. The complete list and export commands are in [`docs/ios-signing.md`](docs/ios-signing.md).

- **Unity:** `UNITY_LICENSE` (Personal `.ulf`) **or** `UNITY_SERIAL` + `UNITY_EMAIL` + `UNITY_PASSWORD` (Pro).
- **Apple:** `APPLE_CERTIFICATE_P12`, `APPLE_CERTIFICATE_PASSWORD`, `APPLE_PROVISIONING_PROFILE`, `APPLE_TEAM_ID`, `APPLE_PROFILE_NAME`.

Without them the workflow still passes and reports a notice. With them, re-run the workflow and download the IPA from the run artifacts or the Releases page. An IPA is a signed build output, so it is delivered as a Release asset rather than committed to source control.
