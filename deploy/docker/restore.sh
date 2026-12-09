#!/bin/sh
# Restore only into a NEW/EMPTY target deployment. Never drop an existing DB.
set -eu
root=$(CDPATH= cd -- "$(dirname -- "$0")/../.." && pwd)
cd "$root"
backup=${1:?Usage: sh deploy/docker/restore.sh /absolute/backup-directory}
case "$backup" in /*) ;; *) echo 'Use an absolute backup path.' >&2; exit 1;; esac
if [ -e "$backup/INCOMPLETE" ]; then echo 'Backup is incomplete.' >&2; exit 1; fi
for file in portal.dump keys.tar.gz SHA256SUMS; do test -s "$backup/$file" || { echo 'Backup file missing or empty.' >&2; exit 1; }; done
(cd "$backup" && sha256sum --check --status SHA256SUMS)
if [ -n "$(docker compose ps --status running --quiet web)" ]; then echo 'Stop web before restore.' >&2; exit 1; fi
tables=$(docker compose exec -T db psql -U postgres -d portal -Atc "SELECT count(*) FROM pg_tables WHERE schemaname NOT IN ('pg_catalog','information_schema')")
if [ "$tables" != 0 ]; then echo 'Target database is not empty; refusing to overwrite.' >&2; exit 1; fi
key=$(docker compose run --rm --no-deps -T --entrypoint sh web -c 'find /var/lib/csmu/keys -mindepth 1 -print -quit')
if [ -n "$key" ]; then echo 'Target key volume is not empty; refusing to overwrite.' >&2; exit 1; fi
# Use only a trusted backup. The restored database remains owned by portal.
docker compose exec -T db pg_restore -U postgres -d portal --role=portal --no-owner --no-acl --exit-on-error --single-transaction < "$backup/portal.dump"
docker compose run --rm --no-deps -T --entrypoint tar web -C /var/lib/csmu/keys --no-same-owner --no-same-permissions --keep-old-files -xzf - < "$backup/keys.tar.gz"
echo 'Restored. Run the matching image migration check before starting web.'
