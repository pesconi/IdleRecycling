"""Pictures of the art sheet (IR.2, decision D1), drawn in the studio's style from the simple-mesh data of ficha_models.py:
two tones with a hard edge and a colored shadow, a small glint on plastic and metal, an ink outline (inverted hull, one
width in meters per picture), light from the top left and a contact shadow on the ground.

Run (Git Bash, from the repository root, after ficha_models.py):
  "/c/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup -P Tools/blender/ficha_render.py
Reads IR_FICHA_OUT (default C:/temp/idlerecycling/ficha/models), writes the PNGs into docs/ficha-de-arte/. The font
sample needs IR_FONT, a Baloo 2 ExtraBold file (SIL OFL 1.1) whose SHA-256 is FONT_SHA256 (checked before use).
A preview renderer: the game's captures (IR.3) use the kit's shaders, which follow the same rules.
"""

import json
import math
import os
import sys

import bmesh
import bpy
from mathutils import Vector

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import ir_geometry as g  # noqa: E402

ROOT = os.path.normpath(os.path.join(HERE, "..", ".."))
MODELS = os.environ.get("IR_FICHA_OUT", "C:/temp/idlerecycling/ficha/models")
OUT = os.path.join(ROOT, "docs", "ficha-de-arte")
TILES = os.path.join(MODELS, "..", "tiles")
FONT = os.environ.get("IR_FONT", "")
# Baloo 2 ExtraBold 1.700 (SIL OFL 1.1): the weight-800 instance of google/fonts ofl/baloo2 the studio already registered;
# any copy with this hash is the same file, wherever it lies.
FONT_SHA256 = "73e6a48f3fce3efdd0dea8f4f444279e87763be97be07310739b56cefe29d3e2"

INK = "#2A2233"
PAPER = "#F4ECDD"
SHADOW_TINT = (0.46, 0.41, 0.66)   # linear multiplier: shadows lean to violet, never grey
LIGHT_EDGE = 0.32                    # lit when the diffuse term passes this
GLINT_EDGE = 0.965
GLINT = {"plastic": 1.0, "metal": 0.7}
FLAT = {"glow", "ink"}

PAINTS = {
    "obra": ("#FF8A2B", "#2E4A7A"),
    "reciclagem": ("#3DBE6B", "#FFD23F"),
    "uva": ("#8E5BD6", "#7FE0C4"),
    "tomate": ("#E8483F", "#FFE3B0"),
}


def lin(hex_rgb):
    def one(c):
        c = c / 255.0
        return c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4
    return tuple(one(int(hex_rgb[i:i + 2], 16)) for i in (1, 3, 5))


# --- scene setup ----------------------------------------------------------------------------------------------------

def setup():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    for engine in ("BLENDER_EEVEE", "BLENDER_EEVEE_NEXT"):
        try:
            scene.render.engine = engine
            break
        except TypeError:
            continue
    scene.view_settings.view_transform = "Standard"
    scene.view_settings.look = "None"
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGB"
    scene.render.film_transparent = False
    ee = scene.eevee
    if hasattr(ee, "taa_render_samples"):
        ee.taa_render_samples = 24
    if hasattr(ee, "use_shadows"):
        ee.use_shadows = True
    if hasattr(ee, "shadow_resolution_scale"):
        ee.shadow_resolution_scale = 1.0
    sun_data = bpy.data.lights.new("sun", "SUN")
    sun_data.energy = 3.2
    sun_data.angle = 0.0
    for attr, value in (("use_shadow_jitter", False), ("shadow_filter_radius", 0.25), ("shadow_maximum_resolution", 0.002)):
        if hasattr(sun_data, attr):
            setattr(sun_data, attr, value)
    if hasattr(sun_data, "use_shadow"):
        sun_data.use_shadow = True
    sun = bpy.data.objects.new("sun", sun_data)
    scene.collection.objects.link(sun)
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam"))
    scene.collection.objects.link(cam)
    scene.camera = cam
    return scene, sun, cam


def aim_sun(sun, travel):
    sun.rotation_euler = (-Vector(travel)).normalized().to_track_quat("Z", "Y").to_euler()


