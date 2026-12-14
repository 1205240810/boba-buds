"""Match a Blender mesh and its baked TEA2 record without rounding normals twice."""
import hashlib
from array import array

# Include the occlusion recipe so editing it forces a full lighting bake.
_shading = (art / 'shading.py').read_text(encoding='utf8').encode('utf8')

def mesh_stamp(mesh, record):
    digest = hashlib.sha256(_shading)
    digest.update(record)
    mesh.calc_loop_triangles()

    def column(items, key, fmt, width):
        digest.update(struct.pack('<I', len(items)))
        data = array(fmt, [0]) * (len(items) * width)
        items.foreach_get(key, data)
        digest.update(data)

    column(mesh.vertices, 'co', 'f', 3)
    column(mesh.loops, 'vertex_index', 'i', 1)
    column(mesh.loop_triangles, 'loops', 'i', 3)
    column(mesh.loop_triangles, 'material_index', 'i', 1)
    column(mesh.corner_normals, 'vector', 'f', 3)
    for material in mesh.materials:
        rgb = material.diffuse_color[:3] if material else (1, 1, 1)
        digest.update(struct.pack('<fff', *rgb))
    return digest.hexdigest()

def stamp_originals(packed, library):
    """Run only in the generator, after writing its high-precision source normals."""
    data = packed.read_bytes()
    cursor = 8
    for _ in range(struct.unpack_from('<I', data, 4)[0]):
        end = cursor + 1 + data[cursor]
        name = data[cursor + 1:end].decode('utf8')
        vertices, faces = struct.unpack_from('<II', data, end)
        cursor = end + 8 + vertices * 28 + faces * 12
        mesh = library.objects[name].data
        mesh['_boba_stamp'] = mesh_stamp(mesh, data[end:cursor])
    if cursor != len(data):
        raise ValueError('Unexpected TEA2 record length')
