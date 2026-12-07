"""Models of the art sheet (IR.2, decision D1): every model the sheet shows, built in plain Python and written as the kit's
simple-mesh data (kit Tools~/blender/simple_mesh.py), so the sheet's pictures come from the studio's model factory.

Run (Git Bash, from the repository root):
  ../studiokit/com.jungledegree.studiokit/Tools~/blender/run.sh Tools/blender/ficha_models.py C:/temp/idlerecycling/ficha/models "[ficha]"
Writes one JSON per model into IR_FICHA_OUT (default C:/temp/idlerecycling/ficha/models); ficha_render.py turns them into
the sheet's pictures. These are proposals for the art sheet: the game's own models (IR.3) start from the approved ones.

Palette names carry the material: "<kind>.<label>", kind in plastic | metal | wood | paper | eye | ink | glow. Tinted
entries take the Bibopzi paint (body color), accent entries its second color.
"""

import math
import os
import sys

import bpy

HERE = os.path.dirname(os.path.abspath(__file__))
KIT = os.path.normpath(os.path.join(HERE, "..", "..", "..", "studiokit", "com.jungledegree.studiokit", "Tools~", "blender"))
sys.path.insert(0, KIT)
sys.path.insert(0, HERE)
import simple_mesh  # noqa: E402
import ir_geometry as g  # noqa: E402
from ir_geometry import Shape, xform, rbox, lathe, cylinder, sphere, torus, tube, blob  # noqa: E402

BLENDER = "5.3"
OUT = os.environ.get("IR_FICHA_OUT", "C:/temp/idlerecycling/ficha/models")
SHARP_DEGREES = 33.0

# Shared colors (sRGB hex, the sheet's values).
INK_INNER = "#221C2B"
EYE_WHITE = "#F7F3EA"
PUPIL = "#241D2E"
TOOTH = "#EFE8D6"


class Palette:
    def __init__(self):
        self.entries = []
        self.index = {}

    def add(self, name, hex_rgb, tint=False, accent=False):
        if name in self.index:
            return self.index[name]
        self.index[name] = len(self.entries)
        self.entries.append(simple_mesh.palette_entry(name, hex_rgb, tint, accent=accent))
        return self.index[name]


# --- faces ----------------------------------------------------------------------------------------------------------

def add_face(s, pal, *, center, spacing, eye, mood, brow_part, mouth=None, look=(0.0, 0.0), lid_part=None,
             facing=(0.0, -1.0)):
    """Two big eyes with a shine, brows that tell the mood and an optional mouth.
    center = point on the face between the eyes; the face looks along `facing` (x, y) in the ground plane."""
    white = pal.add("eye.white", EYE_WHITE)
    pupil = pal.add("eye.pupil", PUPIL)
    shine = pal.add("eye.shine", "#FFFFFF")
    yaw = math.degrees(math.atan2(facing[0], -facing[1]))
    place = xform(pos=center, rot=(0.0, 0.0, yaw))
    for side in (-1.0, 1.0):
        ex = side * spacing
        s.add(sphere(eye, 18, 10), white, g.chain(xform(pos=(ex, 0.0, 0.0), scale=(0.95, 0.5, 1.12)), place))
        px = ex + look[0] * eye * 0.35 - side * eye * 0.08
        pz = look[1] * eye * 0.35
        s.add(sphere(eye * 0.5, 14, 8), pupil, g.chain(xform(pos=(px, -eye * 0.42, pz), scale=(1.0, 0.45, 1.15)), place))
        s.add(sphere(eye * 0.16, 10, 6), shine, g.chain(xform(pos=(px - eye * 0.14, -eye * 0.62, pz + eye * 0.2)), place))
        if mood == "defeated" and lid_part is not None:
            s.add(rbox(eye * 1.02, eye * 0.42, eye * 0.5, r=eye * 0.2), lid_part,
                  g.chain(xform(pos=(ex, -eye * 0.12, eye * 0.52), rot=(0.0, side * 8.0, 0.0)), place))
        tilt = {"angry": -24.0, "worried": 22.0, "defeated": 10.0}[mood] * side
        lift = {"angry": 0.88, "worried": 1.32, "defeated": 1.1}[mood]
        s.add(rbox(eye * 0.95, eye * 0.2, eye * 0.2, r=eye * 0.08), brow_part,
              g.chain(xform(pos=(ex, -eye * 0.4, eye * lift), rot=(0.0, tilt, 0.0)), place))
    if mouth:
        inner = pal.add("ink.mouth", INK_INNER)
        tooth = pal.add("eye.tooth", TOOTH)
        mz, mw, mh = mouth
        shape = {"angry": (mw, mh * 0.55), "worried": (mw * 0.6, mh * 0.75), "defeated": (mw * 0.45, mh)}[mood]
        s.add(rbox(shape[0], eye * 0.25, shape[1], r=min(shape) * 0.45), inner,
              g.chain(xform(pos=(0.0, -eye * 0.05, mz)), place))
        count = {"angry": 6, "worried": 4, "defeated": 3}[mood]
        tw = shape[0] * 1.6 / count
        s.add(g.wedge_teeth(count, tw * 0.75, shape[1] * 0.55, eye * 0.12, tw), tooth,
              g.chain(xform(pos=(0.0, -eye * 0.24, mz + shape[1] * 0.92)), place))
        if mood == "angry":
            s.add(g.wedge_teeth(count - 2, tw * 0.6, shape[1] * 0.4, eye * 0.12, tw * 1.2), tooth,
                  g.chain(xform(pos=(0.0, -eye * 0.24, mz - shape[1] * 0.92), rot=(0.0, 180.0, 0.0)), place))
    return s


# --- junk bits (shared by the villains and the scenery) ------------------------------------------------------------

def tire(s, part, hub, transform, size=1.0):
    s.add(torus(0.22 * size, 0.09 * size, 22, 10), part, transform)
    s.add(cylinder(0.12 * size, 0.06 * size, 0.015, 14), hub, g.chain(xform(pos=(0, 0, -0.03 * size)), transform))


def can(s, body, rim, transform, size=1.0, crushed=0.0):
    k = size
    prof = [(0.07 * k, 0.0), (0.09 * k, 0.015 * k), (0.09 * k, 0.2 * k), (0.075 * k, 0.225 * k)]
    s.add(lathe(prof, 14), body, g.chain(xform(scale=(1.0, 1.0 - crushed, 1.0)), transform))
    s.add(cylinder(0.08 * k, 0.03 * k, 0.008, 14), rim, g.chain(xform(pos=(0, 0, 0.215 * k), scale=(1.0, 1.0 - crushed, 1.0)), transform))


def bottle(s, body, cap, transform, size=1.0):
    k = size
    prof = [(0.07 * k, 0.0), (0.09 * k, 0.02 * k), (0.09 * k, 0.2 * k), (0.07 * k, 0.26 * k), (0.035 * k, 0.31 * k),
            (0.035 * k, 0.34 * k)]
    s.add(lathe(prof, 14), body, transform)
    s.add(cylinder(0.042 * k, 0.05 * k, 0.01, 12), cap, g.chain(xform(pos=(0, 0, 0.335 * k)), transform))


def plank(s, part, transform, length=0.7, width=0.13, thick=0.035):
    s.add(rbox(length / 2, width / 2, thick / 2, r=thick * 0.35, inner=1), part, transform)


def junk_pal(pal):
    return {
        "tire": pal.add("plastic.tire", "#2F2E37"),
        "hub": pal.add("metal.hub", "#9AA7B2"),
        "can": pal.add("metal.can", "#C8564A"),
        "rim": pal.add("metal.rim", "#C9D3DA"),
        "bottle": pal.add("plastic.bottle", "#6FB89C"),
        "cap": pal.add("plastic.cap", "#3F7CC4"),
        "plank": pal.add("wood.plank", "#A07A52"),
        "bag": pal.add("plastic.bag", "#4A4560"),
        "box": pal.add("paper.box", "#C49A64"),
    }