def world(scene, horizon, zenith=None, ambient=0.06):
    w = bpy.data.worlds.new("w")
    w.use_nodes = True
    nt = w.node_tree
    nt.nodes.clear()
    out = nt.nodes.new("ShaderNodeOutputWorld")
    lp = nt.nodes.new("ShaderNodeLightPath")
    tc = nt.nodes.new("ShaderNodeTexCoord")
    sep = nt.nodes.new("ShaderNodeSeparateXYZ")
    ramp = nt.nodes.new("ShaderNodeValToRGB")
    ramp.color_ramp.elements[0].position = 0.0
    ramp.color_ramp.elements[0].color = (*lin(horizon), 1.0)
    ramp.color_ramp.elements[1].position = 0.45
    ramp.color_ramp.elements[1].color = (*lin(zenith or horizon), 1.0)
    sky = nt.nodes.new("ShaderNodeEmission")
    amb = nt.nodes.new("ShaderNodeBackground")
    amb.inputs["Color"].default_value = (ambient, ambient, ambient, 1.0)
    mix = nt.nodes.new("ShaderNodeMixShader")
    nt.links.new(tc.outputs["Generated"], sep.inputs[0])
    nt.links.new(sep.outputs["Z"], ramp.inputs[0])
    nt.links.new(ramp.outputs["Color"], sky.inputs["Color"])
    nt.links.new(lp.outputs["Is Camera Ray"], mix.inputs[0])
    nt.links.new(amb.outputs[0], mix.inputs[1])
    nt.links.new(sky.outputs[0], mix.inputs[2])
    nt.links.new(mix.outputs[0], out.inputs["Surface"])
    scene.world = w


def toon_material():
    m = bpy.data.materials.new("toon")
    m.use_nodes = True
    nt = m.node_tree
    nt.nodes.clear()
    n = nt.nodes.new
    out = n("ShaderNodeOutputMaterial")
    col = n("ShaderNodeAttribute")
    col.attribute_name = "Col"
    flat = n("ShaderNodeAttribute")
    flat.attribute_name = "Flat"
    dif = n("ShaderNodeBsdfDiffuse")
    dif.inputs["Color"].default_value = (1, 1, 1, 1)
    s2r = n("ShaderNodeShaderToRGB")
    bw = n("ShaderNodeRGBToBW")
    edge = n("ShaderNodeValToRGB")
    edge.color_ramp.interpolation = "CONSTANT"
    edge.color_ramp.elements[0].color = (0, 0, 0, 1)
    edge.color_ramp.elements[1].position = LIGHT_EDGE
    edge.color_ramp.elements[1].color = (1, 1, 1, 1)
    glint = n("ShaderNodeValToRGB")
    glint.color_ramp.interpolation = "CONSTANT"
    glint.color_ramp.elements[0].color = (0, 0, 0, 1)
    glint.color_ramp.elements[1].position = GLINT_EDGE
    glint.color_ramp.elements[1].color = (1, 1, 1, 1)
    shade = n("ShaderNodeMix")
    shade.data_type = "RGBA"
    shade.blend_type = "MULTIPLY"
    shade.inputs["Factor"].default_value = 1.0
    shade.inputs["B"].default_value = (*SHADOW_TINT, 1.0)
    two = n("ShaderNodeMix")
    two.data_type = "RGBA"
    gfac = n("ShaderNodeMath")
    gfac.operation = "MULTIPLY"
    gfac2 = n("ShaderNodeMath")
    gfac2.operation = "MULTIPLY"
    gfac2.inputs[1].default_value = 1.0
    light = n("ShaderNodeMix")  # the glint is a lighter tone of the same color, not white
    light.data_type = "RGBA"
    light.inputs["Factor"].default_value = 0.4
    light.inputs["B"].default_value = (1, 1, 1, 1)
    hi = n("ShaderNodeMix")
    hi.data_type = "RGBA"
    keep = n("ShaderNodeMix")
    keep.data_type = "RGBA"
    em = n("ShaderNodeEmission")
    L = nt.links.new
    L(dif.outputs[0], s2r.inputs[0])
    L(s2r.outputs["Color"], bw.inputs[0])
    L(bw.outputs[0], edge.inputs[0])
    L(bw.outputs[0], glint.inputs[0])
    L(col.outputs["Color"], shade.inputs["A"])
    L(edge.outputs["Color"], two.inputs["Factor"])
    L(shade.outputs["Result"], two.inputs["A"])
    L(col.outputs["Color"], two.inputs["B"])
    L(glint.outputs["Color"], gfac.inputs[0])
    L(col.outputs["Alpha"], gfac.inputs[1])
    L(gfac.outputs[0], gfac2.inputs[0])
    L(gfac2.outputs[0], hi.inputs["Factor"])
    L(two.outputs["Result"], hi.inputs["A"])
    L(col.outputs["Color"], light.inputs["A"])
    L(light.outputs["Result"], hi.inputs["B"])
    L(flat.outputs["Fac"], keep.inputs["Factor"])
    L(hi.outputs["Result"], keep.inputs["A"])
    L(col.outputs["Color"], keep.inputs["B"])
    L(keep.outputs["Result"], em.inputs["Color"])
    L(em.outputs[0], out.inputs["Surface"])
    return m


