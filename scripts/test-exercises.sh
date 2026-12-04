#!/usr/bin/env bash
# Learner check. Exits non-zero until the exercises you are working on pass.
# The committed stubs are supposed to fail; that is not a broken repository.
set -euo pipefail
cd "$(dirname "$0")/.."
dotnet test --solution DotNetMastery.slnx --configuration Release -p:CourseMode=Exercise --nologo "$@"