def junk_scatter(s, j, seed, mounds, count, size=1.0, avoid=None):
    """Junk half-buried in a heap's surface, sticking outwards. mounds = [(center, radii)] ellipsoids that make the heap;
    avoid(direction) -> True keeps a direction clear (the villain's face)."""
    import random
    rng = random.Random(seed)
    placed = 0
    tries = 0
    while placed < count and tries < count * 20:
        tries += 1
        center, radii = mounds[rng.randrange(len(mounds))]
        d = g.vnorm((rng.uniform(-1, 1), rng.uniform(-1, 1), rng.uniform(0.05, 1.0)))
        if avoid and avoid(d):
            continue
        pos = (center[0] + d[0] * radii[0] * 0.93, center[1] + d[1] * radii[1] * 0.93, center[2] + d[2] * radii[2] * 0.93)
        if pos[2] < 0.08:
            continue
        theta = math.degrees(math.acos(max(-1.0, min(1.0, d[2]))))
        phi = math.degrees(math.atan2(d[1], d[0]))
        out = xform(pos=pos, rot=(rng.uniform(-25, 25), theta + rng.uniform(-20, 20), phi))
        k = size * rng.uniform(1.1, 1.6)
        kind = placed % 6
        if kind == 0:
            tire(s, j["tire"], j["hub"], g.chain(xform(rot=(rng.uniform(40, 80), 0, 0)), out), k * 0.85)
        elif kind == 1:
            can(s, j["can"], j["rim"], g.chain(xform(pos=(-0.1 * k, 0, 0.02), rot=(0, 78, 0)), out), k, crushed=rng.uniform(0.0, 0.35))
        elif kind == 2:
            bottle(s, j["bottle"], j["cap"], g.chain(xform(pos=(0, 0, -0.08 * k)), out), k)
        elif kind == 3:
            plank(s, j["plank"], g.chain(xform(rot=(0, rng.uniform(55, 80), 0)), out), 0.75 * k)
        elif kind == 4:
            s.add(rbox(0.16 * k, 0.13 * k, 0.12 * k, r=0.02, inner=1), j["box"], g.chain(xform(rot=(0, 0, rng.uniform(0, 90))), out))
        else:
            s.add(blob(0.16 * k, seed * 31 + placed, 0.18, 2, scale=(1.0, 0.9, 0.8)), j["bag"], out)
        placed += 1


# --- villain A: the heap is the villain ("Montao") -----------------------------------------------------------------

def villain_heap(mood):
    pal = Palette()
    body = pal.add("paper.heap", "#5A6870")
    dark = pal.add("paper.heapdark", "#3F4A54")
    cone = pal.add("plastic.cone", "#FF7A2F")
    stripe = pal.add("plastic.conestripe", "#F7F3EA")
    j = junk_pal(pal)
    s = Shape()
    s.add(blob(1.0, 11, 0.1, 3, scale=(1.35, 1.0, 0.95), flat_bottom=-0.6), body, xform(pos=(0, 0, 0.57)))
    s.add(blob(0.62, 12, 0.12, 3, scale=(1.0, 0.95, 0.9)), body, xform(pos=(0.05, 0.05, 1.25)))
    junk_scatter(s, j, 5, [((0, 0, 0.57), (1.35, 1.0, 0.95)), ((0.05, 0.05, 1.25), (0.62, 0.59, 0.56))], 30,
                 avoid=lambda d: (d[1] < -0.35 and abs(d[0]) < 0.75) or d[2] > 0.92)
    # arms: junk pipes ending in lumpy fists
    hands = {"angry": [(-1.55, -0.45, 1.55), (1.6, -0.5, 1.45)],
             "worried": [(-0.72, -0.35, 1.85), (0.78, -0.3, 1.8)],
             "defeated": [(-1.7, -0.5, 0.12), (1.75, -0.45, 0.12)]}[mood]
    for side, hand in zip((-1.0, 1.0), hands):
        shoulder = (side * 1.15, -0.15, 0.85)
        elbow = (side * 1.55, -0.35, (shoulder[2] + hand[2]) / 2 + (0.2 if mood == "angry" else 0.0))
        s.add(tube([shoulder, elbow, hand], 0.17, 12, radius_end=0.14), dark)
        s.add(blob(0.27, 40 + int(side), 0.1, 2, scale=(1.1, 0.85, 1.0)), body, xform(pos=hand))  # mitten
        s.add(blob(0.11, 50 + int(side), 0.1, 2), body, xform(pos=(hand[0] - side * 0.22, hand[1] - 0.12, hand[2] + 0.12)))  # thumb
    add_face(s, pal, center=(0.05, -0.98, 1.22), spacing=0.3, eye=0.24, mood=mood, brow_part=dark,
             mouth=(-0.5, 0.46, 0.22), look={"angry": (0, -0.3), "worried": (0.2, 0.4), "defeated": (0, -0.6)}[mood],
             lid_part=body)
    # warm accent: a traffic cone worn as a hat (falls off when beaten)
    hat = {"angry": xform(pos=(0.1, 0.05, 1.78), rot=(0, 8, 0)),
           "worried": xform(pos=(0.2, 0.05, 1.74), rot=(-10, 22, 0)),
           "defeated": xform(pos=(1.55, -0.6, 0.18), rot=(0, 82, 30))}[mood]
    s.add(rbox(0.3, 0.3, 0.04, r=0.02), cone, hat)
    s.add(lathe([(0.21, 0.04), (0.05, 0.62), (0.0, 0.64)], 18, cap_top=False), cone, hat)
    s.add(lathe([(0.165, 0.18), (0.168, 0.2), (0.122, 0.33), (0.118, 0.31)], 18, cap_bottom=False, cap_top=False), stripe, hat)
    return s, pal, {"height": 2.4}


# --- villain B: the dumpster that spits the junk ("Cacambao") ------------------------------------------------------

def villain_dumpster(mood):
    pal = Palette()
    body = pal.add("metal.dumpster", "#2F6658")
    lid_c = pal.add("metal.lid", "#3A7A6A")
    inner = pal.add("ink.inner", INK_INNER)
    rust = pal.add("metal.rust", "#8C5A3E")
    pipe = pal.add("metal.pipe", "#5D6B75")
    glow = pal.add("glow.eye", "#FFB43B")
    pupil = pal.add("eye.pupil", PUPIL)
    tooth = pal.add("eye.tooth", TOOTH)
    j = junk_pal(pal)
    s = Shape()
    top = 1.32
    s.add(rbox(0.9, 0.62, 0.58, r=0.07, inner=3, taper=lambda f: (0.86 + 0.14 * f, 0.88 + 0.12 * f)), body,
          xform(pos=(0, 0, 0.74)))
    s.add(rbox(0.8, 0.52, 0.05, r=0.02), inner, xform(pos=(0, 0, top - 0.02)))
    for x in (-0.55, 0.0, 0.55):  # ribs
        s.add(rbox(0.05, 0.66, 0.5, r=0.02, inner=2, taper=lambda f: (1.0, 0.88 + 0.12 * f)), body, xform(pos=(x, 0, 0.76)))
    s.add(rbox(0.22, 0.03, 0.16, r=0.02), rust, xform(pos=(-0.32, -0.64, 0.55), rot=(0, 12, 0)))
    s.add(rbox(0.16, 0.03, 0.11, r=0.02), rust, xform(pos=(0.5, -0.64, 0.95), rot=(0, -8, 0)))
    for x in (-0.7, 0.7):
        for y in (-0.42, 0.42):
            s.add(torus(0.1, 0.045, 16, 8), j["tire"], xform(pos=(x, y, 0.13), rot=(90, 0, 0)))
            s.add(rbox(0.06, 0.06, 0.07, r=0.015), pipe, xform(pos=(x, y, 0.2)))
    # glowing eyes deep in the dark mouth
    lid_angle = {"angry": 16.0, "worried": 58.0, "defeated": 13.0}[mood]
    eye_z = top + {"angry": 0.07, "worried": 0.14, "defeated": 0.06}[mood]
    for side in (-1.0, 1.0):
        e = xform(pos=(side * 0.3, -0.38, eye_z), scale=(1.0, 0.6, {"angry": 0.55, "worried": 1.0, "defeated": 0.5}[mood]))
        s.add(sphere(0.17, 16, 8), glow, e)
        s.add(sphere(0.07, 12, 6), pupil, g.chain(xform(pos=(side * -0.03, -0.12, -0.01), scale=(0.6, 0.6, 1.5)), e))
    # lid hinged at the back: it is the brow
    hinge = xform(pos=(0, 0.62, top + 0.02), rot=(-lid_angle, 0, {"angry": 0.0, "worried": -4.0, "defeated": 3.0}[mood]))
    s.add(rbox(0.95, 0.66, 0.05, r=0.025, inner=2), lid_c, g.chain(xform(pos=(0, -0.66, 0.03)), hinge))
    s.add(rbox(0.95, 0.05, 0.07, r=0.025), lid_c, g.chain(xform(pos=(0, -1.3, 0.0)), hinge))
    s.add(g.wedge_teeth(7, 0.11, 0.16, 0.05, 0.25), tooth, g.chain(xform(pos=(0, -1.26, -0.06)), hinge))
    # lower teeth on the front rim
    s.add(g.wedge_teeth(6, 0.09, 0.12, 0.05, 0.26), tooth, xform(pos=(0, -0.55, top - 0.02), rot=(0, 180, 0)))
    # arms: bent pipes with three-finger claws
    hands = {"angry": [(-1.45, -0.55, 1.75), (1.4, -0.4, 0.5)],
             "worried": [(-0.75, -0.95, 1.6), (0.8, -0.95, 1.6)],
             "defeated": [(-1.35, -0.3, 0.1), (1.35, -0.3, 0.1)]}[mood]
    for side, hand in zip((-1.0, 1.0), hands):
        shoulder = (side * 0.88, -0.1, 0.9)
        elbow = (side * 1.3, -0.25, (shoulder[2] + hand[2]) / 2 + 0.15)
        s.add(tube([shoulder, elbow, hand], 0.08, 12), pipe)
        s.add(sphere(0.12, 12, 8), pipe, xform(pos=hand))
        for k in (-1, 0, 1):
            s.add(rbox(0.035, 0.035, 0.11, r=0.012, inner=2, taper=lambda f: (1.0 - 0.5 * f, 1.0 - 0.5 * f)), lid_c,
                  xform(pos=(hand[0] + side * 0.05, hand[1] + k * 0.07, hand[2] + 0.12), rot=(k * 20.0, side * 30.0, 0)))
    if mood == "angry":  # junk flying out of its mouth
        bottle(s, j["bottle"], j["cap"], xform(pos=(0.25, -0.2, top + 0.55), rot=(35, 20, 0)))
        can(s, j["can"], j["rim"], xform(pos=(-0.35, -0.1, top + 0.75), rot=(-40, 10, 0)))
    return s, pal, {"height": 2.0}


