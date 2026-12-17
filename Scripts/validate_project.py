#!/usr/bin/env python3
"""Validate tracked PowerStones runtime XML/CSV and generated buffs file."""
from pathlib import Path
import csv
import subprocess
import sys
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
MOD = ROOT / "Mod"
errors = []
xml_files = sorted((MOD / "Config").rglob("*.xml"))
for path in xml_files:
    try:
        ET.parse(path)
        print(f"XML OK: {path.relative_to(ROOT)}")
    except ET.ParseError as exc:
        errors.append(f"XML ERROR {path.relative_to(ROOT)}: {exc}")

csv_files = sorted((MOD / "Config").rglob("*.csv"))
for path in csv_files:
    try:
        with path.open("r", encoding="utf-8-sig", newline="") as f:
            reader = csv.reader(f)
            header = next(reader, None)
            if not header:
                raise ValueError("empty file or missing header")
            width = len(header)
            bad = [i for i, row in enumerate(reader, 2) if len(row) != width]
            if bad:
                raise ValueError(f"rows with {len(header)} columns expected: {bad[:10]}")
        print(f"CSV OK: {path.relative_to(ROOT)} ({width} columns)")
    except Exception as exc:
        errors.append(f"CSV ERROR {path.relative_to(ROOT)}: {exc}")

required = [MOD / "ModInfo.xml", MOD / "PowerStones.dll", ROOT / "Source" / "PowerStones.csproj",
            ROOT / "Tools" / "gen_buffs.py"]
for path in required:
    if path.exists(): print(f"FILE OK: {path.relative_to(ROOT)}")
    else: errors.append(f"MISSING: {path.relative_to(ROOT)}")

try:
    result = subprocess.run([sys.executable, str(ROOT / "Tools" / "gen_buffs.py"), "--check"],
                            cwd=ROOT, capture_output=True, text=True)
    print(result.stdout.strip())
    if result.returncode:
        errors.append((result.stderr or result.stdout or "buff generator check failed").strip())
except Exception as exc:
    errors.append(f"Could not run buffs check: {exc}")

if errors:
    print("\nVALIDATION FAILED")
    for err in errors: print(" - " + err)
    sys.exit(1)
print(f"\nVALIDATION PASSED: {len(xml_files)} XML, {len(csv_files)} CSV")