def ink_material(hex_rgb=INK):
    m = bpy.data.materials.new("ink")
    m.use_nodes = True
    nt = m.node_tree
    nt.nodes.clear()
    out = nt.nodes.new("ShaderNodeOutputMaterial")
    em = nt.nodes.new("ShaderNodeEmission")
    em.inputs["Color"].default_value = (*lin(hex_rgb), 1.0)
    nt.links.new(em.outputs[0], out.inputs["Surface"])
    m.use_backface_culling = True
    if hasattr(m, "use_backface_culling_shadow"):
        m.use_backface_culling_shadow = True
    return m


# --- meshes ---------------------------------------------------------------------------------------------------------

_cache = {}


def paint_color(entry, paint):
    if paint and entry.get("tint"):
        return lin(PAINTS[paint][0])
    if paint and entry.get("accent"):
        return lin(PAINTS[paint][1])
    return tuple(entry["linear"])


def mesh_of(name, paint=None):
    key = (name, paint)
    if key in _cache:
        return _cache[key]
    with open(os.path.join(MODELS, f"{name}.json"), encoding="utf-8") as f:
        d = json.load(f)
    pos, nor, n = d["positions"], d["normals"], d["vertexCount"]
    verts = [(-pos[3 * i], -pos[3 * i + 2], pos[3 * i + 1]) for i in range(n)]
    idx = d["indices"]
    faces = [(idx[3 * i], idx[3 * i + 2], idx[3 * i + 1]) for i in range(len(idx) // 3)]
    mesh = bpy.data.meshes.new(f"{name}_{paint}")
    mesh.from_pydata(verts, [], faces)
    mesh.normals_split_custom_set_from_vertices([(-nor[3 * i], -nor[3 * i + 2], nor[3 * i + 1]) for i in range(n)])
    colors = []
    flats = []
    for entry in d["palette"]:
        kind = entry["name"].split(".", 1)[0]
        colors.append((*paint_color(entry, paint), GLINT.get(kind, 0.0)))
        flats.append(1.0 if kind in FLAT else 0.0)
    col = mesh.color_attributes.new("Col", "FLOAT_COLOR", "POINT")
    flat = mesh.attributes.new("Flat", "FLOAT", "POINT")
    vc = d["colors"]
    col.data.foreach_set("color", [c for i in range(n) for c in colors[vc[i]]])
    flat.data.foreach_set("value", [flats[vc[i]] for i in range(n)])
    hull = hull_of(mesh)
    _cache[key] = (mesh, hull)
    return mesh, hull


def hull_of(mesh):
    """Inverted hull with unit offset stored as a shape: the outline object scales it by the picture's ink width."""
    bm = bmesh.new()
    bm.from_mesh(mesh)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0006)
    bm.normal_update()
    normals = [v.normal.copy() for v in bm.verts]
    hull = bpy.data.meshes.new(mesh.name + "_hull")
    bm.to_mesh(hull)
    bm.free()
    hull.attributes.new("Off", "FLOAT_VECTOR", "POINT").data.foreach_set("vector", [c for nv in normals for c in nv])
    return hull


class Stage:
    """Objects of the current picture."""

    def __init__(self, scene, toon, ink):
        self.scene, self.toon, self.ink = scene, toon, ink
        self.objects = []
        self.meshes = []

    def place(self, name, pos=(0, 0, 0), rot=0.0, scale=1.0, paint=None, width=0.02, tilt=(0.0, 0.0)):
        mesh, hull = mesh_of(name, paint)
        rotation = (math.radians(tilt[0]), math.radians(tilt[1]), math.radians(rot))
        obj = bpy.data.objects.new(name, mesh)
        obj.data.materials.clear()
        obj.data.materials.append(self.toon)
        obj.location, obj.rotation_euler, obj.scale = pos, rotation, (scale, scale, scale)
        self.scene.collection.objects.link(obj)
        self.objects.append(obj)
        if width > 0:
            self.outline(hull, width / scale, pos, rotation, scale)
        return obj

    def outline(self, hull, width, pos, rotation, scale):
        m = hull.copy()
        off = m.attributes["Off"].data
        vectors = [0.0] * (len(m.vertices) * 3)
        off.foreach_get("vector", vectors)
        co = [0.0] * (len(m.vertices) * 3)
        m.vertices.foreach_get("co", co)
        m.vertices.foreach_set("co", [co[i] + vectors[i] * width for i in range(len(co))])
        m.flip_normals()
        m.materials.clear()
        m.materials.append(self.ink)
        o = bpy.data.objects.new("hull", m)
        o.location, o.rotation_euler, o.scale = pos, rotation, (scale, scale, scale)
        if hasattr(o, "visible_shadow"):
            o.visible_shadow = False
        self.scene.collection.objects.link(o)
        self.objects.append(o)
        self.meshes.append(m)

    def flat(self, geometry, hex_rgb, kind="paper", transform=None, width=0.0):
        verts, faces = geometry
        if transform:
            verts = [transform(v) for v in verts]
        mesh = bpy.data.meshes.new("flat")
        mesh.from_pydata(verts, [], faces)
        mesh.update()
        mesh.polygons.foreach_set("use_smooth", [True] * len(mesh.polygons))
        mesh.set_sharp_from_angle(angle=math.radians(33))
        c = (*lin(hex_rgb), GLINT.get(kind, 0.0))
        mesh.color_attributes.new("Col", "FLOAT_COLOR", "POINT").data.foreach_set("color", list(c) * len(verts))
        mesh.attributes.new("Flat", "FLOAT", "POINT").data.foreach_set("value", [1.0 if kind in FLAT else 0.0] * len(verts))
        mesh.materials.append(self.toon)
        o = bpy.data.objects.new("flat", mesh)
        self.scene.collection.objects.link(o)
        self.objects.append(o)
        self.meshes.append(mesh)
        if width > 0:
            hull = hull_of(mesh)
            self.outline(hull, width, (0, 0, 0), (0, 0, 0), 1.0)
            self.meshes.append(hull)
        return o

    def ground(self, hex_rgb, size=400.0):
        return self.flat(([(-size, -size, 0), (size, -size, 0), (size, size, 0), (-size, size, 0)], [(0, 1, 2, 3)]), hex_rgb)

    def clear(self):
        for o in self.objects:
            bpy.data.objects.remove(o)
        for m in self.meshes:
            if m.users == 0:
                bpy.data.meshes.remove(m)
        self.objects, self.meshes = [], []


def ortho(cam, target, yaw, pitch, scale, distance=30.0):
    cam.data.type = "ORTHO"
    cam.data.ortho_scale = scale
    cam.data.clip_end = 200.0
    look(cam, target, yaw, pitch, distance)


def perspective(cam, target, yaw, pitch, distance, lens):
    cam.data.type = "PERSP"
    cam.data.lens = lens
    cam.data.sensor_fit = "VERTICAL"
    cam.data.clip_end = 300.0
    look(cam, target, yaw, pitch, distance)


def look(cam, target, yaw, pitch, distance):
    a, p = math.radians(yaw), math.radians(pitch)
    d = Vector((math.sin(a) * math.cos(p), -math.cos(a) * math.cos(p), math.sin(p)))
    cam.location = Vector(target) + d * distance
    cam.rotation_euler = (-d).to_track_quat("-Z", "Y").to_euler()


def render(scene, path, w, h):
    scene.render.resolution_x, scene.render.resolution_y = w, h
    scene.render.resolution_percentage = 100
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)


