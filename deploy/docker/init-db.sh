#!/bin/sh
# PostgreSQL entrypoint runs this ONLY for an empty data volume.
(
set -eu
psql --username "$POSTGRES_USER" --dbname portal --set ON_ERROR_STOP=1 <<'SQL'
DO $bootstrap$
DECLARE secret text := rtrim(pg_read_file('/run/secrets/portal_db_password'), E'\r\n');
BEGIN
  IF length(secret) < 32 THEN RAISE EXCEPTION 'Portal database password is missing or too short'; END IF;
  EXECUTE format('CREATE ROLE portal LOGIN PASSWORD %L NOSUPERUSER NOCREATEDB NOCREATEROLE', secret);
END
$bootstrap$;
ALTER DATABASE portal OWNER TO portal;
GRANT USAGE, CREATE ON SCHEMA public TO portal;
SET ROLE portal;
CREATE EXTENSION IF NOT EXISTS pgcrypto;
SQL
)
