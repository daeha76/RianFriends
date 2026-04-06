#!/bin/bash
# dotnet format - PostToolUse Hook
# Runs `dotnet format` on .cs files after Edit/Write
#
# Hook trigger: PostToolUse, matcher: Edit|Write
# Exit codes: 0 = always (non-blocking)

INPUT=$(cat)

FILE_PATH=$(echo "$INPUT" | python3 -c "
import sys, json
data = json.load(sys.stdin)
ti = data.get('tool_input', {})
print(ti.get('file_path', ''))
" 2>/dev/null)

# Only act on .cs files
if [[ ! "$FILE_PATH" =~ \.cs$ ]]; then
    exit 0
fi

# Skip if file no longer exists
if [[ ! -f "$FILE_PATH" ]]; then
    exit 0
fi

# Skip if dotnet is unavailable
if ! command -v dotnet >/dev/null 2>&1; then
    exit 0
fi

# Find nearest .csproj walking upward
DIR=$(dirname "$FILE_PATH")
PROJECT=""
while [[ "$DIR" != "/" && "$DIR" != "." ]]; do
    PROJECT=$(find "$DIR" -maxdepth 1 -name "*.csproj" -print -quit 2>/dev/null)
    if [[ -n "$PROJECT" ]]; then
        break
    fi
    DIR=$(dirname "$DIR")
done

if [[ -z "$PROJECT" ]]; then
    exit 0
fi

# Run format only on the touched file (fast)
dotnet format "$PROJECT" --include "$FILE_PATH" --no-restore --verbosity quiet >/dev/null 2>&1 || true

exit 0
