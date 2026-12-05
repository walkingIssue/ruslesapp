#!/usr/bin/env bash
# Stop this checkout's development stack, including separately launched previews.
set -Eeuo pipefail
root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
case "${1:-}" in
  '') ;;
  -h|--help) echo 'Usage: ./stop.sh — stop this checkout’s app, previews, workers and containers (keeps database).'; exit 0 ;;
  *) echo "Unknown option: $1" >&2; exit 2 ;;
esac
(( $# <= 1 )) || { echo 'Expected no arguments.' >&2; exit 2; }
command -v python3 >/dev/null || { echo 'Install Python 3 to stop the development stack.' >&2; exit 1; }
python3 - "$root" <<'PY'
import os
from pathlib import Path
import signal
import sys
import time

root = Path(sys.argv[1]).resolve()
processes = {}
for entry in Path('/proc').iterdir():
    if not entry.name.isdigit():
        continue
    try:
        args = (entry / 'cmdline').read_bytes().decode().split('\0')[:-1]
        cwd = (entry / 'cwd').resolve(strict=True)
        stat = (entry / 'stat').read_text().rsplit(')', 1)[1].split()
        processes[int(entry.name)] = (int(stat[1]), stat[19], args, cwd)
    except (OSError, ValueError):
        continue

# Keep this script and the shell/agent that invoked it out of the target set.
protected = {os.getpid()}
parent = os.getppid()
while parent in processes and parent not in protected:
    protected.add(parent)
    parent = processes[parent][0]

targets = set()
for pid, (_, _, args, cwd) in processes.items():
    if pid in protected or not args or not cwd.is_relative_to(root):
        continue
    executable = Path(args[0]).name
    launcher = executable in {'bash', 'sh'} and any(
        Path(arg).name == 'dev.sh' for arg in args[1:2])
    if launcher or executable in {'dotnet', 'node', 'npm', 'npx'}:
        targets.add(pid)
# Include child workers/build tools even if they changed their working directory.
while True:
    children = {pid for pid, info in processes.items()
                if info[0] in targets and pid not in protected}
    if children <= targets:
        break
    targets |= children

def still_same(pid):
    try:
        stat = Path(f'/proc/{pid}/stat').read_text().rsplit(')', 1)[1].split()
        return stat[19] == processes[pid][1] and stat[0] != 'Z'
    except OSError:
        return False

for pid in sorted(targets):
    if still_same(pid):
        print(f'Stopping process {pid}: {Path(processes[pid][2][0]).name}', flush=True)
        try:
            os.kill(pid, signal.SIGTERM)
        except ProcessLookupError:
            pass
for _ in range(50):
    if not any(still_same(pid) for pid in targets):
        break
    time.sleep(0.1)
for pid in targets:
    if still_same(pid):
        print(f'Force-stopping process {pid}', flush=True)
        try:
            os.kill(pid, signal.SIGKILL)
        except ProcessLookupError:
            pass
PY
# All containers started for this checkout must carry this label.
for runtime in podman docker; do
  command -v "$runtime" >/dev/null || continue
  if ! "$runtime" info >/dev/null 2>&1; then continue; fi
  ids=$("$runtime" ps -aq --filter "label=dev.rustles.checkout=$root")
  if [[ -n "$ids" ]]; then
    while IFS= read -r id; do "$runtime" rm -f "$id" >/dev/null; done <<< "$ids"
  fi
done
echo 'Rustles development processes and containers stopped. Local database preserved.'
