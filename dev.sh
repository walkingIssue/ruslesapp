#!/usr/bin/env bash
set -Eeuo pipefail
root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
mode=reset
case "${1:-}" in
  '') ;;
  -ns|--no-seed) mode=preserve ;;
  -h|--help) echo 'Usage: ./dev.sh [-ns|--no-seed] (default: reset local DB and seed samples)'; exit 0 ;;
  *) echo "Unknown option: $1" >&2; exit 2 ;;
esac
if (( $# > 1 )); then echo 'Expected at most one option.' >&2; exit 2; fi
for command in dotnet npm curl flock; do
  command -v "$command" >/dev/null || { echo "Install $command first (see README.md)." >&2; exit 1; }
done
if command -v podman >/dev/null; then runtime=podman
elif command -v docker >/dev/null; then runtime=docker
else echo 'Install Podman or Docker for the local mail inbox.' >&2; exit 1; fi
app="$root/rustles_platform/rustles_platform"
mkdir -p "$app/.dev"
exec 9>"$app/.dev/launch.lock"
flock -n 9 || { echo 'A development launcher is already running in this checkout.' >&2; exit 1; }
# Fail before resetting anything if another application owns our ports.
for port in 5298 8025 1025; do
  if (echo >"/dev/tcp/127.0.0.1/$port") 2>/dev/null; then
    echo "Port $port is already in use. Stop its owner before launching." >&2; exit 1
  fi
done
"$runtime" info >/dev/null
export ASPNETCORE_ENVIRONMENT=Development DOTNET_ENVIRONMENT=Development
export ASPNETCORE_URLS=http://localhost:5298
export Development__Local=true
export Smtp__Host=127.0.0.1 Smtp__Port=1025 Smtp__EnableSsl=false
export Smtp__UserName='' Smtp__Password='' Smtp__UseDefaultCredentials=false
export Smtp__FromAddress=no-reply@rustles.local
export DOTNET_NOLOGO=1
mail_id=''
server_pid=''
cleanup() {
  trap - EXIT INT TERM
  if [[ -n "$server_pid" ]]; then kill "$server_pid" 2>/dev/null || true; wait "$server_pid" 2>/dev/null || true; fi
  if [[ -n "$mail_id" ]]; then "$runtime" rm -f "$mail_id" >/dev/null 2>&1 || true; fi
}
trap cleanup EXIT
trap 'exit 130' INT
trap 'exit 143' TERM
cd "$root"
dotnet build rustles_platform/rustles_platform/rustles_platform.csproj --nologo
mail_id=$("$runtime" run -d --rm --label "dev.rustles.checkout=$root" -p 127.0.0.1:1025:1025 -p 127.0.0.1:8025:8025 docker.io/axllent/mailpit:v1.27.10)
ready=false
for ((attempt=0; attempt<60; attempt++)); do
  if curl -fsS http://127.0.0.1:8025/readyz >/dev/null 2>&1; then ready=true; break; fi
  sleep 1
done
[[ "$ready" == true ]] || { echo 'Local mail inbox failed to start.' >&2; exit 1; }
cd "$app"
dll="$app/bin/Debug/net10.0/rustles_platform.dll"
dotnet "$dll" --Development:Initialize="$mode"
dotnet "$dll" &
server_pid=$!
ready=false
for ((attempt=0; attempt<60; attempt++)); do
  kill -0 "$server_pid" 2>/dev/null || { wait "$server_pid"; exit 1; }
  if curl -fsS http://localhost:5298/ >/dev/null 2>&1; then ready=true; break; fi
  sleep 1
done
[[ "$ready" == true ]] || { echo 'Application failed to become ready.' >&2; exit 1; }
echo 'Rustles: http://localhost:5298 | Mail inbox: http://localhost:8025'
echo 'Sample login (after default seed): mira@rustles.local / RustlesDev123!'
echo 'Ctrl-C stops the app and mail container; ./stop.sh also stops standalone previews/workers. Use ./dev.sh --no-seed to keep the database.'
wait "$server_pid"
