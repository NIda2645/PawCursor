"""Copy the signed preview set after checking it against the editable assets."""
import json
from pathlib import Path
import shutil
import struct
import sys


def stage(directory: Path) -> None:
    source = Path(__file__).resolve().parent
    recipes = sorted(source.glob("*.json"))
    audio = {p.stem for p in source.glob("*.wav")}
    if not recipes or {p.stem for p in recipes} != audio:
        raise ValueError("Expected matching Grove recipes and WAVs")
    packs = {p.stem: p for p in (source / "packs").glob("*.paw")}
    batch = []
    for recipe in recipes:
        spec = json.loads(recipe.read_text(encoding="utf-8"))
        package = packs.pop(spec["key"], None)
        if package is None or spec["family"]["key"] != "grove." + recipe.stem:
            raise ValueError(f"Missing or mismatched package for {recipe.name}")

        # Detect stale source files here. Signature checks stay in the real
        # companion loader and the --grove integration test.
        data = package.read_bytes()
        magic, meta_len, pcm_len = struct.unpack_from("<8sII", data)
        boundary = 16 + meta_len
        if (magic != b"PAWPACK1" or len(data) != boundary + pcm_len + 384
                or json.loads(data[16:boundary]) != spec
                or data[boundary:boundary + pcm_len] != recipe.with_suffix(".wav").read_bytes()):
            raise ValueError(f"Rebuild and sign {package.name} to match its source files")
        batch.append(package)
    if packs:
        raise ValueError(f"Unknown packages: {sorted(packs)}")

    directory.mkdir(parents=True, exist_ok=True)
    for pack in batch:
        shutil.copyfile(pack, directory / pack.name)
    print(f"Staged {len(batch)} companion packs")


if __name__ == "__main__":
    stage(Path(sys.argv[1]))