# --- villain C: the vulture baron who owns the dump ("Barao Urubu") ------------------------------------------------

def villain_vulture(mood):
    pal = Palette()
    feather = pal.add("plastic.feather", "#3B3352")
    feather_d = pal.add("plastic.featherdark", "#2B2540")
    ruff = pal.add("plastic.ruff", "#CFC6DD")
    head = pal.add("plastic.head", "#C46F6A")
    beak = pal.add("plastic.beak", "#FF9A3C")
    hat_c = pal.add("plastic.hat", "#262033")
    band = pal.add("plastic.band", "#FF6A3D")
    s = Shape()
    s.add(lathe([(0.0, 0.18), (0.34, 0.24), (0.5, 0.5), (0.52, 0.78), (0.42, 1.02), (0.22, 1.16), (0.0, 1.2)], 22,
                scale_xy=(1.0, 0.85)), feather)
    s.add(torus(0.3, 0.13, 22, 10), ruff, xform(pos=(0, 0, 1.12), scale=(1.0, 0.9, 1.0)))
    s.add(blob(0.12, 77, 0.3, 2, scale=(1.4, 1.0, 1.0)), ruff, xform(pos=(0, -0.3, 1.08)))
    hz = 1.42
    s.add(sphere(0.27, 18, 10), head, xform(pos=(0, -0.05, hz), scale=(1.0, 1.05, 0.95)))
    s.add(tube([(0, -0.25, hz + 0.02), (0, -0.42, hz - 0.01), (0, -0.52, hz - 0.08), (0, -0.5, hz - 0.18)], 0.085,
               12, radius_end=0.025), beak)
    add_face(s, pal, center=(0, -0.24, hz + 0.08), spacing=0.12, eye=0.1, mood=mood, brow_part=feather_d,
             look={"angry": (0, -0.3), "worried": (0, 0.5), "defeated": (0, -0.7)}[mood], lid_part=head)
    hat = {"angry": xform(pos=(0.03, -0.02, hz + 0.2), rot=(0, 8, 0)),
           "worried": xform(pos=(0.12, 0.05, hz + 0.24), rot=(-6, 28, 0)),
           "defeated": xform(pos=(0.75, -0.5, 0.04), rot=(0, 90, 20))}[mood]
    s.add(lathe([(0.32, 0.0), (0.33, 0.015), (0.31, 0.04), (0.2, 0.045)], 22, cap_top=True), hat_c, hat)
    s.add(lathe([(0.19, 0.04), (0.2, 0.12), (0.2, 0.34), (0.18, 0.36)], 22), hat_c, hat)
    s.add(lathe([(0.205, 0.06), (0.21, 0.08), (0.21, 0.13), (0.205, 0.15)], 22, cap_bottom=False, cap_top=False), band, hat)
    wings = {"angry": [((-0.5, 0, 0.75), (0, 25, 10)), ((0.62, -0.35, 1.05), (70, -60, -30))],
             "worried": [((-0.45, -0.15, 1.35), (20, 60, 20)), ((0.45, -0.15, 1.35), (20, -60, -20))],
             "defeated": [((-0.55, 0.05, 0.6), (0, 8, 5)), ((0.55, 0.05, 0.6), (0, -8, -5))]}[mood]
    for i, (pos, rot) in enumerate(wings):
        side = -1.0 if i == 0 else 1.0
        s.add(blob(0.5, 90 + i, 0.07, 2, scale=(0.3, 0.6, 1.0)), feather_d,
              g.chain(xform(pos=(0, 0.1, -0.3)), xform(pos=pos, rot=rot)))
        for k in range(3):  # feather tips
            s.add(rbox(0.07, 0.13, 0.22, r=0.03, inner=2, taper=lambda f: (1.0 - 0.6 * f, 1.0)), feather_d,
                  g.chain(xform(pos=(0, 0.25 - k * 0.15, -0.78)), xform(pos=pos, rot=rot)))
    s.add(rbox(0.22, 0.2, 0.08, r=0.04, inner=2, taper=lambda f: (1.0, 1.0)), feather_d,
          xform(pos=(0, 0.45, 0.3), rot=(-35, 0, 0)))
    for side in (-1.0, 1.0):  # talons gripping the heap
        s.add(tube([(side * 0.18, -0.05, 0.25), (side * 0.2, -0.1, 0.05)], 0.05, 10), beak)
        for k in (-1, 0, 1):
            s.add(tube([(side * 0.2, -0.1, 0.05), (side * 0.2 + k * 0.08, -0.24, 0.02)], 0.03, 8, radius_end=0.015), beak)
    return s, pal, {"height": 2.0}


def heap_plain(seed):
    """The pile next to villains B and C: an object, the villain is beside it."""
    pal = Palette()
    body = pal.add("paper.heap", "#5A6870")
    j = junk_pal(pal)
    s = Shape()
    s.add(blob(1.0, seed, 0.12, 3, scale=(1.45, 1.1, 0.75), flat_bottom=-0.6), body, xform(pos=(0, 0, 0.45)))
    junk_scatter(s, j, seed + 3, [((0, 0, 0.45), (1.45, 1.1, 0.75))], 34)
    return s, pal, {"height": 1.2}


# --- machines of the line -------------------------------------------------------------------------------------------

def machine_pal(pal, tier):
    wooden = tier == 0
    return {
        "body": pal.add("wood.body" if wooden else "metal.body", "#A9825A" if wooden else "#5E7F96"),
        "frame": pal.add("wood.frame" if wooden else "metal.frame", "#7A5A3C" if wooden else "#34475A"),
        "band": pal.add("metal.band", "#6E7C88"),
        "accent": pal.add("metal.accent", "#F2B33D"),
        "stripe": pal.add("metal.stripe", "#2B2C33"),
        "rubber": pal.add("plastic.rubber", "#2C2A33"),
        "steel": pal.add("metal.steel", "#A9B6C0"),
        "rivet": pal.add("metal.rivet", "#C9D3DA"),
        "lamp": pal.add("glow.lamp", "#FF8A3D"),
        "inner": pal.add("ink.inner", INK_INNER),
        "canvas": pal.add("paper.canvas", "#C9B48A"),
        "bale": pal.add("paper.bale", "#8FB27A"),
        "bale2": pal.add("paper.bale2", "#C98F5E"),
    }


