# Sky Dodge — real Unity iPhone game

A complete Unity 2022.3 LTS project that builds a **real Unity iOS player**. Only the Unity Editor can generate the Xcode project and embed `UnityFramework.framework`, so CI uses GameCI with a Unity license and then packages the result on macOS.

## The game

- **Goal:** survive the meteor shower and score as high as you can.
- **Controls:** drag/touch anywhere to steer the ship left and right. Tap to start and to restart.
- **Loop:** dodge red meteors, collect gold gems (`+10`), gain `+1` per second alive. You have 3 lives. Speed and spawn rate ramp up with your score. Best score is saved in `PlayerPrefs`.
- **Feedback:** hit flashes, synthesized coin/hit/start tones, portrait-only uGUI layout.

All tuning values live in a real Unity `ScriptableObject` asset (`Assets/Resources/GameTuning.asset`), and the sprites are real PNG textures under `Assets/Resources/Art/` with procedural fallbacks.

## Repository layout

```
Assets/Scenes/Game.unity                 scene registered for builds
Assets/Scripts/                          gameplay, art loader, audio, HUD
Assets/SkyDodge/Framework/GameTuning.cs  ScriptableObject framework config
Assets/Resources/GameTuning.asset        editable tuning asset
Assets/Resources/Art/*.png               ship, meteor, gem, star, background textures
Assets/Editor/BuildScript.cs             "Tools > Sky Dodge > Build iOS" menu
Packages/manifest.json                   uGUI + core modules
ProjectSettings/                         Unity 2022.3.22f1, portrait iOS settings
.github/workflows/build-ios.yml           Unity -> Xcode -> IPA pipeline
scripts/validate-project.sh              structure check that runs in CI
docs/ios-signing.md                      license + Apple signing setup
```

## Open it in Unity

1. Install Unity **2022.3.22f1** with the **iOS Build Support** module.
2. Open this repository root as the project folder.
3. Open `Assets/Scenes/Game.unity` and press Play. The `[RuntimeInitializeOnLoadMethod]` bootstrap builds the game even from an empty scene.
4. To produce an Xcode project locally, use **Tools → Sky Dodge → Build iOS** (output: `build/iOS`).

## GitHub Actions: real Unity IPA

`.github/workflows/build-ios.yml` runs on pushes to `main`, pull requests and manual dispatch:

1. `validate` checks the Unity project structure, scripts, tuning asset and PNG textures.
2. `build-xcode` uses [GameCI unity-builder](https://game.ci/docs/github/builder) to build the registered Unity scene for `iOS`. **It fails clearly if no Unity license is configured — no substitute IPA is produced.**
3. `build-unity-ipa` downloads the Unity-generated Xcode project, builds it on `macos-latest`, and verifies that `UnityFramework.framework` is inside the `.app` before packaging `SkyDodge-unity-unsigned.ipa`.
4. If Apple signing secrets exist, it also exports `SkyDodge-unity-signed.ipa`.
5. `publish-release` attaches the Unity IPA(s) to a GitHub Release (`skydodge-unity-<run number>`).

### Required secret

Add one of these in **Settings → Secrets and variables → Actions**:

- `UNITY_LICENSE` — Unity Personal license `.ulf` contents, **or**
- `UNITY_SERIAL` + `UNITY_EMAIL` + `UNITY_PASSWORD` — Unity Pro.

See [`docs/ios-signing.md`](docs/ios-signing.md) for how to obtain the license file.

### Optional signing secrets

For an IPA installable on a non-jailbroken iPhone or submitable to TestFlight/App Store, also add:

- `APPLE_CERTIFICATE_P12`, `APPLE_CERTIFICATE_PASSWORD`
- `APPLE_PROVISIONING_PROFILE`, `APPLE_TEAM_ID`, `APPLE_PROFILE_NAME`

The unsigned IPA is sideload-ready for a jailbroken device. IPAs are build outputs, so they are delivered as run artifacts and Release assets rather than committed to source control.
