#!/usr/bin/env bash
# Repository health check: the same chapter tests, compiled against solutions/.
set -euo pipefail
cd "$(dirname "$0")/.."
dotnet test --solution DotNetMastery.slnx --configuration Release -p:CourseMode=Solution --nologo "$@"