# --- sheets: tiles rendered one by one, then laid out in a grid ----------------------------------------------------

def compose(tiles, cols, tile_w, tile_h, out_path, gap=24, bg=PAPER):
    import numpy as np
    rows = (len(tiles) + cols - 1) // cols
    W, H = cols * tile_w + (cols + 1) * gap, rows * tile_h + (rows + 1) * gap
    r, g_, b = (int(bg[i:i + 2], 16) / 255.0 for i in (1, 3, 5))
    canvas = np.empty((H, W, 4), dtype=np.float32)
    canvas[:] = (r, g_, b, 1.0)
    for i, path in enumerate(tiles):
        if path is None:
            continue
        img = bpy.data.images.load(path)
        px = np.array(img.pixels[:], dtype=np.float32).reshape(img.size[1], img.size[0], 4)
        row, col = divmod(i, cols)
        y0 = H - (row + 1) * (tile_h + gap)  # pixels are bottom-up
        x0 = gap + col * (tile_w + gap)
        canvas[y0:y0 + tile_h, x0:x0 + tile_w] = px
        bpy.data.images.remove(img)
    out = bpy.data.images.new("sheet", W, H)
    out.pixels.foreach_set(canvas.ravel())
    out.filepath_raw = out_path
    out.file_format = "PNG"
    out.save()
    bpy.data.images.remove(out)
    print(f"[render] {os.path.relpath(out_path, ROOT)} {W}x{H}")