def rivets_line(s, part, a, b, count, size=0.025):
    for i in range(count):
        t = i / (count - 1) if count > 1 else 0.5
        s.add(sphere(size, 8, 5), part, xform(pos=tuple(a[k] + (b[k] - a[k]) * t for k in range(3))))


def hazard_band(s, c, center, half_w, half_d, height, count):
    """Yellow and dark stripes around a box's front face."""
    w = 2 * half_w / count
    for i in range(count):
        part = c["accent"] if i % 2 == 0 else c["stripe"]
        x = center[0] - half_w + w * (i + 0.5)
        s.add(rbox(w / 2 * 1.02, 0.02, height / 2, r=0.006), part, xform(pos=(x, center[1] - half_d - 0.012, center[2]), rot=(0, 18, 0)))


def beacon(s, c, pos, k=1.0):
    s.add(cylinder(0.06 * k, 0.04 * k, 0.01, 14), c["stripe"], xform(pos=pos))
    s.add(lathe([(0.05 * k, 0.04 * k), (0.05 * k, 0.1 * k), (0.035 * k, 0.13 * k), (0.0, 0.14 * k)], 14), c["lamp"], xform(pos=pos))


def legs(s, part, half_x, half_y, height, thick, k=1.0):
    for x in (-half_x, half_x):
        for y in (-half_y, half_y):
            s.add(rbox(thick, thick, height / 2, r=thick * 0.3), part, xform(pos=(x, y, height / 2)))


def bale(s, c, pos, k=1.0, rot=0.0):
    t = xform(pos=pos, rot=(0, 0, rot))
    s.add(rbox(0.26 * k, 0.26 * k, 0.22 * k, r=0.04 * k, inner=2), c["bale"], g.chain(xform(pos=(0, 0, 0.22 * k)), t))
    for x in (-0.15, 0.0, 0.15):  # bits of colored junk pressed in
        s.add(rbox(0.06 * k, 0.02 * k, 0.04 * k, r=0.01), c["bale2"], g.chain(xform(pos=(x * k, -0.265 * k, (0.2 + x) * k), rot=(0, 30 * x / 0.15, 0)), t))
    for x in (-0.12, 0.12):  # straps
        s.add(rbox(0.025 * k, 0.275 * k, 0.235 * k, r=0.01, inner=1), c["accent"], g.chain(xform(pos=(x * k, 0, 0.22 * k)), t))


def funnel(tier):
    pal = Palette()
    c = machine_pal(pal, tier)
    s = Shape()
    k = [1.0, 1.15, 1.32, 1.5][tier]
    hw, hh, z0 = 0.5 * k, 0.36 * k, 0.75 * k
    legs(s, c["frame"], hw * 0.55, hw * 0.55, z0, 0.045 * k)
    s.add(cylinder(0.12 * k, 0.22 * k, 0.02, 16), c["frame"], xform(pos=(0, 0, z0 - 0.2 * k)))
    taper = lambda f: (0.42 + 0.58 * f, 0.42 + 0.58 * f)
    s.add(rbox(hw, hw, hh, r=0.05 * k, inner=3, taper=taper), c["body"], xform(pos=(0, 0, z0 + hh)))
    s.add(rbox(hw * 0.9, hw * 0.9, 0.03, r=0.01), c["inner"], xform(pos=(0, 0, z0 + 2 * hh - 0.005)))
    top = z0 + 2 * hh
    if tier == 0:
        for z in (z0 + hh * 0.6, z0 + hh * 1.5):  # metal straps around wooden planks
            f = (z - z0) / (2 * hh)
            sc = 0.42 + 0.58 * f
            s.add(rbox(hw * sc + 0.015, hw * sc + 0.015, 0.03, r=0.01), c["band"], xform(pos=(0, 0, z)))
        for x in (-0.6, -0.2, 0.2, 0.6):  # plank seams
            s.add(rbox(0.008, hw * 0.94 + 0.012, hh * 0.9, r=0.004, inner=2, taper=taper), c["frame"],
                  xform(pos=(x * hw * 0.7, 0, z0 + hh)))
        return s, pal, {"height": top}
    # metal models: a rim with rivets
    rim = 0.06 * k
    for side in (-1, 1):
        s.add(rbox(hw + rim, rim, rim * 0.8, r=rim * 0.3), c["frame"], xform(pos=(0, side * hw, top)))
        s.add(rbox(rim, hw + rim, rim * 0.8, r=rim * 0.3), c["frame"], xform(pos=(side * hw, 0, top)))
    rivets_line(s, c["rivet"], (-hw * 0.85, -hw - rim * 0.9, top), (hw * 0.85, -hw - rim * 0.9, top), 6 + tier * 2, 0.022 * k)
    if tier >= 2:
        hazard_band(s, c, (0, 0, z0 + hh * 1.2), hw * 0.78, hw * 0.78 + 0.01, 0.12 * k, 9)
        beacon(s, c, (hw, -hw, top + rim * 0.8), k)
        for x in (-0.07, 0.07):  # ladder on the right
            s.add(rbox(0.015, 0.015, top / 2, r=0.006), c["steel"], xform(pos=(hw + 0.1 * k, x * k, top / 2)))
        for z in range(5):
            s.add(rbox(0.012, 0.08 * k, 0.012, r=0.005), c["steel"], xform(pos=(hw + 0.1 * k, 0, 0.15 * k + z * top / 5.5)))
    if tier >= 3:
        for side in (-1, 1):  # shaker motors and a grill
            s.add(rbox(0.12 * k, 0.16 * k, 0.12 * k, r=0.03), c["frame"], xform(pos=(side * (hw * 0.75 + 0.1 * k), -0.05, z0 + hh * 0.6)))
            s.add(cylinder(0.07 * k, 0.1 * k, 0.015, 14), c["steel"], xform(pos=(side * (hw * 0.75 + 0.22 * k), -0.05, z0 + hh * 0.5), rot=(0, 90 * side, 0)))
        for x in (-0.5, 0.0, 0.5):
            s.add(rbox(0.012, hw * 0.92, 0.015, r=0.006), c["steel"], xform(pos=(x * hw, 0, top + 0.02)))
        beacon(s, c, (-hw, -hw, top + rim * 0.8), k)
    return s, pal, {"height": top}


def belt(tier, cleats=True):
    pal = Palette()
    c = machine_pal(pal, tier)
    s = Shape()
    k = [1.0, 1.15, 1.32, 1.5][tier]
    L, W, h = 0.85 * k, 0.24 * k, 0.42 * k
    side_part = c["body"]
    for y in (-W - 0.04 * k, W + 0.04 * k):
        s.add(rbox(L, 0.04 * k, 0.07 * k, r=0.02), side_part, xform(pos=(0, y, h)))
    for x in (-L * 0.85, L * 0.85):
        for y in (-W, W):
            s.add(rbox(0.035 * k, 0.035 * k, h / 2, r=0.012), c["frame"], xform(pos=(x, y, h / 2)))
    surface = c["canvas"] if tier == 0 else c["rubber"]
    s.add(rbox(L - 0.02, W, 0.035 * k, r=0.015, inner=2), surface, xform(pos=(0, 0, h + 0.03 * k)))
    for x in (-L, L):
        s.add(cylinder(0.075 * k, 2 * W + 0.02, 0.012, 18), c["steel"], xform(pos=(x, W + 0.01, h), rot=(90, 0, 0)))
    for i in range(7 if cleats else 0):  # cleats on the belt (the game draws its own, moving: stage_models.py)
        s.add(rbox(0.012 * k, W * 0.9, 0.012 * k, r=0.004), c["steel"] if tier else c["frame"],
              xform(pos=(-L * 0.8 + i * L * 1.6 / 6, 0, h + 0.07 * k)))
    if tier == 0:
        s.add(torus(0.1, 0.015, 18, 6), c["band"], xform(pos=(L + 0.05, -W - 0.12, h), rot=(90, 0, 0)))
        s.add(tube([(L + 0.05, -W - 0.12, h), (L + 0.05, -W - 0.2, h + 0.1)], 0.015, 8), c["band"])
        return s, pal, {"height": h}
    rivets_line(s, c["rivet"], (-L * 0.9, -W - 0.085 * k, h), (L * 0.9, -W - 0.085 * k, h), 8 + 2 * tier, 0.018 * k)
    if tier >= 2:
        for y in (-W - 0.04 * k, W + 0.04 * k):
            s.add(tube([(-L * 0.9, y, h + 0.07 * k), (-L * 0.9, y, h + 0.2 * k), (L * 0.9, y, h + 0.2 * k),
                        (L * 0.9, y, h + 0.07 * k)], 0.018 * k, 10), c["accent"])
        s.add(rbox(0.14 * k, 0.12 * k, 0.12 * k, r=0.03), c["frame"], xform(pos=(L * 0.7, W + 0.22 * k, h - 0.05 * k)))
        beacon(s, c, (L * 0.7, W + 0.22 * k, h + 0.07 * k), k * 0.8)
        hazard_band(s, c, (-L * 0.85, -W + 0.08, h), 0.06 * k, 0.12, 0.1 * k, 3)
    if tier >= 3:
        for i in range(3):  # arched hoops over the belt
            x = -L * 0.6 + i * L * 0.6
            s.add(tube([(x, -W - 0.04 * k, h + 0.2 * k)] + [(x, -W * math.cos(a), h + 0.2 * k + 0.18 * k * math.sin(a))
                       for a in [math.pi * t / 8 for t in range(1, 8)]] + [(x, W + 0.04 * k, h + 0.2 * k)], 0.02 * k, 8),
                  c["frame"])
    return s, pal, {"height": h}


