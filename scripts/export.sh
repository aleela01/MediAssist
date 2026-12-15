#!/usr/bin/env bash
# Export the MediAssist solution from Dataverse and unpack it into solution/src for source control.
# Usage: ./scripts/export.sh   (requires: pac auth to the dev environment)
set -euo pipefail
SOLUTION="MediAssist"
cd "$(dirname "$0")/.."
mkdir -p out
# Publish only when forms/views changed (slow on Cloud for Healthcare envs): ./scripts/export.sh --publish
[ "${1:-}" = "--publish" ] && pac solution publish
pac solution export --name "$SOLUTION" --path "out/$SOLUTION.zip" --overwrite
pac solution export --name "$SOLUTION" --path "out/${SOLUTION}_managed.zip" --managed --overwrite
pac solution unpack --zipfile "out/$SOLUTION.zip" --folder solution/src --packagetype Both --allowDelete true --allowWrite true
echo "Done. Review changes with: git status"
