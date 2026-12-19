#!/usr/bin/env bash
# CI guard: build Exercise mode, then require the chapter suites to fail.
# A green Exercise run means a stub was replaced and main would teach the answer.
set -euo pipefail
cd "$(dirname "$0")/.."
shopt -s nullglob
projects=(chapters/*/tests/*.csproj capstone/tests/*.csproj)
if [ ${#projects[@]} -eq 0 ]; then
  echo "No chapter test projects to check."
  exit 0
fi

for proj in "${projects[@]}"; do
  echo "Building ${proj} (CourseMode=Exercise)"
  dotnet build "$proj" --configuration Release -p:CourseMode=Exercise --nologo
  set +e
  dotnet test --project "$proj" --configuration Release --no-build -p:CourseMode=Exercise --nologo
  code=$?
  set -e
  if [ "$code" -eq 0 ]; then
    echo "Expected ${proj} to fail against the committed stubs, but it passed."
    exit 1
  fi
  echo "Exercise mode failed as expected for ${proj} (exit ${code})."
done