def toothed_roller(s, c, pos, length, radius, teeth, rot_z=0.0):
    t = xform(pos=pos, rot=(90, 0, rot_z))
    s.add(cylinder(radius, length, 0.01, 16), c["steel"], g.chain(xform(pos=(0, 0, -length / 2)), t))
    for i in range(4):
        z = -length / 2 + length * (i + 0.5) / 4
        s.add(g.ring_of(rbox(0.025, 0.02, 0.025, r=0.008, inner=1), teeth, radius + 0.015, z,
                        phase=i * 15.0), c["rivet"], t)


CRUSHER_K = (1.0, 1.15, 1.32, 1.5)


def crusher_rollers(tier):
    """The crusher's toothed rollers on model `tier`: (centre, length, radius) each, its axle along y (front to back); one
    pair, two on the last model. The game turns them (stage_models.py writes one apart, PlayScene places it here)."""
    k = CRUSHER_K[tier]
    hd, top = 0.36 * k, 2 * 0.32 * k + 0.08 * k
    pairs = 2 if tier >= 3 else 1
    out = []
    for p in range(pairs):
        yoff = 0.0 if pairs == 1 else (-0.5 + p) * hd * 0.8
        for side in (-1, 1):
            out.append(((side * 0.13 * k, yoff, top - 0.02), hd * (1.4 if pairs == 1 else 0.7), 0.08 * k))
    return out


def crusher_gears(tier):
    """The last model's two side gears (their middles; the axle along x), turned by the game like the rollers."""
    k = CRUSHER_K[tier]
    hw, hd, hh = 0.42 * k, 0.36 * k, 0.32 * k
    return [(-hw - 0.05, side * hd * 0.45, hh + 0.08 * k) for side in (-1, 1)]


def crusher_gear(s, c, tier, pivot):
    """A side gear: a ring of teeth, its disc and the hub, around `pivot`."""
    k = CRUSHER_K[tier]
    x, y, z = pivot
    gear = g.ring_of(rbox(0.03, 0.025, 0.025, r=0.008), 10, 0.16 * k, 0.0)
    s.add(gear, c["accent"], xform(pos=(x + 0.02, y, z), rot=(0, 90, 0)))
    s.add(cylinder(0.15 * k, 0.04, 0.01, 18), c["accent"], xform(pos=(x, y, z), rot=(0, 90, 0)))
    s.add(cylinder(0.05 * k, 0.06, 0.01, 12), c["steel"], xform(pos=(x - 0.04, y, z), rot=(0, 90, 0)))


def crusher(tier, rollers=True):
    pal = Palette()
    c = machine_pal(pal, tier)
    s = Shape()
    k = [1.0, 1.15, 1.32, 1.5][tier]
    hw, hd, hh = 0.42 * k, 0.36 * k, 0.32 * k
    s.add(rbox(hw, hd, hh, r=0.05 * k, inner=2), c["body"], xform(pos=(0, 0, hh + 0.08 * k)))
    s.add(rbox(hw + 0.03, hd + 0.03, 0.06 * k, r=0.02), c["frame"], xform(pos=(0, 0, 0.06 * k)))
    top = 2 * hh + 0.08 * k
    s.add(rbox(hw * 0.82, hd * 0.75, 0.03, r=0.01), c["inner"], xform(pos=(0, 0, top - 0.005)))
    for pos, length, radius in (crusher_rollers(tier) if rollers else []):
        toothed_roller(s, c, pos, length, radius, 10)
    # chute flaps around the mouth (it eats from above)
    for side in (-1, 1):
        s.add(rbox(hw * 0.95, 0.03, 0.12 * k, r=0.012), c["frame"], xform(pos=(0, side * (hd * 0.85), top + 0.08 * k), rot=(side * 25, 0, 0)))
    if tier == 0:
        for z in (0.25, 0.55):
            s.add(rbox(hw + 0.01, hd + 0.01, 0.025, r=0.01), c["band"], xform(pos=(0, 0, z * k)))
        s.add(torus(0.16 * k, 0.018, 20, 6), c["band"], xform(pos=(hw + 0.06, 0, hh + 0.05), rot=(0, 90, 0)))
        s.add(tube([(hw + 0.06, 0, hh + 0.05), (hw + 0.06, 0, hh + 0.05 + 0.16 * k), (hw + 0.16, 0, hh + 0.05 + 0.16 * k)],
                   0.015, 8), c["band"])
        return s, pal, {"height": top}
    rivets_line(s, c["rivet"], (-hw * 0.85, -hd - 0.012, top - 0.06), (hw * 0.85, -hd - 0.012, top - 0.06), 6 + tier * 2, 0.02 * k)
    s.add(rbox(0.16 * k, 0.14 * k, 0.14 * k, r=0.03), c["frame"], xform(pos=(hw + 0.12 * k, 0.05, hh * 0.9)))
    s.add(cylinder(0.08 * k, 0.06, 0.01, 16), c["steel"], xform(pos=(hw + 0.12 * k, -0.15 * k, hh * 0.9), rot=(90, 0, 0)))
    if tier >= 2:
        hazard_band(s, c, (0, 0, hh * 0.5 + 0.08 * k), hw * 0.85, hd, 0.1 * k, 9)
        beacon(s, c, (-hw * 0.8, hd * 0.8, top), k)
        s.add(tube([(hw + 0.12 * k, 0.12 * k, hh * 0.9 + 0.14 * k), (hw + 0.12 * k, 0.12 * k, top + 0.25 * k),
                    (hw + 0.05 * k, 0.12 * k, top + 0.35 * k)], 0.035 * k, 12), c["steel"])
    if tier >= 3:
        for pivot in (crusher_gears(tier) if rollers else []):
            crusher_gear(s, c, tier, pivot)
        s.add(cylinder(0.07 * k, 0.5 * k, 0.015, 16), c["frame"], xform(pos=(hw * 0.6, hd * 0.6, top)))
        s.add(cylinder(0.085 * k, 0.05 * k, 0.01, 16), c["stripe"], xform(pos=(hw * 0.6, hd * 0.6, top + 0.5 * k)))
    return s, pal, {"height": top}


