#!/usr/bin/env bash
# Pack solution/src and import it into the environment pac is currently authenticated to.
# Target environment must already have Microsoft Cloud for Healthcare installed (dependency).
# Usage: ./scripts/import.sh            -> unmanaged (dev)
#        ./scripts/import.sh managed    -> managed
set -euo pipefail
SOLUTION="MediAssist"
TYPE="${1:-unmanaged}"
cd "$(dirname "$0")/.."
mkdir -p out
if [ "$TYPE" = "managed" ]; then
  pac solution pack --zipfile "out/${SOLUTION}_managed.zip" --folder solution/src --packagetype Managed
  pac solution import --path "out/${SOLUTION}_managed.zip" --publish-changes
else
  pac solution pack --zipfile "out/$SOLUTION.zip" --folder solution/src --packagetype Unmanaged
  pac solution import --path "out/$SOLUTION.zip" --publish-changes
fi
