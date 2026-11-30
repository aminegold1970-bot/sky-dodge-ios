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

`.github/workflows/build-ios.yml` runs on every push, pull request and manual dispatch and **always produces an IPA**:

1. `validate` checks the project structure and package manifest.
2. `build-xcode` uses [GameCI unity-builder](https://game.ci/docs/github/builder) to build the registered Unity scene for `iOS` when a Unity license secret exists.
3. `build-unity-ipa` signs that Xcode project on a macOS runner when Apple signing secrets exist (`SkyDodge-signed.ipa`).
4. `build-native-ipa` always builds `Native/` — a SpriteKit port of the same game — on `macos-14` with `CODE_SIGNING_ALLOWED=NO` and packages `SkyDodge-unsigned.ipa`.
5. `publish-release` attaches every IPA produced in the run to a GitHub Release (`skydodge-<run number>`).

No secrets are needed to get the **unsigned** IPA. It is intended for sideloading on a jailbroken device (AppSync Unified / TrollStore); App Store or non-jailbroken installation requires the signed variant.

### Enabling the signed Unity IPA

Add secrets in **Settings → Secrets and variables → Actions → New repository secret**. Full export commands are in [`docs/ios-signing.md`](docs/ios-signing.md).

- **Unity:** `UNITY_LICENSE` (Personal `.ulf`) **or** `UNITY_SERIAL` + `UNITY_EMAIL` + `UNITY_PASSWORD` (Pro).
- **Apple:** `APPLE_CERTIFICATE_P12`, `APPLE_CERTIFICATE_PASSWORD`, `APPLE_PROVISIONING_PROFILE`, `APPLE_TEAM_ID`, `APPLE_PROFILE_NAME`.

IPAs are build outputs, so they are delivered as run artifacts and Release assets rather than committed to source control.