def press(tier, ram=True, filled=True):
    pal = Palette()
    c = machine_pal(pal, tier)
    s = Shape()
    k = [1.0, 1.15, 1.32, 1.5][tier]
    hw, hd, H = 0.42 * k, 0.32 * k, 1.15 * k
    s.add(rbox(hw + 0.06, hd + 0.04, 0.06 * k, r=0.02), c["frame"], xform(pos=(0, 0, 0.06 * k)))
    for x in (-hw, hw):
        s.add(rbox(0.06 * k, 0.07 * k, H / 2, r=0.02, inner=2), c["body"], xform(pos=(x, 0, H / 2)))
    s.add(rbox(hw + 0.1 * k, hd * 0.6, 0.09 * k, r=0.03), c["body"], xform(pos=(0, 0, H)))
    if filled:
        bale(s, c, (0, 0, 0.12 * k), k * 0.95)
    plate_z = 0.12 * k + 0.46 * k * 0.95 + 0.04
    if ram:  # the game moves its own plate and screw (stage_models.py)
        s.add(rbox(hw - 0.04, hd * 0.85, 0.035 * k, r=0.012), c["steel"], xform(pos=(0, 0, plate_z)))
    pistons = ([-0.17 * k, 0.17 * k] if tier >= 3 else [0.0]) if ram else []
    for px in pistons:
        if tier == 0:  # a screw with a wheel on top
            s.add(tube([(px, 0, plate_z), (px, 0, H + 0.3 * k)], 0.03 * k, 10), c["band"])
            s.add(torus(0.18 * k, 0.02, 22, 6), c["band"], xform(pos=(px, 0, H + 0.25 * k)))
            for a in (0, 60, 120):
                s.add(rbox(0.18 * k, 0.012, 0.012, r=0.004), c["band"], xform(pos=(px, 0, H + 0.25 * k), rot=(0, 0, a)))
        else:
            s.add(cylinder(0.025 * k, H - plate_z, 0.005, 12), c["steel"], xform(pos=(px, 0, plate_z)))
            s.add(cylinder(0.08 * k, 0.32 * k, 0.015, 18), c["frame"], xform(pos=(px, 0, H + 0.08 * k)))
    if tier == 0:
        return s, pal, {"height": H}
    rivets_line(s, c["rivet"], (-hw - 0.06, -hd * 0.62, H), (hw + 0.06, -hd * 0.62, H), 6 + tier * 2, 0.02 * k)
    if tier >= 2:
        hazard_band(s, c, (0, 0, 0.06 * k), hw + 0.03, hd + 0.03, 0.08 * k, 11)
        beacon(s, c, (hw, 0, H + 0.09 * k), k)
        s.add(cylinder(0.07 * k, 0.03, 0.008, 18), c["rivet"], xform(pos=(-hw, -0.07 * k, H * 0.7), rot=(90, 0, 0)))
        s.add(rbox(0.008, 0.005, 0.04 * k, r=0.002), c["lamp"], xform(pos=(-hw, -0.1 * k, H * 0.7 + 0.015), rot=(0, 35, 0)))
    if tier >= 3:
        for side in (-1, 1):
            s.add(cylinder(0.09 * k, 0.5 * k, 0.02, 18), c["accent"], xform(pos=(side * (hw + 0.2 * k), 0.1 * k, 0.12 * k)))
            s.add(tube([(side * (hw + 0.2 * k), 0.1 * k, 0.62 * k), (side * (hw + 0.2 * k), 0.1 * k, H * 0.9),
                        (side * hw, 0.1 * k, H * 0.9)], 0.025 * k, 10), c["steel"])
    return s, pal, {"height": H}


# --- items of the line ----------------------------------------------------------------------------------------------

def items():
    pal = Palette()
    j = junk_pal(pal)
    c = machine_pal(pal, 1)
    s = Shape()
    bottle(s, j["bottle"], j["cap"], xform(pos=(-1.2, 0, 0)), 1.2)
    can(s, j["can"], j["rim"], xform(pos=(-0.75, 0, 0)), 1.4)
    s.add(rbox(0.17, 0.14, 0.13, r=0.02, inner=1), j["box"], xform(pos=(-0.25, 0, 0.13)))
    s.add(rbox(0.04, 0.145, 0.135, r=0.01), c["canvas"], xform(pos=(-0.25, 0, 0.13)))
    s.add(blob(0.17, 44, 0.15, 2, scale=(1.0, 0.95, 0.85), flat_bottom=-0.13), j["bag"], xform(pos=(0.25, 0, 0.14)))
    s.add(sphere(0.045, 10, 6), j["bag"], xform(pos=(0.25, 0, 0.29)))
    for side in (-1, 1):  # the knot's two ears
        s.add(blob(0.05, 60 + side, 0.1, 1, scale=(1.4, 0.6, 0.8)), j["bag"], xform(pos=(0.25 + side * 0.06, 0, 0.33), rot=(0, side * -35, 0)))
    tire(s, j["tire"], j["hub"], xform(pos=(0.75, 0, 0.1), rot=(70, 0, 0)), 1.0)
    bale(s, c, (1.3, 0, 0.0), 0.85)
    return s, pal, {"height": 0.5}


# --- Bibopzi hats and paints ----------------------------------------------------------------------------------------

def hat(kind):
    """A hat on a shop display pedestal, sized for the studio character's head (K.v4f brings the character)."""
    pal = Palette()
    wood = pal.add("wood.stand", "#C7A27A")
    wood_d = pal.add("wood.standdark", "#8E6B4B")
    body = pal.add("plastic.hat", "#FFFFFF", tint=True)
    accent = pal.add("plastic.hataccent", "#FF8A3D", accent=True)
    s = Shape()
    band = pal.add("metal.band", "#C9D3DA")
    s.add(lathe([(0.3, 0.0), (0.32, 0.03), (0.32, 0.08), (0.24, 0.11), (0.17, 0.15), (0.14, 0.2), (0.14, 0.48),
                 (0.19, 0.52), (0.27, 0.57), (0.28, 0.6), (0.25, 0.63)], 24), wood)
    s.add(lathe([(0.325, 0.045), (0.33, 0.055), (0.325, 0.065)], 24, cap_bottom=False, cap_top=False), wood_d)
    s.add(lathe([(0.145, 0.3), (0.155, 0.31), (0.155, 0.36), (0.145, 0.37)], 18, cap_bottom=False, cap_top=False), band)
    top = 0.63 + 0.06  # the hat's rim rests on the pedestal's top
    if kind == "obra":  # hard hat: dome, brim and a ridge
        s.add(lathe([(0.34, 0.0), (0.35, 0.02), (0.3, 0.035), (0.28, 0.05), (0.27, 0.12), (0.22, 0.22), (0.12, 0.28),
                     (0.0, 0.3)], 24, scale_xy=(1.0, 0.86)), body, xform(pos=(0, 0, top - 0.06)))
        s.add(rbox(0.04, 0.2, 0.03, r=0.015, inner=2, bend=lambda v: (v[0], v[1], v[2] - 0.9 * v[1] * v[1])), accent,
              xform(pos=(0, 0, top + 0.23)))
        s.add(lathe([(0.355, 0.0), (0.36, 0.012), (0.355, 0.025)], 24, scale_xy=(1.0, 0.86), cap_bottom=False, cap_top=False),
              accent, xform(pos=(0, 0, top - 0.065)))
    elif kind == "bone":  # cap: low dome, visor and a button
        s.add(lathe([(0.3, 0.0), (0.3, 0.06), (0.26, 0.14), (0.15, 0.2), (0.0, 0.215)], 24, scale_xy=(1.05, 0.88)), body,
              xform(pos=(0, 0, top - 0.06)))
        s.add(rbox(0.22, 0.13, 0.015, r=0.012, inner=2, taper=lambda f: (1.0, 1.0)), accent,
              xform(pos=(0, -0.32, top - 0.04), rot=(-8, 0, 0)))
        s.add(sphere(0.03, 10, 6), accent, xform(pos=(0, 0, top + 0.16)))
    elif kind == "lanterna":  # miner's helmet: dome, strap and a lamp
        s.add(lathe([(0.32, 0.0), (0.33, 0.03), (0.29, 0.1), (0.2, 0.22), (0.0, 0.27)], 24, scale_xy=(1.0, 0.9)), body,
              xform(pos=(0, 0, top - 0.06)))
        s.add(lathe([(0.325, 0.03), (0.33, 0.05), (0.31, 0.08)], 24, scale_xy=(1.0, 0.9), cap_bottom=False, cap_top=False),
              accent, xform(pos=(0, 0, top - 0.06)))
        lamp = pal.add("glow.lamp", "#FFE07A")
        s.add(cylinder(0.075, 0.07, 0.015, 16), accent, xform(pos=(0, -0.27, top + 0.06), rot=(-90, 0, 0)))
        s.add(lathe([(0.06, 0.0), (0.06, 0.01), (0.0, 0.03)], 16), lamp, xform(pos=(0, -0.335, top + 0.06), rot=(-90, 0, 0)))
    elif kind == "jardineiro":  # straw hat for the park: wide brim, tinted band
        straw = pal.add("wood.straw", "#E8C977")
        straw_d = pal.add("wood.strawdark", "#C9A452")
        s.add(lathe([(0.5, 0.0), (0.51, 0.015), (0.44, 0.03), (0.3, 0.035)], 28, scale_xy=(1.0, 0.92)), straw,
              xform(pos=(0, 0, top - 0.04)))
        s.add(lathe([(0.27, 0.03), (0.27, 0.16), (0.22, 0.24), (0.0, 0.26)], 24, scale_xy=(1.0, 0.92)), straw,
              xform(pos=(0, 0, top - 0.04)))
        s.add(lathe([(0.275, 0.04), (0.28, 0.06), (0.28, 0.1), (0.275, 0.11)], 24, scale_xy=(1.0, 0.92), cap_bottom=False,
                    cap_top=False), body, xform(pos=(0, 0, top - 0.04)))
        s.add(sphere(0.05, 10, 6), accent, xform(pos=(0.24, -0.1, top + 0.05)))
        for a in range(0, 360, 45):
            s.add(rbox(0.06, 0.008, 0.004, r=0.002), straw_d,
                  xform(pos=(0.42 * math.cos(math.radians(a)), 0.39 * math.sin(math.radians(a)), top - 0.025), rot=(0, 0, a)))
    return s, pal, {"height": top + 0.3}


