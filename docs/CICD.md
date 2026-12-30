# Release pipeline

Pushing a version tag starts `.github/workflows/release.yml`.
A full tag such as `v2.0.2` builds WebGL, Android, and iOS, then
deploys to itch.io and App Store Connect. A web tag such as
`v2.0.1-web` builds WebGL and deploys only to itch.io. Play Store
uploads stay off until the Android signing key is confirmed.
Web and mobile share one version line, so each release bumps the
patch number even when only itch.io ships.

Jobs run for tags that match `v*.*.*` or `v*.*.*-web`. Each deploy
job uses the `prod` GitHub environment, whose deployment rule allows
tags named `v*` only. Environment secrets stay unavailable to branch
and pull-request runs.

## Cut a release

1. Add the environment secrets listed below.
2. Create the itch.io page if it does not exist yet. Use the existing
   App Store Connect app for `com.wixsite.edgarsanmartinjr.CometCar`.
3. Confirm the keystore secrets hold the upload key Play expects and
   that the service account can release the app. Then replace
   `if: false` on the `play-store` job with
   `if: needs.prepare.outputs.web_only != 'true'`.
4. Tag the commit and push the tag. Use `v2.0.1-web` for itch.io
   only, or `v2.0.2` for itch.io plus the mobile stores:

```bash
git tag v2.0.1-web
git push origin v2.0.1-web
```

The first Plus release starts at `v2.0.0`. Both tag forms set the
player version from the numeric part, so `v2.0.1-web` becomes
`2.0.1`. The GitHub run number becomes the iOS build number. The
Android `versionCode` is the run number plus 1000, so it stays above
the codes of the old Play listing. Raise `AndroidBuildNumberOffset`
in `Assets/Editor/ReleaseBuild.cs` if Play reports a higher code.

## Environment

All three deploys use the `prod` environment.

| Destination | Default target |
| --- | --- |
| itch.io HTML5 channel | `jupiter-wave/comet-car:html5` |
| Google Play | paused in the workflow |
| App Store Connect | uploaded build, not submitted |

On the itch Edit game page, set Embed in page to **405 × 720**.
Turn Mobile friendly on. Desktop pages then show the full portrait
game without clipping START. Phone browsers still launch fullscreen.

Optional `prod` environment variables:

- `ITCH_TARGET`, `ITCH_CHANNEL`
- `PLAY_TRACK` (`internal`, `alpha`, `beta`, `production`)

The Android package name, iOS bundle ID, and Apple team ID come from
Unity Player Settings. iOS uses `com.wixsite.edgarsanmartinjr.CometCar`
and Android uses `rWave.CometCare.CometCar`, so uploads land on the
existing store pages. Android release builds target API 36 so Play
updates stay allowed. The Play job passes `AndroidApiLevel36` and the
keystore, and `ReleaseBuild` applies both.

`PLAY_TRACK` defaults to `internal` until a production release has been
promoted in Play Console. Set it to `production` when you want store
releases to go live from the tag.

## Web compression

Keep Unity's **Decompression Fallback** on. itch.io serves `.br` files
without Brotli encoding, which roughly doubles the first download.

## Build caches

Both workflows build through `.github/actions/unity-build`. A tag run
cannot read caches written by another tag, so
`.github/workflows/warm-cache.yml` builds WebGL and iOS on `master`
and saves their Unity `Library` folders there. Tag runs only restore.

The warm-up runs when game files change on `master`, every five days
(GitHub drops caches unread for seven), and on demand:

```bash
gh workflow run warm-cache.yml
```

It uses the `ci-cache` environment, which allows only `master`. Add
`UNITY_EMAIL`, `UNITY_PASSWORD`, and `UNITY_LICENSE` (or
`UNITY_SERIAL`) there. Keep store and signing secrets on `prod`.
Until those secrets exist, the warm-up skips with a warning.

```bash
gh secret set UNITY_EMAIL --env ci-cache
gh secret set UNITY_PASSWORD --env ci-cache
gh secret set UNITY_LICENSE --env ci-cache < Unity_lic.ulf
```

Let the warm-up finish before pushing a tag. A warm tag run logs
`Cache restored`. Android stays out of the warm-up because
`ReleaseBuild` requires the signing keystore for Android builds.

## Secrets

Store release credentials as secrets on the `prod` environment.

### Unity

| Secret | Value |
| --- | --- |
| `UNITY_EMAIL` | Unity account email |
| `UNITY_PASSWORD` | Unity account password |
| `UNITY_LICENSE` | Contents of `Unity_lic.ulf` for a Personal license |
| `UNITY_SERIAL` | Serial for a Plus or Pro license |

Set `UNITY_LICENSE` or `UNITY_SERIAL`, matching the license type.
GameCI activation docs:
https://game.ci/docs/github/activation/

### itch.io

| Secret | Value |
| --- | --- |
| `BUTLER_API_KEY` | itch.io API key from `butler login` |

Docs: https://itch.io/docs/butler/login.html

### Google Play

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

### App Store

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

The provisioning profile must be an App Store profile for
`com.wixsite.edgarsanmartinjr.CometCar`. CI applies it only to the
main app target. The uploaded iOS build appears on that
existing App Store Connect app for TestFlight and review. Submitting
the version for App Review stays a manual step.
