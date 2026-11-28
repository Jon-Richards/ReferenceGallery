#!/bin/bash
set -e

limit=200
sourceRoot="$(dirname "$0")/src"
failures=()

# Find all .cs files, exclude obj/bin/Migrations
while IFS= read -r file; do
    if [[ ! "$file" =~ /(obj|bin|Migrations)/ ]]; then
        lineCount=$(wc -l < "$file")
        if [ "$lineCount" -gt "$limit" ]; then
            failures+=("$file:$lineCount")
        fi
    fi
done < <(find "$sourceRoot" -type f -name "*.cs")

if [ "${#failures[@]}" -gt 0 ]; then
    echo "C# source files exceed $limit lines:"
    printf '%s\n' "${failures[@]}"
    exit 1
fi
