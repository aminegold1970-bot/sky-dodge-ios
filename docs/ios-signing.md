# Getting a real `.ipa` from CI

An `.ipa` is a **signed** archive. GitHub Actions cannot create one from this repository alone: it needs (1) a Unity license to generate the Xcode project and (2) your Apple signing material to sign it. Neither can be invented by the workflow, and secrets are never committed to the repo.

## 1. Unity license (to generate the Xcode project)

In **Settings → Secrets and variables → Actions → New repository secret**, add one of:

| Secret | Value |
| --- | --- |
| `UNITY_LICENSE` | Contents of your Unity Personal license `.ulf` file ([how to get it](https://game.ci/docs/github/activation)) |
| `UNITY_SERIAL` + `UNITY_EMAIL` + `UNITY_PASSWORD` | Unity Pro credentials |

Optional with Personal: `UNITY_EMAIL`, `UNITY_PASSWORD` for license reactivation.

Without this, the `Build iOS Xcode project` job skips and no IPA job can run.

## 2. Apple signing (to turn the Xcode project into an `.ipa`)

You need an **Apple Developer Program** membership and these values:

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

If you change the bundle ID in Unity, also update `APPLE_BUNDLE_ID` and the profile to match.

## 3. Run it

Push a commit or use **Actions → Build iOS game → Run workflow**. The pipeline is:

1. `Validate Unity project` — no license needed.
2. `Build iOS Xcode project` — GameCI builds `build/iOS` (needs a Unity license secret).
3. `Sign and package IPA` — macOS runner imports the cert/profile, runs `xcodebuild archive` + `exportArchive`, and produces `SkyDodge.ipa`.

Outputs:

- **Actions artifact** `SkyDodge-iOS-IPA` (retained per workflow run).
- **GitHub Release** `skydodge-<run number>` with `SkyDodge.ipa` attached — this is the file you can download from the repo's Releases page.

An IPA is a build output, not source, so it is intentionally not committed to `main`; the Release/artifact is the right place for it.
