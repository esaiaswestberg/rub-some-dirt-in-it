#!/bin/bash
# Compiles the mod and copies only the files players need into dist/RubSomeDirtInIt.
set -euo pipefail
cd "$(dirname "$0")"
out=dist/RubSomeDirtInIt

# RimWorld writes the Workshop ID into the uploaded copy. Keep it in the repo,
# or the next upload would create a second Workshop item.
if [ -f "$out/About/PublishedFileId.txt" ]; then
  cp "$out/About/PublishedFileId.txt" About/
fi

dotnet build Source -c Release

mkdir -p "$out"
for dir in About Languages 1.7; do
  rsync -a --delete --exclude .DS_Store "$dir/" "$out/$dir/"
done
cp LICENSE "$out/"
echo "Packaged into $out"
