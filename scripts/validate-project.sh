#!/usr/bin/env bash
set -euo pipefail

fail() { echo "::error::$1"; exit 1; }

required=(
  ProjectSettings/ProjectVersion.txt
  ProjectSettings/ProjectSettings.asset
  ProjectSettings/EditorBuildSettings.asset
  Packages/manifest.json
  Assets/Scenes/Game.unity
  Assets/Scenes/Game.unity.meta
  Assets/Scripts/SkyDodgeGame.cs
  Assets/Scripts/GameBootstrap.cs
  Assets/Scripts/GameHud.cs
  Assets/Scripts/ProceduralArt.cs
  Assets/Scripts/SoundFx.cs
  Assets/SkyDodge/Framework/GameTuning.cs
  Assets/SkyDodge/Framework/GameTuning.cs.meta
  Assets/Resources/GameTuning.asset
  Assets/Resources/GameTuning.asset.meta
  Assets/Resources/Art/ship.png
  Assets/Resources/Art/meteor.png
  Assets/Resources/Art/gem.png
  Assets/Resources/Art/star.png
  Assets/Resources/Art/block.png
  Assets/Resources/Art/background.png
  Assets/Editor/BuildScript.cs
)

for file in "${required[@]}"; do
  [ -f "$file" ] || fail "missing $file"
done

python3 - <<'PY'
import json, sys
with open('Packages/manifest.json') as f:
    data = json.load(f)
assert 'dependencies' in data, 'manifest.json has no dependencies'
assert 'com.unity.ugui' in data['dependencies'], 'uGUI package missing'
print('manifest.json: OK')
PY

head -2 Assets/Scenes/Game.unity | grep -q '%YAML 1.1' || fail 'scene is not valid YAML'
grep -q 'Assets/Scenes/Game.unity' ProjectSettings/EditorBuildSettings.asset || fail 'scene is not in build settings'
grep -q 'SkyDodgeGame' Assets/Scripts/GameBootstrap.cs || fail 'bootstrap does not start the game'

scripts=$(find Assets/Scripts Assets/Editor Assets/SkyDodge -name '*.cs' | wc -l | tr -d ' ')
metas=$(find Assets/Scripts Assets/Editor Assets/SkyDodge -name '*.cs.meta' | wc -l | tr -d ' ')
[ "$scripts" = "$metas" ] || fail "C# scripts ($scripts) and meta files ($metas) do not match"

echo "Unity project validated: $scripts C# scripts, scene registered, packages present."