# --- pictures -------------------------------------------------------------------------------------------------------

def villains(scene, stage, cam):
    size = (680, 560)
    for key, label in (("heap", "a"), ("vulture", "b"), ("dumpster", "c")):
        tiles = []
        for i, (mood, k) in enumerate((("angry", 1.0), ("worried", 0.75), ("defeated", 0.56))):
            stage.ground(PAPER)
            if key == "heap":
                stage.place(f"villain_heap_{mood}", scale=k, width=0.028)
            elif key == "dumpster":
                stage.place("heap_plain", pos=(1.0, 1.5, 0), scale=k * 0.95, width=0.028)
                stage.place(f"villain_dumpster_{mood}", pos=(-0.55, -0.4, 0), rot=12, scale=0.9, width=0.028)
            else:
                stage.place("heap_plain", pos=(0, 0.4, 0), scale=k * 1.15, width=0.028)
                top = 1.05 * k * 1.15 if mood != "defeated" else 0.0
                pos = (0, 0.25, top) if mood != "defeated" else (-0.9, -0.5, 0)
                stage.place(f"villain_vulture_{mood}", pos=pos, rot=-10, scale=0.95, width=0.026)
            ortho(cam, (0.15, 0, 1.1), 14, 10, 4.9)
            path = os.path.join(TILES, f"villain_{key}_{i}.png")
            render(scene, path, *size)
            stage.clear()
            tiles.append(path)
        compose(tiles, 3, *size, os.path.join(OUT, f"vilao-{label}.png"))


def machines(scene, stage, cam):
    size = (460, 460)
    tiles = []
    rows = [("funnel", (0.1, 0, 1.0), 3.5), ("belt", (0.1, 0, 0.45), 3.3), ("crusher", (0.1, 0, 0.78), 3.0), ("press", (0.1, 0, 1.05), 3.3)]
    for kind, target, scale in rows:
        for tier in range(4):
            stage.ground(PAPER)
            stage.place(f"{kind}_t{tier}", rot=-28, width=0.016)
            ortho(cam, target, 0, 26, scale)
            path = os.path.join(TILES, f"{kind}_{tier}.png")
            render(scene, path, *size)
            stage.clear()
            tiles.append(path)
    compose(tiles, 4, *size, os.path.join(OUT, "maquinas.png"))


def bibopzis(scene, stage, cam):
    size = (420, 500)
    tiles = []
    for kind, paint in (("obra", "obra"), ("bone", "reciclagem"), ("lanterna", "uva"), ("jardineiro", "tomate")):
        stage.ground(PAPER)
        stage.place(f"hat_{kind}", rot=-22, paint=paint, width=0.014)
        ortho(cam, (0.12, 0, 0.66), 0, 12, 1.95)
        path = os.path.join(TILES, f"hat_{kind}.png")
        render(scene, path, *size)
        stage.clear()
        tiles.append(path)
    for paint in PAINTS:
        stage.ground(PAPER)
        stage.place("paint_can", rot=-15, scale=1.6, paint=paint, width=0.014)
        ortho(cam, (0.15, 0, 0.42), 0, 16, 1.95)
        path = os.path.join(TILES, f"paint_{paint}.png")
        render(scene, path, *size)
        stage.clear()
        tiles.append(path)
    compose(tiles, 4, *size, os.path.join(OUT, "bibopzis-chapeus-pinturas.png"))


