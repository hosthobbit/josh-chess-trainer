#!/usr/bin/env bash
# Regenerates assets + scene and builds the signed Google Play bundle: Build/Android/JoshsChessTrainer.aab
# (IL2CPP, ARM64, target API 36). Batch mode with -nographics: never touches the GPU.
# Signing: the upload key in ~/.config/josh-chess-secrets (android-upload.env, 0600). Never commit it.
# Each Play upload needs a higher versionCode: ANDROID_VERSION_CODE=2 ./build-android.sh
set -euo pipefail
cd -- "$(dirname -- "${BASH_SOURCE[0]}")"
mkdir -p Logs Build/Android
UNITY="${UNITY:-$HOME/Unity/Hub/Editor/6000.6.3f1/Editor/Unity}"
SECRETS="${JOSH_CHESS_SECRETS:-$HOME/.config/josh-chess-secrets/android-upload.env}"
[[ -f "$SECRETS" ]] || { echo "Missing $SECRETS (upload key settings)" >&2; exit 1; }
[[ -d "$(dirname "$UNITY")/Data/PlaybackEngines/AndroidPlayer" ]] || { echo "Unity Android Build Support is not installed" >&2; exit 1; }
set -a; source "$SECRETS"; set +a
export ANDROID_VERSION_CODE="${ANDROID_VERSION_CODE:-1}"
rc=0
"$UNITY" -batchmode -nographics -buildTarget Android -projectPath "$PWD" \
  -executeMethod Kingsfall.EditorTools.KingsfallBuilder.GenerateAndBuildAndroid -quit -logFile "$PWD/Logs/build-android.log" || rc=$?
# Unity writes the signing passwords into its generated Gradle project and may echo them in the log: scrub them
scrub() { grep -rlF --null -e "$ANDROID_KEYSTORE_PASS" -e "$ANDROID_KEY_PASS" "$@" 2>/dev/null | xargs -0 -r sed -i -e "s|$ANDROID_KEYSTORE_PASS|REDACTED|g" -e "s|$ANDROID_KEY_PASS|REDACTED|g" || true; }
scrub Library/Bee Logs Temp .utmp build
grep -E "KINGSFALL_|error CS|Exception|BUILD FAILED|FAILURE" Logs/build-android.log | grep -v "^UnityEngine" | head -20 || true
[[ $rc -eq 0 && -f Build/Android/JoshsChessTrainer.aab ]] || { echo "Android build failed (rc=$rc), see Logs/build-android.log" >&2; exit 1; }
ls -l Build/Android/JoshsChessTrainer.aab
