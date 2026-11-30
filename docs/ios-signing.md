# Building a real Unity `.ipa` in CI

Only the Unity Editor can produce a genuine Unity iOS player — it generates the Xcode project and embeds `UnityFramework.framework`. This repository deliberately produces **no substitute IPA**: the workflow fails clearly unless a Unity license is configured.

## 1. Unity license (required)

In **Settings → Secrets and variables → Actions → New repository secret**, add one of:

| Secret | Value |
| --- | --- |
| `UNITY_LICENSE` | Contents of your Unity Personal license `.ulf` file ([how to get it](https://game.ci/docs/github/activation)) |
| `UNITY_SERIAL` + `UNITY_EMAIL` + `UNITY_PASSWORD` | Unity Pro credentials |

Optional with Personal: `UNITY_EMAIL`, `UNITY_PASSWORD` for license reactivation.

Without this, `build-xcode` fails with an actionable error and no IPA is published.

## 2. Apple signing (optional)

An unsigned Unity IPA is produced automatically and is sideload-ready on a jailbroken device (AppSync Unified / TrollStore). To also produce a signed IPA installable on a normal iPhone or submitable to TestFlight/App Store, you need an **Apple Developer Program** membership and these secrets:

| Secret | How to get it |
| --- | --- |
| `APPLE_CERTIFICATE_P12` | Export your **Apple Distribution** certificate from Keychain Access as `.p12`, then `base64 < cert.p12 \| tr -d '\n'` |
| `APPLE_CERTIFICATE_PASSWORD` | The password you chose when exporting the `.p12` |
| `APPLE_PROVISIONING_PROFILE` | Download an **Ad Hoc** or **App Store** provisioning profile for bundle ID `com.aminegold1970.skydodge`, then `base64 < profile.mobileprovision \| tr -d '\n'` |
| `APPLE_TEAM_ID` | Your Apple Developer Team ID (e.g. `ABCDE12345`) |
| `APPLE_PROFILE_NAME` | The **Name** field inside the provisioning profile (must match exactly) |
| `APPLE_BUNDLE_ID` | Optional; defaults to `com.aminegold1970.skydodge` |
| `IPA_EXPORT_METHOD` | Optional; `ad-hoc` (default) or `app-store` |

To inspect a profile's name: `security cms -D -i profile.mobileprovision | plutil -extract Name raw -`.

## 3. Run it

Push to `main` or use **Actions → Build Unity iOS game → Run workflow**. The pipeline is:

1. `Validate Unity project` — checks scripts, scene, tuning asset and PNG textures.
2. `Build Xcode project with Unity` — GameCI builds `build/iOS` (needs a Unity license secret).
3. `Package Unity IPA on macOS` — builds the Unity Xcode project, verifies `UnityFramework.framework` exists, then packages `SkyDodge-unity-unsigned.ipa`; also exports `SkyDodge-unity-signed.ipa` when Apple secrets exist.
4. `Publish Unity IPA to GitHub Release` — attaches the IPA(s) to `skydodge-unity-<run number>`.

Outputs:

- **Actions artifacts** `SkyDodge-unity-IPA-unsigned` and optionally `SkyDodge-unity-IPA-signed`.
- **GitHub Release** `skydodge-unity-<run number>` with the IPA assets attached.

IPAs are build outputs, not source, so they are intentionally not committed to `main`.
