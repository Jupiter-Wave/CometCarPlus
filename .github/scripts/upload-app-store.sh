#!/usr/bin/env bash
# Archives the Unity Xcode project, exports an App Store IPA, and
# uploads it to App Store Connect with an API key.
set -euo pipefail

SETTINGS="${GITHUB_WORKSPACE}/ProjectSettings/ProjectSettings.asset"
BUILD_DIR="${GITHUB_WORKSPACE}/build/iOS"
PROFILE_PATH="${RUNNER_TEMP}/cometcar.mobileprovision"
ARCHIVE_PATH="${RUNNER_TEMP}/CometCar.xcarchive"
EXPORT_DIR="${RUNNER_TEMP}/ipa"
KEY_DIR="${HOME}/.appstoreconnect/private_keys"
KEY_PATH="${KEY_DIR}/AuthKey_${APP_STORE_CONNECT_API_KEY_ID}.p8"

# read_player_settings loads the iOS bundle ID and Apple team ID
# from Unity Player Settings.
read_player_settings() {
  TEAM_ID="$(awk '/^  appleDeveloperTeamID:/ { print $2; exit }' \
    "${SETTINGS}")"
  BUNDLE_ID="$(awk '
    /^  applicationIdentifier:/ { in_ids=1; next }
    in_ids && /^    iPhone:/ { print $2; exit }
    in_ids && /^  [^ ]/ { exit }
  ' "${SETTINGS}")"
  if [ -z "${TEAM_ID}" ] || [ -z "${BUNDLE_ID}" ]; then
    echo "Player Settings are missing appleDeveloperTeamID or iPhone ID"
    exit 1
  fi
}

# decode_profile writes the provisioning profile and prints UUID and name.
decode_profile() {
  printf '%s' "${IOS_PROVISIONING_PROFILE_BASE64}" | base64 -D \
    > "${PROFILE_PATH}"
  PROFILE_PLIST="${RUNNER_TEMP}/profile.plist"
  security cms -D -i "${PROFILE_PATH}" > "${PROFILE_PLIST}"
  PROFILE_UUID="$(/usr/libexec/PlistBuddy -c 'Print UUID' "${PROFILE_PLIST}")"
  PROFILE_NAME="$(/usr/libexec/PlistBuddy -c 'Print Name' "${PROFILE_PLIST}")"
  mkdir -p "${HOME}/Library/MobileDevice/Provisioning Profiles"
  cp "${PROFILE_PATH}" \
    "${HOME}/Library/MobileDevice/Provisioning Profiles/${PROFILE_UUID}.mobileprovision"
}

# write_export_options writes a manual App Store export plist.
write_export_options() {
  EXPORT_PLIST="${RUNNER_TEMP}/ExportOptions.plist"
  cat > "${EXPORT_PLIST}" <<EOF
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN"
  "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>method</key>
  <string>app-store</string>
  <key>teamID</key>
  <string>${TEAM_ID}</string>
  <key>signingStyle</key>
  <string>manual</string>
  <key>provisioningProfiles</key>
  <dict>
    <key>${BUNDLE_ID}</key>
    <string>${PROFILE_NAME}</string>
  </dict>
</dict>
</plist>
EOF
}

# find_xcode_project prints the Unity-iPhone project path.
find_xcode_project() {
  local project
  project="$(find "${BUILD_DIR}" -name 'Unity-iPhone.xcodeproj' -print -quit)"
  if [ -z "${project}" ]; then
    echo "Unity-iPhone.xcodeproj was not found under ${BUILD_DIR}"
    exit 1
  fi
  echo "${project}"
}

# configure_signing switches the main app target to the distribution
# certificate. Unity already sets manual signing and the team, and
# only that target defines PROVISIONING_PROFILE_APP.
configure_signing() {
  local pbxproj="${PROJECT_PATH}/project.pbxproj"
  if ! grep -q 'PROVISIONING_PROFILE_APP =' "${pbxproj}"; then
    echo "PROVISIONING_PROFILE_APP is missing from ${pbxproj}"
    exit 1
  fi
  perl -0pi -e 's{buildSettings = \{.*?\n\t*\};}{
    my $block = $&;
    if ($block =~ /PROVISIONING_PROFILE_APP =/) {
      $block =~ s/= "iPhone Developer";/= "Apple Distribution";/g;
    }
    $block
  }gse' "${pbxproj}"
}

read_player_settings
decode_profile
write_export_options
PROJECT_PATH="$(find_xcode_project)"
configure_signing

# CocoaPods wraps the project in a workspace that must be built instead.
XCODE_TARGET=(-project "${PROJECT_PATH}")
WORKSPACE_PATH="${PROJECT_PATH%.xcodeproj}.xcworkspace"
if [ -d "${WORKSPACE_PATH}" ]; then
  XCODE_TARGET=(-workspace "${WORKSPACE_PATH}")
fi

# Only the main app target reads PROVISIONING_PROFILE_APP, so the
# framework and Swift package targets get no provisioning profile.
xcodebuild \
  "${XCODE_TARGET[@]}" \
  -scheme Unity-iPhone \
  -configuration Release \
  -archivePath "${ARCHIVE_PATH}" \
  archive \
  PROVISIONING_PROFILE_APP="${PROFILE_UUID}"

xcodebuild \
  -exportArchive \
  -archivePath "${ARCHIVE_PATH}" \
  -exportPath "${EXPORT_DIR}" \
  -exportOptionsPlist "${EXPORT_PLIST}"

IPA_PATH="$(find "${EXPORT_DIR}" -name '*.ipa' -print -quit)"
if [ -z "${IPA_PATH}" ]; then
  echo "Exported IPA was not found in ${EXPORT_DIR}"
  exit 1
fi

mkdir -p "${KEY_DIR}"
printf '%s\n' "${APP_STORE_CONNECT_API_KEY_CONTENT}" > "${KEY_PATH}"
chmod 600 "${KEY_PATH}"

xcrun altool --upload-app \
  --type ios \
  --file "${IPA_PATH}" \
  --apiKey "${APP_STORE_CONNECT_API_KEY_ID}" \
  --apiIssuer "${APP_STORE_CONNECT_ISSUER_ID}"
