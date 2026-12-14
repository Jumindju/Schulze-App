#!/bin/sh
set -eu

psql --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" \
  --set=zitadel_user="$ZITADEL_DB_USER" \
  --set=zitadel_password="$ZITADEL_DB_PASSWORD" \
  --set=schulze_user="$SCHULZE_DB_USER" \
  --set=schulze_password="$SCHULZE_DB_PASSWORD" <<'SQL'
CREATE ROLE :"zitadel_user" LOGIN PASSWORD :'zitadel_password';
CREATE DATABASE zitadel OWNER :"zitadel_user";

CREATE ROLE :"schulze_user" LOGIN PASSWORD :'schulze_password';
CREATE DATABASE schulze_app OWNER :"schulze_user";
SQL