#!/usr/bin/env python3
"""Create a clean player release ZIP from Mod/ only."""
from pathlib import Path
import zipfile

ROOT = Path(__file__).resolve().parents[1]
MOD = ROOT / "Mod"
DIST = ROOT / "dist"
OUT = DIST / "PowerStones.zip"
required = [MOD / "ModInfo.xml", MOD / "PowerStones.dll", MOD / "Config"]
missing = [p for p in required if not p.exists()]
if missing:
    raise SystemExit("Missing release content: " + ", ".join(str(p.relative_to(ROOT)) for p in missing))
DIST.mkdir(exist_ok=True)
with zipfile.ZipFile(OUT, "w", compression=zipfile.ZIP_DEFLATED, compresslevel=9) as z:
    for p in sorted(MOD.rglob("*")):
        if p.is_file():
            # ZIP root is the actual game mod folder name.
            z.write(p, Path("PowerStones") / p.relative_to(MOD))
print(f"Created {OUT.relative_to(ROOT)}")
