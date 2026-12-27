"""Offline recipe ablation study. The actual catalogue and profile are never written."""
import copy
import hashlib
import json
import statistics
import sys
import tempfile
import time
from pathlib import Path

sys.dont_write_bytecode = True
SOURCE = Path(__file__).resolve().parents[1]
ROOT = SOURCE.parents[1]
sys.path.insert(0, str(SOURCE))
import catalog


def engine_stamp():
    files = [*SOURCE.glob('*.cs'), *ROOT.glob('src/**/*.cs'), SOURCE / 'catalog.py']
    digest = hashlib.sha256()
    for file in sorted(files):
        digest.update(file.relative_to(ROOT).as_posix().encode())
        digest.update(file.read_bytes())
    return digest.hexdigest()


def write(folder, name, data):
    (folder / (name + '.json')).write_text(json.dumps(data, ensure_ascii=False), encoding='utf-8')


def run():
    stamp = engine_stamp()
    sources = {p.stem: json.loads(p.read_text(encoding='utf-8-sig'))
               for p in sorted((SOURCE / 'recipes').glob('*.json'))}
    required = {'fox','shiba','rabbit','lop','penguin','chick','raccoon'}
    if not required.issubset(sources):
        raise RuntimeError('This replay uses the original sample recipes')
    with tempfile.TemporaryDirectory() as path:
        work = Path(path)
        target = work / 'book'
        target.mkdir()

        index = 0
        def append(skin):
            nonlocal index
            skin['id'] = index
            index += 1

        # Only sandbox ids are compacted. Never renumber a user's persistent presets.
        snow = sources['fox']['skins'].pop(1)
        for name in sorted(required - {'chick', 'raccoon'}):
            data = sources[name]
            for row in data['skins']:
                append(row)
            write(target, name, data)
        def test(label):
            runs = []
            for _ in range(9):
                before = time.perf_counter()
                items, groups = catalog.read(target)
                runs.append(1000 * (time.perf_counter() - before))
            if len(items)!=index or engine_stamp()!=stamp:
                raise AssertionError('Unexpected engine or registry change')
            print(f"{label:20} | {len(groups):2} groups | {len(items):2} skins | decoder median {statistics.median(runs):6.2f} ms")

        test('Core')
        append(snow)
        sources['fox']['skins'].append(snow)
        write(target, 'fox', sources['fox'])
        test('One snow fox')
        for name in ('raccoon', 'chick'):
            for row in sources[name]['skins']:
                append(row)
            write(target, name, sources[name])
            test('Add ' + name)
        catalog.compile_to(target, work / 'Sample.g.cs')

        def reject(change):
            data=copy.deepcopy(sources['fox'])
            change(data)
            write(target, 'fox', data)
            try:
                catalog.read(target)
            except (TypeError, KeyError, ValueError):
                return
            raise AssertionError('Invalid input unexpectedly passed')
        reject(lambda f: f.update(ear=55))
        reject(lambda f: f.update(gait='waddle'))
        reject(lambda f: f['skins'][0].update(print='ring'))
        reject(lambda f: f['skins'][0].update(ink='not-a-colour'))
        reject(lambda f: f['skins'][0].update(id=f['skins'][1]['id']))
        reject(lambda f: f.update(marks=[[12,1,0,1,0,'ink']]))
        reject(lambda f: f['skins'][0].update(hat='unknown'))
        reject(lambda f: f.update(bands=1.5))
        print('8 malformed inputs rejected. Engine and compiler unchanged:',stamp)
        print('Decoder timings exclude drawing, design, compiling, and review.')


if __name__=='__main__':
    run()
