#!/bin/bash
set -e
cd "$(dirname "$0")"
if [ ! -f final-local.env ]; then
  echo 'Missing final-local.env. Run: echo "export LIBRARY_JWT_KEY=$(openssl rand -hex 32)" > final-local.env'
  exit 1
fi
source final-local.env
mkdir -p .runlogs
(dotnet run --project Library.API --urls http://localhost:5252 > .runlogs/library.log 2>&1) & P1=$!
(dotnet run --project Users.API --urls http://localhost:5253 > .runlogs/users.log 2>&1) & P2=$!
(dotnet run --project Gateway.API --urls http://localhost:5254 > .runlogs/gateway.log 2>&1) & P3=$!
echo 'Library 5252, Users 5253, Gateway 5254. Press Ctrl+C to stop.'
trap 'kill "$P1" "$P2" "$P3" 2>/dev/null || true' INT TERM EXIT
wait
