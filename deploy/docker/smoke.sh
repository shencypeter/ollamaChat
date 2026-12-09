#!/bin/sh
# Disposable Linux-only synthetic drill. Never uses the deployment project's volumes.
set -eu
[ "$(uname -s)" = Linux ] || { echo 'Run this Docker drill on Linux.' >&2; exit 1; }
root=$(CDPATH= cd -- "$(dirname -- "$0")/../.." && pwd)
cd "$root"
mkdir -p .codex-build
scratch=$(mktemp -d "$root/.codex-build/docker-smoke.XXXXXX")
export COMPOSE_PROJECT_NAME="csmu-docker-smoke-$(date +%s)-$$"
export APP_IMAGE="csmu-elearning:smoke-$(date +%s)-$$"
export POSTGRES_IMAGE=postgres:18-bookworm
export APP_BIND_ADDRESS=127.0.0.1 APP_PORT=${DOCKER_SMOKE_PORT:-18080}
export ALLOWED_HOSTS='localhost;127.0.0.1' TRUSTED_PROXY_IP=127.0.0.1
export OLLAMA_BASE_URL=http://127.0.0.1:9 OLLAMA_PROFILE=qwen25-omni
export POSTGRES_ADMIN_PASSWORD_FILE="$scratch/secrets/postgres_admin_password"
export PORTAL_DB_PASSWORD_FILE="$scratch/secrets/portal_db_password"
export PORTAL_CONNECTION_FILE="$scratch/secrets/portal_connection"
export PORTAL_BOOTSTRAP_TOKEN_FILE="$scratch/secrets/portal_bootstrap_token"
# Ignore operator-specific override files/COMPOSE_FILE; use only this checked-in base.
export COMPOSE_FILE="$root/compose.yaml"
cleanup() {
  case "$COMPOSE_PROJECT_NAME" in csmu-docker-smoke-*) docker compose down --volumes --remove-orphans >/dev/null 2>&1 || true;; esac
  case "$scratch" in "$root"/.codex-build/docker-smoke.*) rm -rf -- "$scratch";; esac
}
trap cleanup EXIT HUP INT TERM
sh deploy/docker/prepare-secrets.sh "$scratch/secrets"
docker compose config --quiet
docker compose -f compose.yaml -f compose.external-db.yaml config --quiet
docker build --target context-audit --output "type=local,dest=$scratch/context-export" .
python3 - "$scratch/context-export/context" <<'PY'
import sys
from pathlib import Path
root=Path(sys.argv[1])
for path in root.rglob('*'):
    name=path.name.lower()
    assert not (name=='appsettings.local.json' or name.startswith('.env') or name.endswith(('.pfx','.pem','.key','.dump','.log'))), 'Forbidden build context file'
    assert not any(p in {'.git','.ai','.codex-build','app_data','secrets','node_modules'} for p in [x.lower() for x in path.relative_to(root).parts]), 'Forbidden context directory'
assert (root/'Program.cs').is_file()
print('Actual Docker build context excludes local secrets, data and developer artifacts.')
PY
docker compose build web
docker compose up -d --wait --wait-timeout 120 db
docker compose run --rm --no-deps migrate
docker compose run --rm --no-deps migrate
docker compose up -d --wait --wait-timeout 120 web
curl --fail --silent "http://127.0.0.1:$APP_PORT/health/live" | grep -qx live
curl --fail --silent "http://127.0.0.1:$APP_PORT/health/ready" | grep -qx ready
[ "$(docker compose exec -T web id -u)" = 1654 ]
docker compose exec -T web sh -c 'test ! -e /app/appsettings.Local.json && test ! -e /app/.git && test ! -e /app/ClientApp/node_modules'
docker compose exec -T web cat /app/wwwroot/portal/index.html > "$scratch/index.html"
python3 - "$scratch/index.html" <<'PY'
import re, subprocess, sys
from pathlib import Path, PurePosixPath
scripts=re.findall(r'<script\b[^>]*\bsrc="([^"]+)"',Path(sys.argv[1]).read_text())
assert scripts, 'Published SPA must reference a JavaScript bundle'
for script in scripts:
    assert script.startswith('/portal/assets/') and '..' not in PurePosixPath(script).parts, 'Unexpected SPA asset path'
    subprocess.run(['docker','compose','exec','-T','web','test','-s','/app/wwwroot'+script],check=True)
print('Published SPA index and referenced JavaScript bundles exist.')
PY
# Create actual protected CSRF state so a real Data Protection key must exist.
csrf_status=$(docker compose exec -T web curl --fail --silent --output /dev/null --write-out '%{http_code}' -H 'X-Forwarded-For: 127.0.0.1' -H 'X-Forwarded-Proto: https' http://127.0.0.1:8080/api/auth/csrf)
[ "$csrf_status" = 200 ]
before_keys=$(docker compose exec -T web sh -c 'cd /var/lib/csmu/keys && sha256sum *.xml')
[ -n "$before_keys" ]
python3 deploy/docker/check-learning-export.py "$scratch"
# Stop DB to prove readiness changes while the Web process remains live.
docker compose stop db
curl --fail --silent "http://127.0.0.1:$APP_PORT/health/live" | grep -qx live
[ "$(curl --silent --output /dev/null --write-out '%{http_code}' "http://127.0.0.1:$APP_PORT/health/ready")" = 503 ]
docker compose up -d --wait --wait-timeout 120 db
# Synthetic attachment content verifies bytea survives the dump/restore cycle.
docker compose exec -T db psql -U postgres -d portal --set ON_ERROR_STOP=1 <<'SQL'
SET ROLE portal;
CREATE TABLE docker_smoke_fixture(id int PRIMARY KEY,payload bytea NOT NULL);
INSERT INTO docker_smoke_fixture VALUES(1,decode('63736d752d73796e746865746963','hex'));
SQL
docker compose stop web
sh deploy/docker/backup.sh "$scratch/backup"
# Only this script's uniquely named synthetic stack is removed.
docker compose down --volumes --remove-orphans
docker compose up -d --wait --wait-timeout 120 db
sh deploy/docker/restore.sh "$scratch/backup"
[ "$(docker compose exec -T db psql -U postgres -d portal -Atc "SELECT encode(payload,'hex') FROM docker_smoke_fixture WHERE id=1")" = 63736d752d73796e746865746963 ]
docker compose run --rm --no-deps migrate
docker compose up -d --wait --wait-timeout 120 web
curl --fail --silent "http://127.0.0.1:$APP_PORT/health/ready" | grep -qx ready
after_keys=$(docker compose exec -T web sh -c 'cd /var/lib/csmu/keys && sha256sum *.xml')
[ "$before_keys" = "$after_keys" ]
echo 'Synthetic Docker build, migration, health and backup/restore drill passed. No LLM calls.'
