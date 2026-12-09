#!/bin/sh
# Run from the repository with the intended .env / COMPOSE_PROJECT_NAME.
set -eu
umask 077
root=$(CDPATH= cd -- "$(dirname -- "$0")/../.." && pwd)
cd "$root"
destination=${1:?Usage: sh deploy/docker/backup.sh /absolute/new-backup-directory}
case "$destination" in /*) ;; *) echo 'Use an absolute backup path.' >&2; exit 1;; esac
if [ -e "$destination" ]; then echo 'Backup destination already exists; refusing to overwrite.' >&2; exit 1; fi
if [ -n "$(docker compose ps --status running --quiet web)" ]; then
  echo 'Stop web and all other database writers before this coordinated backup.' >&2; exit 1
fi
mkdir -m 700 "$destination"
touch "$destination/INCOMPLETE"
docker compose exec -T db pg_dump -U postgres -d portal --format=custom --no-owner --no-acl > "$destination/portal.dump"
docker compose run --rm --no-deps -T --entrypoint tar web -C /var/lib/csmu/keys -czf - . > "$destination/keys.tar.gz"
docker compose exec -T db psql -U postgres -d portal -Atc 'SHOW server_version' > "$destination/postgresql-version.txt"
docker compose config --images > "$destination/images.txt"
(cd "$destination" && sha256sum portal.dump keys.tar.gz > SHA256SUMS)
rm "$destination/INCOMPLETE"
echo 'Database and Data Protection keys backed up. Store encrypted off-host with deployment secrets.'
