#!/usr/bin/env bash
# Installs the packed templates into a scratch hive, creates a project from each one and builds it.
# usage: test-templates.sh <folder with DualBrain.Templates.*.nupkg> [extra NuGet source]
set -euo pipefail
packages="$(cd "$1" && { pwd -W 2>/dev/null || pwd; })"
extra_source="${2:-}"
work="$(mktemp -d)"
work="$(cd "$work" && { pwd -W 2>/dev/null || pwd; })"
trap 'rm -rf "$work"' EXIT
hive="$work/hive"

package="$(ls "$packages"/DualBrain.Templates.*.nupkg | head -n 1)"
dotnet new install "$package" --debug:custom-hive "$hive"

for template in qb-text qb-graphics; do
  for lang in VB "Visual Basic"; do
    echo "=== $template ($lang)"
    out="$work/$template-${lang// /}"
    dotnet new "$template" --language "$lang" -n "Test_${template//-/_}" -o "$out" --debug:custom-hive "$hive"
    if [ -n "$extra_source" ]; then
      dotnet build "$out" -p:RestoreAdditionalProjectSources="$extra_source"
    else
      dotnet build "$out"
    fi
  done
done
echo "All templates built."
