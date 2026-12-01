"""Enrich a published Ragnarok+ catalog using a monster-only collector export."""

import argparse
import json
from pathlib import Path
from zipfile import ZIP_DEFLATED, ZipFile

CATALOG = "Data/database.ragnarokplus.json"


def lower_fields(row):
    return {key[0].lower() + key[1:]: value for key, value in row.items()}


def merge(catalog, snapshot):
    if catalog.get("source") != "Ragnarok+" or snapshot.get("source") != "Ragnarok+":
        raise ValueError("Expected Ragnarok+ catalogs")
    source = {}
    for row in snapshot["monsters"]:
        monster_id = row["id"]
        if monster_id in source:
            raise ValueError(f"Duplicate collector monster ID {monster_id}")
        source[monster_id] = row
    maps = {row["code"].lower(): row for row in catalog["maps"]}
    map_indexes = {code: {row["monsterId"]: row for row in entry["monsters"]}
                   for code, entry in maps.items()}
    items = {row["id"]: row for row in catalog["items"]}
    item_indexes = {
        item_id: {(row["monsterId"], row.get("isMvp", False)) for row in entry["droppedBy"]}
        for item_id, entry in items.items()
    }
    monsters = {row["id"]: row for row in catalog["monsters"]}
    # The published catalog excludes source-only monsters without drops and spawns.
    for monster_id, details in source.items():
        if monster_id not in monsters and (details.get("drops") or details.get("spawns")):
            monster = {"id": monster_id, "drops": [], "spawns": []}
            catalog["monsters"].append(monster)
            monsters[monster_id] = monster

    for monster_id, monster in monsters.items():
        details = source.get(monster_id)
        if details is None:
            continue
        for key, value in details.items():
            if key not in {"id", "drops", "spawns"} and value not in (None, "", [], {}):
                if key != "localImagePng" or not monster.get(key):
                    monster[key] = value
        drop_keys = {(row["itemId"], row.get("isMvp", False)) for row in monster["drops"]}
        for drop in details["drops"]:
            item_id = drop["ItemId"]
            is_mvp = drop.get("IsMvp", False)
            if (item_id, is_mvp) not in drop_keys:
                monster["drops"].append(lower_fields(drop))
                drop_keys.add((item_id, is_mvp))
            if item_id in items and (monster_id, is_mvp) not in item_indexes[item_id]:
                items[item_id]["droppedBy"].append({
                    "monsterId": monster_id, "name": monster["name"], "rate": drop["Rate"], "isMvp": is_mvp
                })
                item_indexes[item_id].add((monster_id, is_mvp))
        spawn_codes = {row["code"].lower() for row in monster["spawns"]}
        for spawn in details["spawns"]:
            code = spawn["Code"].lower()
            if code not in maps:
                raise ValueError(f"Spawn refers to unknown map {code}")
            if code not in spawn_codes:
                monster["spawns"].append({**lower_fields(spawn), "name": maps[code]["name"]})
                spawn_codes.add(code)
            if monster_id not in map_indexes[code]:
                row = {"monsterId": monster_id, "name": monster["name"],
                       "count": spawn["Count"], "respawn": spawn["Respawn"]}
                maps[code]["monsters"].append(row)
                map_indexes[code][monster_id] = row
            elif spawn["Respawn"] and not map_indexes[code][monster_id].get("respawn"):
                map_indexes[code][monster_id]["respawn"] = spawn["Respawn"]

    catalog["catalogSynchronizedUtc"] = snapshot["catalogSynchronizedUtc"]
    return catalog


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("current_archive", type=Path)
    parser.add_argument("monster_export", type=Path)
    parser.add_argument("output_archive", type=Path)
    args = parser.parse_args()
    if args.output_archive.resolve() == args.current_archive.resolve():
        parser.error("Choose a separate output archive")

    with ZipFile(args.current_archive) as old:
        catalog = merge(json.loads(old.read(CATALOG)), json.loads(args.monster_export.read_text(encoding="utf-8-sig")))
        with ZipFile(args.output_archive, "w", compression=ZIP_DEFLATED) as new:
            for entry in old.namelist():
                data = json.dumps(catalog, ensure_ascii=False, separators=(",", ":")) if entry == CATALOG else old.read(entry)
                new.writestr(entry, data)
    with ZipFile(args.output_archive) as archive:
        if archive.testzip() is not None:
            raise ValueError("ZIP integrity check failed")


if __name__ == "__main__":
    main()
