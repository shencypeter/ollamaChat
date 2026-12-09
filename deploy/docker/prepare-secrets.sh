#!/bin/sh
# Generates NEW local deployment secrets; never overwrites an existing directory.
set -eu
umask 077
root=$(CDPATH= cd -- "$(dirname -- "$0")/../.." && pwd)
target=${1:-"$root/deploy/secrets"}
command -v openssl >/dev/null 2>&1 || { echo 'openssl is required' >&2; exit 1; }
if [ -e "$target" ]; then echo 'Secret directory already exists; refusing to overwrite.' >&2; exit 1; fi
mkdir -m 700 "$target"
admin_password=$(openssl rand -hex 32)
portal_password=$(openssl rand -hex 32)
bootstrap_token=$(openssl rand -hex 32)
printf '%s' "$admin_password" > "$target/postgres_admin_password"
printf '%s' "$portal_password" > "$target/portal_db_password"
printf 'Host=db;Port=5432;Database=portal;Username=portal;Password=%s;Timeout=5;Command Timeout=30' "$portal_password" > "$target/portal_connection"
printf '%s' "$bootstrap_token" > "$target/portal_bootstrap_token"
# Compose file secrets preserve host mode. Parent directory stays owner-only;
# read-only files must be readable by the unprivileged app UID inside container.
chmod 444 "$target/postgres_admin_password" "$target/portal_db_password" "$target/portal_connection" "$target/portal_bootstrap_token"
unset admin_password portal_password bootstrap_token
echo 'Created four secret files in the protected directory. No values printed.'
