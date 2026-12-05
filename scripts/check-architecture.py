"""Check active-source catalog coverage, local links and frontend file size."""
from pathlib import Path
import re
import sys

ROOT = Path(__file__).resolve().parents[1]
DOCS = ROOT / "docs/architecture"
ROOTS = ["rustles_platform", "rustles.Infrastructure", "rustles.core", "rustles.contracts",
         "rustles_platform.tests", "rustles.core.tests"]
EXTENSIONS = {".cs", ".razor", ".css", ".ts", ".js", ".csproj", ".json", ".mjs"}
EXCLUDED = {"bin", "obj", "node_modules", "lib", ".dev"}
errors = []
# Catch orphan template trees as well as demo pages inside active projects.
for name in ["Components", "Data", "Properties", "wwwroot", "rustles.application/rustles.application.Web",
             "rustles_solution.csproj", "rustles_solution.sln"]:
    if (ROOT / name).exists():
        errors.append(f"Removed template host reintroduced: {name}")
for pattern in ["Counter.razor", "Weather.razor"]:
    for path in ROOT.rglob(pattern):
        if not EXCLUDED.intersection(path.relative_to(ROOT).parts):
            errors.append(f"Template demo page reintroduced: {path.relative_to(ROOT)}")
catalog = "\n".join(p.read_text() for p in DOCS.glob("*-files.md"))
for directory in ROOTS:
    for path in (ROOT / directory).rglob("*"):
        if not path.is_file() or path.suffix not in EXTENSIONS:
            continue
        relative = path.relative_to(ROOT)
        if EXCLUDED.intersection(relative.parts) or "wwwroot/js" in str(relative):
            continue
        if f"](../../{relative})" not in catalog:
            errors.append(f"Missing catalog entry: {relative}")
        is_frontend = "rustles_platform.Client" in relative.parts or path.suffix in {".razor", ".css", ".js"}
        if is_frontend and path.suffix in {".cs", ".razor", ".css", ".ts", ".js"} and len(path.read_text(encoding="utf-8-sig").splitlines()) > 350:
            errors.append(f"Frontend source exceeds 350 lines: {relative}; split by responsibility")
for page in DOCS.glob("*.md"):
    for target in re.findall(r"\]\(([^)]+)\)", page.read_text()):
        if "://" in target or target.startswith("#"):
            continue
        if not (page.parent / target.split("#")[0]).exists():
            errors.append(f"Broken link in {page.name}: {target}")
if errors:
    print("\n".join(errors))
    sys.exit(1)
print("Architecture source coverage, links and frontend file sizes passed.")
