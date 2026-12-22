# Release pipeline

Pushing a version tag such as `v1.2.3` starts
`.github/workflows/release.yml`. The workflow builds WebGL, Android,
and iOS, then deploys to itch.io, Google Play, and App Store Connect.

Jobs only run for tags that match `v*.*.*`. Each deploy job also uses a
GitHub environment whose deployment rule allows tags named `v*` only.
Environment secrets stay unavailable to branch and pull-request runs.

## Cut a release

1. Add the environment secrets listed below.
2. Create the itch.io page, Play Console app, and App Store Connect app
   if they do not exist yet.
3. Upload the first Android App Bundle by hand. Play requires that
   before the API can publish later builds.
4. Tag the commit and push the tag:

```bash
git tag v1.0.0
git push origin v1.0.0
```

The tag becomes the player version (`1.0.0`). The GitHub run number
becomes the Android `versionCode` and iOS build number.

## Environments

| Environment | Destination | Default target |
| --- | --- | --- |
| `itch` | itch.io HTML5 channel | `jupiter-wave/comet-car:html5` |
| `play-store` | Google Play | `internal` track |
| `app-store` | App Store Connect | uploaded build, not submitted |

Optional environment variables:

- `itch`: `ITCH_TARGET`, `ITCH_CHANNEL`
- `play-store`: `PLAY_TRACK` (`internal`, `alpha`, `beta`, `production`)
- `app-store`: `APPLE_TEAM_ID`, `IOS_BUNDLE_ID`

`PLAY_TRACK` defaults to `internal` until a production release has been
promoted in Play Console. Set it to `production` when you want store
releases to go live from the tag.

## Secrets

Store every credential as an **environment secret**, not a repository
secret. Repeat the Unity secrets on all three environments.

### Unity, on `itch`, `play-store`, and `app-store`

| Secret | Value |
| --- | --- |
| `UNITY_EMAIL` | Unity account email |
| `UNITY_PASSWORD` | Unity account password |
| `UNITY_LICENSE` | Contents of `Unity_lic.ulf` for a Personal license |
| `UNITY_SERIAL` | Serial for a Plus or Pro license |

Set `UNITY_LICENSE` or `UNITY_SERIAL`, matching the license type.
GameCI activation docs:
https://game.ci/docs/github/activation/

### itch environment

| Secret | Value |
| --- | --- |
| `BUTLER_API_KEY` | itch.io API key from `butler login` |

Docs: https://itch.io/docs/butler/login.html

### play-store environment

| Secret | Value |
| --- | --- |
| `ANDROID_KEYSTORE_BASE64` | Base64 of the upload keystore |
| `ANDROID_KEYSTORE_PASS` | Keystore password |
| `ANDROID_KEYALIAS_NAME` | Key alias |
| `ANDROID_KEYALIAS_PASS` | Key password |
| `GOOGLE_PLAY_SERVICE_ACCOUNT_JSON` | Play service-account JSON |

Encode the keystore on macOS with:

```bash
base64 -i upload.keystore | pbcopy
```

Play upload docs:
https://game.ci/docs/github/deployment/android/

### app-store environment

| Secret | Value |
| --- | --- |
| `IOS_CERTIFICATE_BASE64` | Base64 of the Apple Distribution `.p12` |
| `IOS_CERTIFICATE_PASSWORD` | Password for that `.p12` |
| `IOS_PROVISIONING_PROFILE_BASE64` | Base64 App Store profile |
| `APP_STORE_CONNECT_API_KEY_ID` | App Store Connect API key ID |
| `APP_STORE_CONNECT_ISSUER_ID` | App Store Connect issuer ID |
| `APP_STORE_CONNECT_API_KEY_CONTENT` | Contents of the `.p8` key file |

Create a Team API key with App Manager access. Docs:
https://docs.fastlane.tools/app-store-connect-api/

The uploaded iOS build appears in App Store Connect for TestFlight and
review. Submitting the version for App Review stays a manual step.
