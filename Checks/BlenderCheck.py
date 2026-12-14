"""Run with Blender --background SourceArt/BobaBuds.blend --python-exit-code 1
--python Checks/BlenderCheck.py. All edits are in memory, never saved.
"""
import bpy
import runpy
import struct
import sys
import tempfile
from pathlib import Path


root = Path(__file__).resolve().parents[1]
script = root / 'SourceArt' / 'publish.py'
original = (root / 'Game' / 'Art' / 'atelier.boba').read_bytes()
library = bpy.data.collections['99 · 原始网格 / Mesh library']


def records(data):
    assert data[:4] == b'TEA2'
    cursor = 8
    result = {}
    for _ in range(struct.unpack_from('<I', data, 4)[0]):
        end = cursor + 1 + data[cursor]
        name = data[cursor + 1:end].decode('utf8')
        count, triangles = struct.unpack_from('<II', data, end)
        cursor = end + 8 + count * 28 + triangles * 12
        assert name not in result
        result[name] = data[end:cursor]
    assert cursor == len(data)
    return result


def export(destination, *args):
    previous = sys.argv
    try:
        sys.argv = [str(script), '--', '--out', str(destination), *args]
        runpy.run_path(str(script), run_name='__main__')
    finally:
        sys.argv = previous
    return destination.read_bytes()


def changed(data):
    current = records(data)
    assert current.keys() == baseline.keys()
    return {name for name in baseline if current[name] != baseline[name]}


baseline = records(original)
with tempfile.TemporaryDirectory(prefix='BobaArt-') as temp:
    target = Path(temp) / 'probe.boba'
    assert export(target) == original, 'Unedited master changed during publication'
    # Only touch a local copy of this material. Other drinks share its original.
    cup = library.objects['tea1'].data
    cup.materials[0] = cup.materials[0].copy()
    cup.materials[0].diffuse_color = (0.77, 0.015, 0.92, 1)
    shop = library.objects['boutique0'].data
    shop.vertices[0].co.x += 0.06
    shop.update()
    assert changed(export(target)) == {'tea1', 'boutique0'}
    assert changed(export(target, '--only', 'tea1', 'tea0')) == {'tea1'}
    assert changed(export(target, '--only', 'boutique0')) == {'boutique0'}
    assert (root / 'Game' / 'Art' / 'atelier.boba').read_bytes() == original
    print('BLENDER_CHECK_OK', len(baseline), 'meshes, exact round trip, geometry, material, selective export')