def items(scene, stage, cam):
    stage.ground(PAPER)
    stage.place("items", rot=0, width=0.012)
    ortho(cam, (0.05, 0, 0.2), 0, 22, 3.2)
    path = os.path.join(OUT, "itens-da-linha.png")
    render(scene, path, 1400, 420)
    stage.clear()


LINE = [("funnel_t1", (0, 2.2, 0), 0, 1.0), ("belt_t1", (0, 0.45, 0), 90, 1.0), ("crusher_t1", (0, -1.35, 0), 0, 1.0),
        ("press_t1", (0, -3.05, 0), 0, 1.0)]


def terrain(scene, stage, cam, sun, kind):
    if kind == "before":
        world(scene, "#E9CFA3", "#C9C4B6", 0.06)
        aim_sun(sun, (0.55, 0.35, -0.75))
    else:
        world(scene, "#CDEBF2", "#6FB4E3", 0.07)
        aim_sun(sun, (0.5, 0.4, -0.8))
    stage.place(f"ground_{kind}", width=0.03)
    stage.place(f"scenery_{kind}", width=0.025)
    for name, pos, rot, k in LINE:
        stage.place(name, pos=pos, rot=rot, scale=k, width=0.02)
    if kind == "before":
        stage.place("villain_heap_angry", pos=(0, 5.6, 0), rot=0, scale=1.05, width=0.03)
    perspective(cam, (0, 0.2, 0.3), 0, 46, 20.5, 38)
    render(scene, os.path.join(OUT, f"terreno-{'antes' if kind == 'before' else 'depois'}.png"), 900, 1600)
    stage.clear()


def check_font():
    import hashlib
    if not FONT or not os.path.isfile(FONT):
        raise SystemExit("IR_FONT must point to Baloo2-ExtraBold.ttf (SIL OFL 1.1)")
    with open(FONT, "rb") as f:
        digest = hashlib.sha256(f.read()).hexdigest()
    if digest != FONT_SHA256:
        raise SystemExit(f"IR_FONT is not the registered Baloo 2 ExtraBold (sha256 {digest})")


def text_mesh(text, size, offset=0.0):
    font = bpy.data.fonts.load(FONT, check_existing=True)
    curve = bpy.data.curves.new("t", "FONT")
    curve.body = text
    curve.font = font
    curve.size = size
    curve.offset = offset
    curve.align_x = "CENTER"
    curve.align_y = "CENTER"
    tmp = bpy.data.objects.new("t", curve)
    bpy.context.scene.collection.objects.link(tmp)
    dg = bpy.context.evaluated_depsgraph_get()
    mesh = bpy.data.meshes.new_from_object(tmp.evaluated_get(dg))
    bpy.data.objects.remove(tmp)
    bpy.data.curves.remove(curve)
    verts = [tuple(v.co) for v in mesh.vertices]
    faces = [tuple(p.vertices) for p in mesh.polygons]
    bpy.data.meshes.remove(mesh)
    return verts, faces