def paint_can():
    """A paint can: the Bibopzi paint is chosen like a can of paint at the shop (body color on the can, detail on the lid)."""
    pal = Palette()
    body = pal.add("plastic.paint", "#FFFFFF", tint=True)
    accent = pal.add("plastic.paintaccent", "#FF8A3D", accent=True)
    metal = pal.add("metal.can", "#B7C2CB")
    label = pal.add("paper.label", "#F7F3EA")
    s = Shape()
    s.add(lathe([(0.2, 0.0), (0.22, 0.02), (0.22, 0.4), (0.21, 0.42)], 24), metal)
    s.add(lathe([(0.223, 0.08), (0.226, 0.09), (0.226, 0.32), (0.223, 0.33)], 24, cap_bottom=False, cap_top=False), body)
    s.add(lathe([(0.227, 0.17), (0.23, 0.18), (0.23, 0.24), (0.227, 0.25)], 24, cap_bottom=False, cap_top=False), label)
    s.add(lathe([(0.21, 0.41), (0.225, 0.43), (0.2, 0.46), (0.0, 0.47)], 24), accent)
    s.add(tube([(-0.2, 0, 0.38)] + [(-0.2 * math.cos(math.pi * t / 8), 0.0, 0.38 + 0.22 * math.sin(math.pi * t / 8)) for t in range(1, 8)]
               + [(0.2, 0, 0.38)], 0.012, 8), metal)
    s.add(blob(0.05, 5, 0.2, 2, scale=(1.0, 0.6, 1.6)), body, xform(pos=(0.05, -0.215, 0.36)))  # a drip of paint
    s.add(blob(0.16, 6, 0.15, 2, scale=(1.4, 1.0, 0.08)), body, xform(pos=(0.25, -0.2, 0.0)))  # a small spill
    return s, pal, {"height": 0.7}


# --- scenery of the first lot (before) and of the park (after) ----------------------------------------------------

def ground(kind, back=0.0):
    """The lot's slab; back > 0 lengthens it that many metres behind the field (the game's deeper field, IR.4e)."""
    pal = Palette()
    if kind == "before":
        top = pal.add("paper.dirt", "#9B8263")
        side = pal.add("paper.dirtside", "#6E5A45")
        spot = pal.add("paper.puddle", "#6F7368")
    else:
        top = pal.add("paper.grass", "#7DB462")
        side = pal.add("paper.soil", "#7A5C42")
        spot = pal.add("paper.path", "#E2CFA4")
    s = Shape()
    s.add(rbox(6.2, 7.4 + back / 2, 0.3, r=0.12, inner=1), side, xform(pos=(0, back / 2, -0.3)))
    s.add(rbox(6.15, 7.35 + back / 2, 0.02, r=0.01, inner=1), top, xform(pos=(0, back / 2, 0.0)))
    if kind == "before":
        for i, (x, y, r) in enumerate([(-2.6, -1.5, 0.6), (2.8, 2.5, 0.8), (-2.9, 4.6, 0.5)]):
            s.add(blob(r, 200 + i, 0.15, 2, scale=(1.4, 1.0, 0.04)), spot, xform(pos=(x, y, 0.02)))
    else:
        path = [(0.0, -7.3), (0.4, -4.0), (-0.3, -1.0), (0.2, 2.5), (-0.2, 5.0), (0.0, 7.3)]
        for (x0, y0), (x1, y1) in zip(path, path[1:]):
            n = int(abs(y1 - y0) / 0.55)
            for i in range(n):
                t = (i + 0.5) / n
                s.add(rbox(0.34, 0.22, 0.02, r=0.01), spot, xform(pos=(2.6 + x0 + (x1 - x0) * t, y0 + (y1 - y0) * t, 0.02), rot=(0, 0, 10 * (i % 3 - 1))))
    return s, pal, {"height": 0.0}


