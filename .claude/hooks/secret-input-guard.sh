#!/bin/bash
# Secret input guard - PreToolUse Hook
# Blocks writing high-confidence secret patterns into source/config files
# Enforces: golden-principles.md (Secret 환경 변수화), security-dotnet.md
#
# Hook trigger: PreToolUse, matcher: Write|Edit
# Exit codes: 0 = allow, 2 = block

INPUT=$(cat)

PARSED=$(echo "$INPUT" | python3 -c "
import sys, json
data = json.load(sys.stdin)
ti = data.get('tool_input', {})
fp = ti.get('file_path', '')
content = ti.get('content', ti.get('new_string', ''))
print(fp)
print('---SEP---')
print(content)
" 2>/dev/null)

FILE_PATH=$(echo "$PARSED" | sed -n '1p')
CONTENT=$(echo "$PARSED" | sed -n '/---SEP---/,$p' | tail -n +2)

# Skip non-source files (binaries, locks, etc.)
case "$FILE_PATH" in
    *.lock|*.png|*.jpg|*.jpeg|*.gif|*.ico|*.pdf|*.zip|*.tar|*.gz)
        exit 0 ;;
esac

# Skip user-secrets / .env / .gitignore'd test fixture files
case "$FILE_PATH" in
    *secrets.json|*.env|*.env.*|*appsettings.Development.json|*appsettings.Local.json)
        exit 0 ;;
esac

# Whitelist: docs/rules can mention patterns as examples
case "$FILE_PATH" in
    *.md|*/rules/*|*/docs/*|*/.claude/*)
        exit 0 ;;
esac

block() {
    echo "BLOCKED: Likely secret detected in $FILE_PATH" >&2
    echo "Reason: $1" >&2
    echo "Use User Secrets / Azure Key Vault. See .claude/rules/security-dotnet.md" >&2
    exit 2
}

# AWS Access Key ID
if echo "$CONTENT" | grep -qE '\bAKIA[0-9A-Z]{16}\b'; then
    block "AWS Access Key ID pattern"
fi

# AWS Secret Access Key (40 base64 chars after key=)
if echo "$CONTENT" | grep -qE 'aws_secret_access_key[[:space:]]*=[[:space:]]*[A-Za-z0-9/+=]{40}'; then
    block "AWS Secret Access Key"
fi

# Generic JWT (header.payload.sig with 3 base64 segments, total > 100 chars)
if echo "$CONTENT" | grep -qE '\beyJ[A-Za-z0-9_-]{10,}\.[A-Za-z0-9_-]{10,}\.[A-Za-z0-9_-]{10,}\b'; then
    block "JWT token literal"
fi

# Anthropic API key
if echo "$CONTENT" | grep -qE '\bsk-ant-[A-Za-z0-9_-]{20,}'; then
    block "Anthropic API key"
fi

# OpenAI API key
if echo "$CONTENT" | grep -qE '\bsk-[A-Za-z0-9]{40,}\b'; then
    block "OpenAI API key"
fi

# GitHub token
if echo "$CONTENT" | grep -qE '\b(ghp|gho|ghu|ghs|ghr)_[A-Za-z0-9]{30,}\b'; then
    block "GitHub token"
fi

# Postgres connection string with inline password
if echo "$CONTENT" | grep -qiE 'postgres(ql)?://[^:[:space:]]+:[^@[:space:]]+@'; then
    block "Postgres connection string with inline password"
fi

# Supabase service role key (long JWT-like service key — already covered by JWT rule, skip)

# RSA / EC private key block
if echo "$CONTENT" | grep -qE -- '-----BEGIN (RSA |EC |OPENSSH |)PRIVATE KEY-----'; then
    block "Private key block"
fi

# appsettings.json: Password=... or "Password": "...non-empty..."
if [[ "$FILE_PATH" =~ appsettings.*\.json$ ]]; then
    if echo "$CONTENT" | grep -qE '"(Password|ApiKey|ServiceKey|ConnectionString)"[[:space:]]*:[[:space:]]*"[^"$][^"]+"'; then
        # Allow placeholders like "" or "${...}" or "<set-via-keyvault>"
        if ! echo "$CONTENT" | grep -qE '"(Password|ApiKey|ServiceKey|ConnectionString)"[[:space:]]*:[[:space:]]*"(\$\{|<|TODO|REPLACE|null)'; then
            block "Hardcoded credential in appsettings.json"
        fi
    fi
fi

exit 0