def ui(scene, stage, cam, sun):
    """The font in its three sizes (white or gold with an ink outline and a drop shadow) on the kit's kinds of interface
    pieces: flat faces, a darker step under buttons and the ink line around them (guide, section 5)."""
    check_font()
    at = lambda x, z, depth: g.xform(pos=(x, depth, z), rot=(90, 0, 0))  # flat pieces stand in the x-z plane
    box = lambda x, z, hw, hh, depth: (g.rounded_rect(hw, hh, hh), g.xform(pos=(x, depth, z), rot=(90, 0, 0)))

    def label(text, x, z, size, fill="#FFFFFF", depth=0.0):
        o = size * 0.1
        stage.flat(text_mesh(text, size, o * 1.15), INK, "ink", at(x + size * 0.04, z - size * 0.06, depth + 0.03))
        stage.flat(text_mesh(text, size, o), INK, "ink", at(x, z, depth + 0.02))
        stage.flat(text_mesh(text, size), fill, "glow", at(x, z, depth))

    def piece(x, z, hw, hh, face, step=None, depth=0.3):
        b = 0.035
        geo, t = box(x, z - (0.03 if step else 0.0), hw + b, hh + b + (0.03 if step else 0.0), depth + 0.08)
        stage.flat(geo, INK, "ink", t)
        if step:
            geo, t = box(x, z - 0.06, hw, hh, depth + 0.04)
            stage.flat(geo, step, "glow", t)
        geo, t = box(x, z, hw, hh, depth)
        stage.flat(geo, face, "glow", t)

    def coin(x, z, r, depth=0.2):
        stage.flat(g.lathe([(r + 0.03, 0.0), (0.0, 0.0)], 32), INK, "ink", g.xform(pos=(x, depth + 0.05, z), rot=(90, 0, 0)))
        stage.flat(g.lathe([(r, 0.0), (0.0, 0.0)], 32), "#FFC23A", "glow", g.xform(pos=(x, depth, z), rot=(90, 0, 0)))
        stage.flat(g.lathe([(r * 0.62, 0.0), (0.0, 0.0)], 32), "#F29A2E", "glow", g.xform(pos=(x, depth - 0.01, z), rot=(90, 0, 0)))
        stage.flat(g.lathe([(r * 0.18, 0.0), (0.0, 0.0)], 16), "#FFE9A6", "glow", g.xform(pos=(x - r * 0.42, depth - 0.02, z + r * 0.42), rot=(90, 0, 0)))

    stage.flat(([(-9, 1.5, -9), (9, 1.5, -9), (9, 1.5, 9), (-9, 1.5, 9)], [(0, 1, 2, 3)]), "#D7E4EA", "glow")
    # 1. the gain number (largest size; gold is for prizes only)
    coin(-0.95, 2.38, 0.26)
    label("+1.250", 0.25, 2.38, 0.62, fill="#FFD23F")
    # 2. the money capsule (middle size on a dark ink pill)
    piece(0.0, 1.5, 1.05, 0.2, "#2E2740")
    coin(-0.8, 1.5, 0.15, depth=0.1)
    label("12.480", 0.15, 1.5, 0.3, depth=0.0)
    # 3. the "terreno limpo" bar (smallest size)
    label("TERRENO LIMPO 42%", 0.0, 0.95, 0.18)
    piece(0.0, 0.68, 1.45, 0.1, "#2E2740")
    geo, t = box(-0.78, 0.68, 0.6, 0.07, 0.2)
    stage.flat(geo, "#52C275", "glow", t)
    geo, t = box(-0.9, 0.715, 0.42, 0.018, 0.15)
    stage.flat(geo, "#8FE0A6", "glow", t)
    # 4. buttons: the main action (green) and the rewarded ad (gold = prize)
    piece(-0.55, 0.0, 0.92, 0.24, "#3DBE6B", step="#2B8A4E")
    label("MELHORAR", -0.55, 0.01, 0.3, depth=0.1)
    piece(1.12, 0.0, 0.62, 0.24, "#FFC23A", step="#C98A1E")
    label("2x GANHO", 1.12, 0.01, 0.26, depth=0.1)
    ortho(cam, (0.05, 0, 1.15), 0, 0, 3.9)
    render(scene, os.path.join(OUT, "fonte-e-interface.png"), 1100, 1000)
    stage.clear()


def main():
    only = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    os.makedirs(OUT, exist_ok=True)
    os.makedirs(TILES, exist_ok=True)
    scene, sun, cam = setup()
    toon, ink = toon_material(), ink_material()
    stage = Stage(scene, toon, ink)
    world(scene, PAPER)
    aim_sun(sun, (0.42, 0.45, -0.88))
    jobs = {
        "villains": lambda: villains(scene, stage, cam),
        "machines": lambda: machines(scene, stage, cam),
        "bibopzis": lambda: bibopzis(scene, stage, cam),
        "items": lambda: items(scene, stage, cam),
        "before": lambda: terrain(scene, stage, cam, sun, "before"),
        "after": lambda: terrain(scene, stage, cam, sun, "after"),
        "ui": lambda: ui(scene, stage, cam, sun),
    }
    for name, job in jobs.items():
        if only and name not in only:
            continue
        job()
        if name not in ("before", "after", "ui"):
            continue
        world(scene, PAPER)
        aim_sun(sun, (0.42, 0.45, -0.88))
    print("[render] done")


if __name__ == "__main__":
    try:
        main()
    except Exception as e:  # noqa: BLE001
        import traceback
        traceback.print_exc()
        print(f"[render] FAILED: {e}")
        sys.stdout.flush()
        os._exit(1)
