#!/usr/bin/env bash
# Regenerates assets + scene and exports the iPhone Xcode project to Build/iOS (built and signed on a cloud Mac).
set -euo pipefail
cd -- "$(dirname -- "${BASH_SOURCE[0]}")"
mkdir -p Logs
UNITY="${UNITY:-$HOME/Unity/Hub/Editor/6000.6.3f1/Editor/Unity}"
exec "$UNITY" -batchmode -nographics -buildTarget iOS -projectPath "$PWD" -executeMethod Kingsfall.EditorTools.KingsfallBuilder.GenerateAndBuildIOS -quit -logFile "$PWD/Logs/build-ios.log"
