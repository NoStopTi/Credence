#!/bin/sh
# Runs once, when the volume is empty. Creates the database of the application, owned by a user
# that is not a superuser.
set -eu

psql -v ON_ERROR_STOP=1 --username postgres \
  -v name="$DB_NAME" -v user="$DB_USER" -v password="$DB_PASSWORD" <<'SQL'
CREATE ROLE :"user" LOGIN PASSWORD :'password';
CREATE DATABASE :"name" OWNER :"user";
SQL