def scenery(kind, junk=True, back=0.0):
    """Props of the lot: dead stumps, fence, tire stacks (before); trees, bushes, flowers, bench, pond, lamp (after).
    junk=False leaves out the loose junk and the tire stacks of "before" (the game lays them per area, IR.4); back moves the
    fence and the props of the far half that many metres further back (the game's deeper field, IR.4e)."""
    import random
    rng = random.Random(7 if kind == "before" else 8)
    pal = Palette()
    s = Shape()
    wood = pal.add("wood.post", "#8F6B48")
    if kind == "before":
        j = junk_pal(pal)
        stump = pal.add("wood.stump", "#6F5A47")
        wire = pal.add("metal.wire", "#7E8790")
        for i in range(9):  # broken fence along the back and the left edge
            x = -4.2 + i * 1.05
            tilt = rng.uniform(-14, 14)
            s.add(rbox(0.06, 0.06, 0.45, r=0.02), wood, xform(pos=(x, 7.0 + back, 0.42), rot=(tilt, tilt * 0.5, 0)))
            if i % 3 != 2:
                s.add(rbox(0.5, 0.012, 0.012, r=0.004), wire, xform(pos=(x + 0.52, 7.0 + back, 0.6 + rng.uniform(-0.1, 0.1)), rot=(0, rng.uniform(-8, 8), 0)))
        for (x, y) in [(-3.4, 3.0), (-3.6, -2.8), (3.5, 5.5)]:
            y += back if y > 0 else 0.0
            s.add(lathe([(0.24, 0.0), (0.2, 0.08), (0.18, 0.32), (0.15, 0.36), (0.0, 0.37)], 14), stump, xform(pos=(x, y, 0)))
            s.add(tube([(x, y, 0.3), (x + 0.2, y - 0.05, 0.62), (x + 0.32, y - 0.08, 0.7)], 0.05, 8, radius_end=0.02), stump)
        for (x, y, n) in ([(-3.2, 0.8, 3), (3.3, -3.6, 2), (3.4, 1.0, 4)] if junk else []):
            for t in range(n):
                tire(s, j["tire"], j["hub"], xform(pos=(x, y, 0.09 + t * 0.17), rot=(0, 0, t * 20)), 1.0)
        for i in range(18 if junk else 0):
            x, y = rng.uniform(-4.2, 4.2), rng.uniform(-6.8, 6.8)
            if abs(x) < 1.5 and y > -1.0:
                continue
            t = xform(pos=(x, y, 0.05), rot=(rng.uniform(70, 110), 0, rng.uniform(0, 360)))
            [lambda: can(s, j["can"], j["rim"], t, 1.1, 0.3), lambda: bottle(s, j["bottle"], j["cap"], t, 1.1),
             lambda: plank(s, j["plank"], xform(pos=(x, y, 0.03), rot=(0, 0, rng.uniform(0, 180))), 0.8),
             lambda: s.add(blob(0.14, 300 + i, 0.2, 2, scale=(1, 1, 0.7)), j["bag"], xform(pos=(x, y, 0.08)))][i % 4]()
        return s, pal, {"height": 1.0}
    leaf = pal.add("paper.leaf", "#4FA35A")
    leaf_d = pal.add("paper.leafdark", "#3C8A4F")
    trunk = pal.add("wood.trunk", "#8A6444")
    petal = [pal.add("paper.petal1", "#FF7A8A"), pal.add("paper.petal2", "#FFD45A"), pal.add("paper.petal3", "#F7F3EA")]
    water = pal.add("glow.water", "#5FB8E0")
    rim = pal.add("paper.stone", "#C9C2B5")
    metal = pal.add("metal.lamp", "#3E4A5A")
    lampc = pal.add("glow.lamp", "#FFE07A")
    paint = pal.add("wood.fence", "#F2EEE4")
    for (x, y, k, seed) in [(-3.3, 5.6, 1.2, 1), (-1.4, 6.2, 1.0, 2), (3.6, 6.0, 1.15, 3), (-3.6, 1.6, 1.0, 4),
                            (3.7, -3.0, 0.95, 5), (-3.4, -4.6, 1.1, 6), (3.6, 2.2, 0.9, 9)]:
        s.add(lathe([(0.13 * k, 0.0), (0.1 * k, 0.12 * k), (0.08 * k, 0.75 * k), (0.0, 0.8 * k)], 12), trunk, xform(pos=(x, y, 0)))
        for i, (dx, dy, dz, r, part) in enumerate(((0.0, 0.0, 1.25, 0.5, leaf), (-0.32, 0.1, 1.0, 0.4, leaf),
                                                 (0.33, -0.12, 0.98, 0.42, leaf_d), (0.05, 0.3, 0.92, 0.38, leaf_d),
                                                 (0.08, -0.05, 1.6, 0.3, leaf))):
            s.add(blob(r * k, seed * 10 + i, 0.18, 2, waves=8), part, xform(pos=(x + dx * k, y + dy * k, dz * k)))
    for i in range(12):  # bushes with flowers
        x, y = rng.uniform(-4.1, 4.1), rng.uniform(-6.8, 6.8)
        if abs(x) < 1.6 and y > -1.0:
            continue
        s.add(blob(0.3, 400 + i, 0.14, 2, scale=(1.2, 1.0, 0.75)), leaf_d, xform(pos=(x, y, 0.16)))
        for f in range(3):
            a = rng.uniform(0, 2 * math.pi)
            s.add(sphere(0.07, 10, 6), petal[(i + f) % 3], xform(pos=(x + 0.25 * math.cos(a), y + 0.2 * math.sin(a), 0.3 + 0.05 * f)))
    s.add(lathe([(1.3, 0.0), (1.35, 0.06), (1.3, 0.12), (1.15, 0.12), (1.12, 0.04)], 28, scale_xy=(1.3, 0.85)), rim,
          xform(pos=(0.0, 4.9, 0)))
    s.add(lathe([(1.15, 0.0), (1.15, 0.07), (0.0, 0.07)], 28, scale_xy=(1.3, 0.85)), water, xform(pos=(0.0, 4.9, 0)))
    stone = pal.add("paper.rock", "#A9A49A")
    for i in range(16):  # stones around the pond and two lily pads
        a = 2 * math.pi * i / 16 + 0.1
        s.add(blob(0.16 + 0.05 * (i % 3), 500 + i, 0.2, 1, scale=(1.2, 1.0, 0.6)), stone,
              xform(pos=(1.42 * 1.3 * math.cos(a), 4.9 + 1.42 * 0.85 * math.sin(a), 0.06)))
    for (px, py) in ((-0.5, 4.6), (0.6, 5.2)):
        s.add(cylinder(0.2, 0.02, 0.005, 14), leaf_d, xform(pos=(px, py, 0.07)))
        s.add(sphere(0.05, 10, 6), petal[0], xform(pos=(px + 0.05, py, 0.11)))
    for y in (-5.2, 3.6):  # benches beside the path
        b = xform(pos=(3.75, y, 0), rot=(0, 0, 90))
        for dz, dy in ((0.38, 0.0), (0.62, 0.17)):
            s.add(rbox(0.55, 0.09 if dz < 0.5 else 0.03, 0.03 if dz < 0.5 else 0.09, r=0.015), wood, g.chain(xform(pos=(0, dy, dz)), b))
        for x in (-0.45, 0.45):
            s.add(rbox(0.04, 0.12, 0.19, r=0.012), metal, g.chain(xform(pos=(x, 0.03, 0.19)), b))
    for y in (-1.5, 4.8):  # lamp posts
        s.add(cylinder(0.05, 1.6, 0.01, 12), metal, xform(pos=(1.95, y, 0)))
        s.add(lathe([(0.12, 0.0), (0.14, 0.05), (0.1, 0.2), (0.0, 0.24)], 14), lampc, xform(pos=(1.95, y, 1.6)))
    for i in range(9):  # painted fence at the back
        x = -4.2 + i * 1.05
        s.add(rbox(0.05, 0.05, 0.36, r=0.02), paint, xform(pos=(x, 7.0, 0.36)))
        s.add(rbox(0.5, 0.02, 0.035, r=0.01), paint, xform(pos=(x + 0.52, 7.0, 0.48)))
    return s, pal, {"height": 2.0}


# --- export ---------------------------------------------------------------------------------------------------------

MODELS = {}
for mood in ("angry", "worried", "defeated"):
    MODELS[f"villain_heap_{mood}"] = (lambda m=mood: villain_heap(m))
    MODELS[f"villain_dumpster_{mood}"] = (lambda m=mood: villain_dumpster(m))
    MODELS[f"villain_vulture_{mood}"] = (lambda m=mood: villain_vulture(m))
MODELS["heap_plain"] = lambda: heap_plain(21)
for tier in range(4):
    MODELS[f"funnel_t{tier}"] = (lambda t=tier: funnel(t))
    MODELS[f"belt_t{tier}"] = (lambda t=tier: belt(t))
    MODELS[f"crusher_t{tier}"] = (lambda t=tier: crusher(t))
    MODELS[f"press_t{tier}"] = (lambda t=tier: press(t))
MODELS["items"] = items
for kind in ("obra", "bone", "lanterna", "jardineiro"):
    MODELS[f"hat_{kind}"] = (lambda k=kind: hat(k))
MODELS["paint_can"] = paint_can
for kind in ("before", "after"):
    MODELS[f"ground_{kind}"] = (lambda k=kind: ground(k))
    MODELS[f"scenery_{kind}"] = (lambda k=kind: scenery(k))


def to_mesh(name, shape):
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(shape.verts, [], shape.faces)
    mesh.update()
    mesh.polygons.foreach_set("use_smooth", [True] * len(mesh.polygons))
    mesh.set_sharp_from_angle(angle=math.radians(SHARP_DEGREES))
    attribute = mesh.attributes.new("part", 'INT', 'FACE')
    attribute.data.foreach_set("value", shape.parts)
    return mesh


def main():
    if not bpy.app.version_string.startswith(BLENDER):
        raise SystemExit(f"Blender {BLENDER} is pinned; this is {bpy.app.version_string}")
    scripts = [os.path.join(HERE, "ficha_models.py"), os.path.join(HERE, "ir_geometry.py"), os.path.join(KIT, "simple_mesh.py")]
    total = 0
    for name, build in MODELS.items():
        shape, pal, meta = build()
        mesh = to_mesh(name, shape)
        tris, verts = simple_mesh.export(
            mesh, os.path.join(OUT, f"{name}.json"), name=name, level="preview", palette=pal.entries,
            part_color=lambda part: part, vertex_data=lambda part, p: ((0.0, 0.0), (0.0, 0.0, 0.0, 0.0)),
            normal_override=lambda part, p: None, meta=meta, script_paths=scripts, blender_version=bpy.app.version_string)
        total += tris
        print(f"[ficha] {name}: {tris} triangles, {verts} vertices")
    print(f"[ficha] {len(MODELS)} models, {total} triangles")


if __name__ == "__main__":
    try:
        main()
    except SystemExit as e:
        if e.code not in (None, 0):
            print(f"[ficha] FAILED: {e.code}")
            sys.stdout.flush()
            os._exit(1)
    except Exception as e:  # noqa: BLE001 - shown to run.sh as a failure line
        import traceback
        traceback.print_exc()
        print(f"[ficha] FAILED: {e}")
        sys.stdout.flush()
        os._exit(1)
