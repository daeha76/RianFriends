#!/bin/bash
# Console.WriteLine block - PreToolUse Hook
# Blocks Console.WriteLine / Debug.WriteLine in .cs files
# Enforces: coding-style-dotnet.md (Serilog ILogger<T> only)
#
# Hook trigger: PreToolUse, matcher: Write|Edit
# Exit codes: 0 = allow, 2 = block

INPUT=$(cat)

PARSED=$(echo "$INPUT" | python3 -c "
import sys, json
data = json.load(sys.stdin)
ti = data.get('tool_input', {})
fp = ti.get('file_path', '')
# Write uses 'content', Edit uses 'new_string'
content = ti.get('content', ti.get('new_string', ''))
print(fp)
print('---SEP---')
print(content)
" 2>/dev/null)

FILE_PATH=$(echo "$PARSED" | sed -n '1p')
CONTENT=$(echo "$PARSED" | sed -n '/---SEP---/,$p' | tail -n +2)

# Only enforce on .cs files
if [[ ! "$FILE_PATH" =~ \.cs$ ]]; then
    exit 0
fi

# Allow in test projects (sometimes needed for diagnostics)
if [[ "$FILE_PATH" =~ \.Tests/ || "$FILE_PATH" =~ /tests/ ]]; then
    exit 0
fi

# Allow in Program.cs only for explicit framework setup lines? No — be strict.
# Check for forbidden patterns
if echo "$CONTENT" | grep -qE '\bConsole\.(WriteLine|Write|Error)\b'; then
    echo "BLOCKED: Console.WriteLine/Write detected in $FILE_PATH" >&2
    echo "Use ILogger<T> Structured Logging instead." >&2
    echo "See .claude/rules/coding-style-dotnet.md" >&2
    exit 2
fi

if echo "$CONTENT" | grep -qE '\bDebug\.(WriteLine|Write|Print)\b'; then
    echo "BLOCKED: Debug.WriteLine detected in $FILE_PATH" >&2
    echo "Use ILogger<T> Structured Logging instead." >&2
    echo "See .claude/rules/coding-style-dotnet.md" >&2
    exit 2
fi

exit 0
