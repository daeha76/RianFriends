#!/bin/bash
# dotnet test pre-commit reminder - PreToolUse Hook
# Reminds to run dotnet test before git commit (non-blocking)
#
# Hook trigger: PreToolUse, matcher: Bash
# Exit codes: 0 = always (non-blocking reminder)

INPUT=$(cat)

CMD=$(echo "$INPUT" | python3 -c "
import sys, json
print(json.load(sys.stdin).get('tool_input', {}).get('command', ''))
" 2>/dev/null)

# Only react to git commit
if [[ ! "$CMD" =~ git[[:space:]]+commit ]]; then
    exit 0
fi

# Skip if --amend (allow amends without reminder loop)
if [[ "$CMD" =~ --amend ]]; then
    exit 0
fi

# Check if any .cs files staged
STAGED_CS=$(git diff --cached --name-only 2>/dev/null | grep -E '\.cs$' | head -5)
if [[ -z "$STAGED_CS" ]]; then
    exit 0
fi

# Output JSON to inject context (non-blocking reminder)
cat <<EOF
{
  "hookSpecificOutput": {
    "hookEventName": "PreToolUse",
    "additionalContext": "REMINDER: .cs files are being committed. Per .claude/rules/golden-principles.md (Evidence-Based Completion), confirm 'dotnet test' was run and passed before this commit. Staged .cs files: $(echo "$STAGED_CS" | tr '\n' ' ')"
  }
}
EOF

exit 0
