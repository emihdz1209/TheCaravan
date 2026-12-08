"""Build the Caravan runtime recipe catalog from the team's workbook (Python 3 stdlib)."""
import argparse
from collections import Counter
from itertools import product
import json
from pathlib import Path
import re
import xml.etree.ElementTree as ET
from zipfile import ZipFile

ROOT = Path(__file__).resolve().parents[1]
DEFAULT_INPUT = ROOT / "DesignReferences" / "potion (updating 1206).xlsx"
DEFAULT_OUTPUT = ROOT / "Assets/_TheCaravan/Data/Resources/CaravanRecipes.json"
SS = "{http://schemas.openxmlformats.org/spreadsheetml/2006/main}"
REL = "{http://schemas.openxmlformats.org/officeDocument/2006/relationships}"
PREPS = {"": "", "Additive": "Dry", "Enchantment": "Crush"}


def read_sheets(path):
    with ZipFile(path) as archive:
        entries = archive.namelist()
        strings = []
        if "xl/sharedStrings.xml" in entries:
            source = ET.fromstring(archive.read("xl/sharedStrings.xml"))
            strings = ["".join(t.text or "" for t in node.iter(SS + "t")) for node in source]
        workbook = ET.fromstring(archive.read("xl/workbook.xml"))
        rels = ET.fromstring(archive.read("xl/_rels/workbook.xml.rels"))
        targets = {rel.get("Id"): rel.get("Target") for rel in rels}
        tables = {}
        for sheet in workbook.iter(SS + "sheet"):
            target = targets[sheet.get(REL + "id")]
            path = target.lstrip("/") if target.startswith("/") else "xl/" + target
            root = ET.fromstring(archive.read(path))
            table = {}
            for cell in root.iter(SS + "c"):
                value = cell.findtext(SS + "v", "")
                if cell.get("t") == "s":
                    value = strings[int(value)]
                elif cell.get("t") == "inlineStr":
                    value = "".join(t.text or "" for t in cell.iter(SS + "t"))
                table[cell.get("r")] = value.strip()
            tables[sheet.get("name")] = table
        return tables


def convert(path, overrides):
    sheets = read_sheets(path)
    effect = sheets["potion_effect"]
    physical = sheets["potion_ingredient"]
    glossary = sheets["Ingredients"]
    materials = []
    for category, rows in [("Effect", range(2, 6)), ("Target", range(6, 12)), ("Element", range(12, 15))]:
        for r in rows:
            name = glossary["C" + str(r)]
            role = name if category == "Element" else glossary["B" + str(r)]
            materials.append(dict(name=name, category=category, role=role))
    roles = {m["role"]: m["name"] for m in materials}
    roles[""] = ""
    keys = set()
    counts = Counter()
    recipes = []
    for r in range(2, 290):
        names = [effect.get(f"{col}{r}", "") for col in "ABCDE"]
        source_name, eff, target, element, modifier = names
        ingredient_name, *actual = [physical.get(f"{col}{r}", "") for col in "ABCDE"]
        expected = [roles[eff], roles[target], roles[element], modifier]
        if actual != expected:
            raise ValueError(f"Row {r} material mismatch: {actual} vs {expected}")
        key = tuple(names[1:])
        if key in keys:
            raise ValueError(f"Duplicate key in row {r}: {key}")
        keys.add(key)
        if source_name != ingredient_name:
            print(f"Row {r}: potion_effect={source_name!r}, potion_ingredient={ingredient_name!r}")
        classification = "blank" if not source_name else "explicit" if source_name.upper() == "FAILED POTION" else "named"
        counts[classification] += 1
        failed = classification != "named"
        recipes.append(dict(row=r, name="Failed Potion" if failed else source_name, failed=failed,
                            effect=actual[0], target=actual[1], element=actual[2], prep=PREPS[modifier],
                            sourceName=source_name, physicalName=ingredient_name))
    categories = [[m["role"] for m in materials if m["category"] == c] for c in ["Effect", "Target", "Element"]]
    if keys != set(product(categories[0], categories[1], [""] + categories[2], PREPS)):
        raise ValueError("Formula coverage differs from the expected Cartesian product")
    if counts != {"named": 145, "blank": 64, "explicit": 79}:
        raise ValueError(f"Workbook baseline changed; review results before importing: {counts}")
    for sheet in (effect, physical):
        if any(int(m.group(1)) > 289 and value for cell, value in sheet.items() if (m := re.fullmatch(r"[A-F](\d+)", cell))):
            raise ValueError("Additional recipe rows require review")
    # Optional separately approved display-name corrections keyed by row.
    for row, name in overrides.items():
        number = int(row)
        if not 2 <= number <= 289 or recipes[number - 2]["failed"] or not isinstance(name, str) or not name.strip():
            raise ValueError(f"Invalid name override for row {row}")
        recipes[number - 2]["name"] = name.strip()
    print(f"{len(keys)} unique formulas: {dict(counts)}")
    return dict(materials=materials, recipes=recipes)


if __name__ == "__main__":
    args = argparse.ArgumentParser(description=__doc__)
    args.add_argument("--input", type=Path, default=DEFAULT_INPUT)
    args.add_argument("--output", type=Path, default=DEFAULT_OUTPUT)
    args.add_argument("--overrides", type=Path, help="Optional approved JSON mapping of source row to display name")
    options = args.parse_args()
    overrides = json.loads(options.overrides.read_text(encoding="utf-8")) if options.overrides else {}
    output = convert(options.input, overrides)
    options.output.parent.mkdir(parents=True, exist_ok=True)
    options.output.write_text(json.dumps(output, ensure_ascii=True, indent=2) + "\n", encoding="utf-8")

