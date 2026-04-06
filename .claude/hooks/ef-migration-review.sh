#!/bin/bash
# EF Migration review trigger - PostToolUse Hook
# Alerts when `dotnet ef migrations add` was just executed
# Suggests running verify-ef-migration skill
#
# Hook trigger: PostToolUse, matcher: Bash
# Exit codes: 0 = always (non-blocking)

INPUT=$(cat)

CMD=$(echo "$INPUT" | python3 -c "
import sys, json
print(json.load(sys.stdin).get('tool_input', {}).get('command', ''))
" 2>/dev/null)

# Match dotnet ef migrations add
if [[ ! "$CMD" =~ dotnet[[:space:]]+ef[[:space:]]+migrations[[:space:]]+add ]]; then
    exit 0
fi

# Inject context to remind Claude to verify the migration
cat <<'EOF'
{
  "hookSpecificOutput": {
    "hookEventName": "PostToolUse",
    "additionalContext": "EF Migration was just created. REQUIRED CHECKS per .claude/rules/database-supabase.md: (1) Generated SQL uses 'text' not 'varchar(n)'; (2) snake_case naming applied; (3) RLS enabled on new tables; (4) Audit columns (created_at/updated_at/created_by/updated_by) present; (5) New tables have audit_trigger applied. Consider invoking the 'verify-ef-migration' skill to validate."
  }
}
EOF

exit 0
