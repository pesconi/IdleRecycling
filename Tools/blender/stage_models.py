"""The game's models of the stage scene (IR.3) and of the playable lot (IR.4): the approved models of the art sheet (D1, ficha_models.py), written as game
data in the kit's simple-mesh format (kit Tools~/blender/simple_mesh.py) into Tools/blender/out/. The shapes are the sheet's
own builders, unchanged: what the user approved is what the game draws. The Editor reads the data with the kit's
SimpleMeshData, checks its hash against these scripts and the triangle budget of every model (StageModels.cs).

Run (Git Bash, from the repository root):
  ../studiokit/com.jungledegree.studiokit/Tools~/blender/run.sh Tools/blender/stage_models.py Tools/blender/out "[stage]"
Commit this script, the scripts it imports and the JSON together: the validator refuses one without the other.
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
import ficha_models as f  # noqa: E402
import beach_models as b  # noqa: E402
import scrap_models as sm  # noqa: E402
import ir_geometry as g  # noqa: E402
from ir_geometry import Shape, xform, rbox, blob, sphere, tube, cylinder, lathe  # noqa: E402

BLENDER = "5.3"
OUT = os.path.join(HERE, "out")
LEVEL = "stage"

# How far the field's back (fence, far props, the slab) lies behind the sheet's lot: the deeper field of IR.4e (decision T17);
# PlayScene.FieldBack carries the same number.
FIELD_BACK = 2.5


def item(kind):
    """One item of the line on its own (the sheet shows them in a row): it lies on the belt or falls into the funnel."""
    pal = f.Palette()
    j = f.junk_pal(pal)
    # IR.4b (D11, legibility): the bottle's glass a darker teal than the sheet's mint, so it still reads on the park's grass.
    j["bottle"] = pal.add("plastic.bottleteal", "#3E9C93")
    s = Shape()
    if kind == "bottle":
        f.bottle(s, j["bottle"], j["cap"], xform(), 1.2)
    elif kind == "can":
        f.can(s, j["can"], j["rim"], xform(), 1.4)
    elif kind == "box":
        canvas = pal.add("paper.canvas", "#C9B48A")
        s.add(rbox(0.17, 0.14, 0.13, r=0.02, inner=1), j["box"], xform(pos=(0, 0, 0.13)))
        s.add(rbox(0.04, 0.145, 0.135, r=0.01), canvas, xform(pos=(0, 0, 0.13)))
    elif kind == "bag":
        s.add(blob(0.17, 44, 0.15, 2, scale=(1.0, 0.95, 0.85), flat_bottom=-0.13), j["bag"], xform(pos=(0, 0, 0.14)))
        s.add(sphere(0.045, 10, 6), j["bag"], xform(pos=(0, 0, 0.29)))
        for side in (-1, 1):  # the knot's two ears
            s.add(blob(0.05, 60 + side, 0.1, 1, scale=(1.4, 0.6, 0.8)), j["bag"],
                  xform(pos=(side * 0.06, 0, 0.33), rot=(0, side * -35, 0)))
    elif kind == "tire":
        f.tire(s, j["tire"], j["hub"], xform(pos=(0, 0, 0.1), rot=(70, 0, 0)), 1.0)
    elif kind == "plank":
        f.plank(s, j["plank"], xform(pos=(0, 0, 0.0175)), 0.8)
    else:
        raise ValueError(kind)
    return s, pal, {"height": 0.35}


def U(x, y, z):
    """A point given in Unity's frame (x right, y up, z towards the camera) in Blender's (simple_mesh.to_blender)."""
    return (-x, -z, y)


# The U of the line (D5): the belt that leaves the crusher, turns 180 degrees towards the camera and climbs over the
# press on the row below. Unity metres, the origin under the belt's start (the crusher's side), already at the line's
# scale (LINE_SCALE of the sheet's belt): straight for CURVE_IN, a half turn of CURVE_RADIUS (centre line), back along
# the lower row for CURVE_OUT, flat for CURVE_FLAT and then climbing to CURVE_END_HEIGHT over the press's mouth.
# The camera looks at the lot from the front turned 180 degrees about y, so the screen's right is Unity's -x: the U
# turns that way (CURVE_TURN).
LINE_SCALE = 0.8
CURVE_IN = 0.55
CURVE_RADIUS = 0.85
CURVE_OUT = 1.15
CURVE_FLAT = 0.25
CURVE_END_HEIGHT = 1.08
TIER_K = (1.0, 1.15, 1.32, 1.5)
CURVE_TURN = -1.0


def curve_path(surface):
    """The belt's centre line on its surface (Unity points): the straight start, the half turn, the climb."""
    pts = []
    for i in range(6):
        pts.append((CURVE_TURN * CURVE_IN * i / 5, surface, 0.0))
    for i in range(1, 25):
        a = math.pi * i / 24
        pts.append((CURVE_TURN * (CURVE_IN + CURVE_RADIUS * math.sin(a)), surface, CURVE_RADIUS - CURVE_RADIUS * math.cos(a)))
    z = 2 * CURVE_RADIUS
    pts.append((CURVE_TURN * (CURVE_IN - CURVE_FLAT), surface, z))
    for i in range(1, 7):
        f = i / 6
        pts.append((CURVE_TURN * (CURVE_IN - CURVE_FLAT - (CURVE_OUT - CURVE_FLAT) * f), surface + (CURVE_END_HEIGHT - surface) * f, z))
    return pts


def curve_surface(tier):
    """Height of the curve's belt surface on model `tier`: the straight belt's own (sheet: h + 0.065 k), at the line's scale."""
    return (0.42 + 0.065) * TIER_K[tier] * LINE_SCALE


def belt_curve(tier):
    """The U belt in the straight belt's four models (wood and canvas; steel with rivets; safety rail and beacon; hoops),
    one footprint for all: only the height and the width grow with the model, like the straight belt's."""
    pal = f.Palette()
    c = f.machine_pal(pal, tier)
    s = Shape()
    k = TIER_K[tier] * LINE_SCALE
    surface = curve_surface(tier)
    W = 0.24 * k
    path_u = curve_path(surface)
    path = [U(*p) for p in path_u]
    belt_part = c["canvas"] if tier == 0 else c["rubber"]
    s.add(g.sweep(path, [(-W, -0.06 * k), (W, -0.06 * k), (W, 0.0), (-W, 0.0)]), belt_part)
    for side in (-1, 1):
        inner, outer = side * (W + 0.006), side * (W + 0.045 * k)
        s.add(g.sweep(path, [(inner, -0.07 * k), (outer, -0.07 * k), (outer, 0.05 * k), (inner, 0.05 * k)]), c["body"])
    s.add(g.sweep(path, [(-W + 0.01, -0.15 * k), (W - 0.01, -0.15 * k), (W - 0.01, -0.06 * k), (-W + 0.01, -0.06 * k)]),
          c["frame"])

    def frame_at(i):
        p = path[i]
        t = g.vnorm(g.vsub(path[min(i + 1, len(path) - 1)], path[max(i - 1, 0)]))
        side = g.vnorm(g.vcross((0.0, 0.0, 1.0), t))
        return p, t, side

    # Rollers at both ends, legs every few points.
    for i in (0, len(path) - 1):
        p, t, side = frame_at(i)
        axle = g.vadd(p, (0.0, 0.0, -0.06 * k))
        s.add(tube([g.vadd(axle, g.vmul(side, -(W + 0.01))), g.vadd(axle, g.vmul(side, W + 0.01))], 0.065 * k, 14), c["steel"])
    for i in range(0, len(path), 4):
        p, t, side = frame_at(i)
        top = p[2] - 0.15 * k
        for sgn in (-1, 1):
            foot = g.vadd(p, g.vmul(side, sgn * W * 0.8))
            s.add(rbox(0.028 * k, 0.028 * k, top / 2, r=0.01), c["frame"], xform(pos=(foot[0], foot[1], top / 2)))
    # The cleats are the game's, moving along the belt (belt_cleat; IR.4f).
    # The outer side of the turn: the arc's middle point minus the turn's centre.
    mid = len(path) // 2
    p, t, side = frame_at(mid)
    centre = U(CURVE_TURN * CURVE_IN, surface, CURVE_RADIUS)
    outer = 1.0 if g.vdot(side, g.vsub(p, centre)) > 0 else -1.0
    if tier == 0:  # rope lashings on the wooden legs
        for i in range(0, len(path), 8):
            p, t, side = frame_at(i)
            for sgn in (-1, 1):
                foot = g.vadd(p, g.vmul(side, sgn * W * 0.8))
                s.add(cylinder(0.04 * k, 0.03 * k, 0.005, 10), c["band"], xform(pos=(foot[0], foot[1], p[2] * 0.45)))
        return s, pal, {"height": CURVE_END_HEIGHT}
    for i in range(1, len(path) - 1, 2):
        p, t, side = frame_at(i)
        rivet = g.vadd(p, g.vadd(g.vmul(side, outer * (W + 0.05 * k)), (0.0, 0.0, -0.01)))
        s.add(sphere(0.016 * k, 6, 4), c["rivet"], xform(pos=rivet))
    if tier >= 2:
        rail = []
        for i in range(2, len(path) - 2):
            p, t, side = frame_at(i)
            rail.append(g.vadd(p, g.vadd(g.vmul(side, outer * (W + 0.03 * k)), (0.0, 0.0, 0.18 * k))))
        s.add(tube(rail, 0.017 * k, 8), c["accent"])
        for i in range(2, len(path) - 2, 6):
            p, t, side = frame_at(i)
            post = g.vadd(p, g.vmul(side, outer * (W + 0.03 * k)))
            s.add(tube([g.vadd(post, (0.0, 0.0, 0.04 * k)), g.vadd(post, (0.0, 0.0, 0.18 * k))], 0.014 * k, 8), c["accent"])
        p, t, side = frame_at(mid)
        f.beacon(s, c, g.vadd(p, g.vadd(g.vmul(side, outer * (W + 0.03 * k)), (0.0, 0.0, 0.19 * k))), k * 0.8)
    if tier >= 3:
        for i in (mid - 8, mid, mid + 8):
            p, t, side = frame_at(i)
            hoop = [g.vadd(p, g.vadd(g.vmul(side, -(W + 0.04 * k) * math.cos(a)), (0.0, 0.0, 0.05 * k + 0.22 * k * math.sin(a))))
                    for a in [math.pi * j / 8 for j in range(9)]]
            s.add(tube(hoop, 0.018 * k, 8), c["frame"])
    return s, pal, {"height": CURVE_END_HEIGHT}


def slab(hx, hy, hz):
    """A plain box with half extents (hx, hy, hz), 12 triangles: thin details (straps, stripes, seams), where a chamfer is
    not seen and the lot's triangle budget is."""
    v = [(x, y, z) for x in (-hx, hx) for y in (-hy, hy) for z in (-hz, hz)]
    return v, [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)]


def small_beacon(s, c, pos, k=1.0):
    """The machines' beacon (ficha_models.beacon) with fewer sides."""
    s.add(cylinder(0.06 * k, 0.04 * k, 0.01, 10), c["stripe"], xform(pos=pos))
    s.add(lathe([(0.05 * k, 0.04 * k), (0.05 * k, 0.1 * k), (0.035 * k, 0.13 * k), (0.0, 0.14 * k)], 10), c["lamp"], xform(pos=pos))


def truck(tier):
    """The truck that takes the bales away (D5: only a look, no rule), in four models that change with the press (D22): a
    wooden one started by a crank, blue metal with rivets, safety stripes and a beacon, then bigger (high cab with a light
    bar, chimneys, a guard over the bed's head and a second rear axle). A cab facing Unity -x (PlayScene turns it to face
    the screen's left, where it backs in from and drives off to), the same low bed for the bales at +x on every model.
    Unity metres, the middle of the bed's floor over the origin."""
    pal = f.Palette()
    wooden, big = tier == 0, tier == 3
    c = f.machine_pal(pal, tier)
    body = pal.add("wood.truck", "#A9825A") if wooden else pal.add("metal.truck", "#4F86B0")
    frame = c["frame"]
    trim = pal.add("paper.trim", "#EFE3C8")
    glass = pal.add("plastic.glass", "#35506A")
    shine = pal.add("plastic.shine", "#BFD8E6")
    tire = pal.add("plastic.rubber", "#2C2A33")
    steel, accent, stripe = c["steel"], c["accent"], c["stripe"]
    lamp = pal.add("glow.lamp", "#FFE6A3")
    lights = {"stripe": stripe, "lamp": pal.add("glow.beacon", "#FF8A3D")}
    s = Shape()

    def box(cx, cy, cz, lx, ly, lz, part, r=0.03, inner=1):
        thin = min(lx, ly, lz) <= 0.06
        s.add(slab(lx / 2, lz / 2, ly / 2) if thin else rbox(lx / 2, lz / 2, ly / 2, r=r, inner=inner), part,
              xform(pos=U(cx, cy, cz)))

    def stud(cx, cy, cz, size=0.018):
        s.add(sphere(size, 5, 3), c["rivet"], xform(pos=U(cx, cy, cz)))

    # Chassis and bumpers.
    box(0.05, 0.33, 0.0, 2.0, 0.12, 0.78, frame, r=0.03)
    box(-0.98, 0.36, 0.0, 0.1, 0.14, 0.88, c["band"] if wooden else steel, r=0.04)
    box(1.06, 0.34, 0.0, 0.08, 0.1, 0.8, stripe, r=0.03)
    # The cab: a rounded box (higher on the last model) with a cream band, windscreen, side windows, lights and grille.
    top = 1.27 if big else 1.07
    height = top - 0.41
    box(-0.62, 0.41 + height / 2, 0.0, 0.66, height, 0.84, body, r=0.12, inner=2)
    box(-0.62, 0.52, 0.0, 0.68, 0.08, 0.86, c["band"] if wooden else trim, r=0.03)
    glass_y = top - 0.21
    box(-0.955, glass_y, 0.0, 0.03, 0.26, 0.66, glass, r=0.012)
    box(-0.968, glass_y + 0.07, 0.2, 0.012, 0.06, 0.16, shine, r=0.004)
    for side in (-1, 1):
        box(-0.6, glass_y, side * 0.425, 0.4, 0.24, 0.03, glass, r=0.012)
        box(-0.66, glass_y + 0.06, side * 0.432, 0.14, 0.06, 0.012, shine, r=0.004)
        s.add(cylinder(0.06, 0.03, 0.008, 10), lamp, xform(pos=U(-0.96, 0.6, side * 0.3), rot=(0, 90, 0)))
        s.add(cylinder(0.075, 0.02, 0.006, 10), stripe, xform(pos=U(-0.955, 0.6, side * 0.3), rot=(0, 90, 0)))
        box(-0.9, glass_y + 0.09, side * 0.5, 0.04, 0.14, 0.05, stripe, r=0.01)
        s.add(tube([U(-0.88, glass_y + 0.02, side * 0.43), U(-0.9, glass_y + 0.04, side * 0.5)], 0.012, 5), stripe)
    for z in (-0.12, 0.0, 0.12):
        box(-0.958, 0.6, z, 0.02, 0.12, 0.05, stripe, r=0.008)
    # The bed: the same floor and side boards on every model (the bales' places are the game's).
    box(0.38, 0.44, 0.0, 1.32, 0.06, 0.86, frame, r=0.02)
    for side in (-1, 1):
        box(0.38, 0.56, side * 0.42, 1.32, 0.2, 0.04, body if tier != 2 else trim, r=0.015)
    box(1.03, 0.56, 0.0, 0.04, 0.2, 0.86, body if tier != 2 else trim, r=0.015)
    box(-0.27, 0.62, 0.0, 0.04, 0.32, 0.86, frame, r=0.015)

    if wooden:
        # Planks with metal straps, a canvas roof and the starting crank at the front.
        for side in (-1, 1):
            box(0.38, 0.56, side * 0.443, 1.3, 0.012, 0.008, frame, r=0.003)
            for x in (-0.16, 0.38, 0.92):
                box(x, 0.56, side * 0.448, 0.07, 0.23, 0.012, c["band"], r=0.004)
                stud(x, 0.62, side * 0.456)
                stud(x, 0.5, side * 0.456)
            for y in (0.7, 0.88):
                box(-0.62, y, side * 0.421, 0.6, 0.012, 0.008, frame, r=0.003)
        box(-0.62, top + 0.02, 0.0, 0.76, 0.1, 0.92, c["canvas"], r=0.05)
        for x in (-0.8, -0.44):
            box(x, top + 0.025, 0.0, 0.04, 0.11, 0.93, c["band"], r=0.01)
        s.add(tube([U(-1.0, 0.46, 0.0), U(-1.09, 0.46, 0.0), U(-1.09, 0.6, 0.0), U(-1.09, 0.6, 0.14)], 0.022, 8), steel)
        s.add(tube([U(-1.09, 0.6, 0.1), U(-1.09, 0.6, 0.2)], 0.036, 8), frame)
    else:
        # Riveted blue metal with a pipe at the back of the cab.
        for side in (-1, 1):
            for i in range(6):
                stud(-0.14 + i * 0.21, 0.62, side * 0.446)
                if tier == 1:
                    stud(-0.14 + i * 0.21, 0.5, side * 0.446)
            for x in (-0.88, -0.36):
                for y in (0.64, top - 0.07):
                    stud(x, y, side * 0.425)
            box(0.38, 0.665, side * 0.42, 1.34, 0.03, 0.06, frame, r=0.012)
        if not big:
            s.add(tube([U(-0.24, 0.4, 0.36), U(-0.24, 1.12, 0.36), U(-0.2, 1.18, 0.36)], 0.035, 8), steel)
    if tier >= 2:
        # Safety stripes on the sides, the tailboard and the front bumper.
        for side in (-1, 1):
            box(0.38, 0.5, side * 0.444, 1.26, 0.07, 0.008, accent, r=0.003)
            for i in range(6):
                box(-0.14 + i * 0.208, 0.5, side * 0.45, 0.09, 0.068, 0.006, stripe, r=0.002)
        for z in (-0.25, 0.25):
            for i in range(3):
                box(1.055, 0.56, z + (i - 1) * 0.07, 0.012, 0.16, 0.035, accent if i % 2 == 0 else stripe, r=0.004)
        for i in range(8):
            box(-1.035, 0.36, -0.385 + i * 0.11, 0.012, 0.11, 0.112, accent if i % 2 == 0 else stripe, r=0.004)
    if tier == 2:
        small_beacon(s, lights, U(-0.62, top, 0.0), 1.25)
    if big:
        # A visor, a light bar with two beacons, two chimneys and a guard over the bed's head.
        box(-0.96, top - 0.04, 0.0, 0.12, 0.05, 0.86, accent, r=0.018)
        box(-0.62, top + 0.02, 0.0, 0.14, 0.05, 0.76, stripe, r=0.018)
        for side in (-1, 1):
            small_beacon(s, lights, U(-0.62, top + 0.04, side * 0.27), 1.2)
            s.add(tube([U(-0.23, 0.4, side * 0.37), U(-0.23, 1.38, side * 0.37)], 0.05, 8), steel)
            s.add(tube([U(-0.23, 1.34, side * 0.37), U(-0.23, 1.43, side * 0.37)], 0.065, 8), stripe)
            s.add(tube([U(-0.23, 0.8, side * 0.37), U(-0.23, 0.9, side * 0.37)], 0.062, 8), accent)
        for z in (-0.2, 0.0, 0.2):
            box(-0.27, 0.9, z, 0.035, 0.26, 0.035, accent, r=0.012)
        box(-0.27, 1.03, 0.0, 0.05, 0.04, 0.5, accent, r=0.014)
        for z in (-0.07, 0.07):
            s.add(cylinder(0.045, 0.02, 0.006, 8), lamp, xform(pos=U(-0.62, top + 0.02, z), rot=(0, 90, 0)))
    # Wheels and mudguards: wooden hubs with spokes on the first, two rear axles on the last.
    radius = 0.23 if big else 0.2
    for x in ((-0.62, 0.42, 0.88) if big else (-0.62, 0.62)):
        for side in (-1, 1):
            # A cylinder turned 90 degrees about x grows towards the camera from its base: centre it on the wheel.
            s.add(cylinder(radius, 0.14, 0.03, 14), tire, xform(pos=U(x, radius, side * 0.39 - 0.07), rot=(90, 0, 0)))
            s.add(cylinder(radius * 0.55 if wooden else radius / 2, 0.15, 0.02, 8), body if wooden else steel,
                  xform(pos=U(x, radius, side * 0.39 - 0.075), rot=(90, 0, 0)))
            if wooden:
                for a in (0, 60, 120):
                    s.add(slab(0.1, 0.006, 0.014), frame, xform(pos=U(x, radius, side * 0.468), rot=(0, a, 0)))
                stud(x, radius, side * 0.47, 0.03)
            if not big or x < 0:
                box(x, radius + 0.23, side * 0.4, 0.5, 0.05, 0.16, stripe, r=0.02)
        if big and x > 0.5:
            for side in (-1, 1):
                box(0.65, radius + 0.2, side * 0.4, 0.96, 0.05, 0.17, stripe, r=0.02)
    return s, pal, {"height": top + 0.2}


def bale(tier):
    """The bale the press makes, on its own (it waits beside the press to be sold), a pattern and colour per model of the
    press (D22): the sheet's green with yellow straps; blue with crossed steel straps; orange with a safety band; purple
    with two cream bands and the recycling ring. The same size on every model (the bed's and the table's places)."""
    pal = f.Palette()
    c = f.machine_pal(pal, 0)
    s = Shape()
    if tier == 0:
        f.bale(s, c, (0, 0, 0), 1.0)
        return s, pal, {"height": 0.46}
    body = pal.add("paper.balebody%d" % (tier + 1), ("#3F7FD6", "#EE6C35", "#8656C4")[tier - 1])
    cream = pal.add("paper.balecream", "#FFF0CF")
    s.add(rbox(0.26, 0.26, 0.22, r=0.04, inner=1), body, xform(pos=(0, 0, 0.22)))
    if tier == 1:
        # Two steel straps crossed on the top and down the four sides, a rivet where they cross, pressed junk showing.
        s.add(rbox(0.04, 0.27, 0.228, r=0.01), c["steel"], xform(pos=(0, 0, 0.22)))
        s.add(rbox(0.27, 0.04, 0.229, r=0.01), c["steel"], xform(pos=(0, 0, 0.22)))
        s.add(sphere(0.045, 10, 6), c["rivet"], xform(pos=(0, 0, 0.45), scale=(1.0, 1.0, 0.5)))
        for x, z, turn in ((-0.15, 0.3, -25), (0.15, 0.13, 20)):
            s.add(rbox(0.055, 0.02, 0.035, r=0.01), c["bale2"], xform(pos=(x, -0.262, z), rot=(0, turn, 0)))
    elif tier == 2:
        # A yellow band round the middle with dark stripes, two dark straps over the top.
        s.add(rbox(0.266, 0.266, 0.065, r=0.008), c["accent"], xform(pos=(0, 0, 0.2)))
        for at in (-0.12, 0.12):
            for side in (-1, 1):
                s.add(rbox(0.04, 0.006, 0.063, r=0.003), c["stripe"], xform(pos=(at, side * 0.268, 0.2), rot=(0, 25, 0)))
                s.add(rbox(0.006, 0.04, 0.063, r=0.003), c["stripe"], xform(pos=(side * 0.268, at, 0.2), rot=(25, 0, 0)))
        for x in (-0.13, 0.13):
            s.add(rbox(0.028, 0.268, 0.226, r=0.01), c["stripe"], xform(pos=(x, 0, 0.22)))
    else:
        # Two cream bands, a ring of three arrows' arcs on the top and the front, steel corners.
        for z in (0.09, 0.35):
            s.add(rbox(0.268, 0.268, 0.028, r=0.012), cream, xform(pos=(0, 0, z)))
        s.add(f.torus(0.1, 0.028, 14, 6), cream, xform(pos=(0, 0, 0.442), scale=(1.0, 1.0, 0.6)))
        s.add(f.torus(0.065, 0.018, 12, 5), cream, xform(pos=(0, -0.262, 0.22), rot=(90, 0, 0)))
        for x in (-0.24, 0.24):
            for y in (-0.24, 0.24):
                s.add(sphere(0.042, 7, 4), c["steel"], xform(pos=(x, y, 0.42)))
    return s, pal, {"height": 0.46}


# The press's four models (D22): the sheet's wooden one with the screw and its wheel, then blue metal with a hydraulic ram,
# rivets and a pump; safety stripes, a gauge and a beacon; and bigger, with two rams under one crosshead and two tanks
# behind. Sheet metres, x the screen's right. The U belt climbs in over the press's right side, so the frames grow wider and
# deeper but no higher, and what stands tall is in the middle, on the left (the beacon) and behind (the tanks).
PRESS_HALF_WIDTH = (0.42, 0.45, 0.47, 0.5)
PRESS_POST = ((0.06, 0.07), (0.08, 0.1), (0.085, 0.11), (0.1, 0.13))
PRESS_METAL_HEIGHT = 1.12
PRESS_BEAM_HALF = 0.1
# The hydraulic cylinder over the beam's middle: the rod on the plate stays inside it at rest and reaches from it at the
# bottom of the stroke (PlayScene.PlateRest and PlateLowest).
PRESS_CYLINDER = (1.22, 1.82)
PRESS_ROD = 0.83
PRESS_RAMS = {1: (0.0,), 2: (0.0,), 3: (0.02, -0.27)}


def stripes(s, c, center, half_w, height, count):
    """The machines' safety band (ficha_models.hazard_band) on a front face, its stripes plain boxes."""
    w = 2 * half_w / count
    for i in range(count):
        x = center[0] - half_w + w * (i + 0.5)
        s.add(slab(w / 2 * 1.02, 0.02, height / 2), c["accent"] if i % 2 == 0 else c["stripe"],
              xform(pos=(x, center[1], center[2]), rot=(0, 18, 0)))


def press(tier):
    if tier == 0:
        return f.press(0, ram=False, filled=False)
    pal = f.Palette()
    c = f.machine_pal(pal, tier)
    s = Shape()
    hw, hd, H = PRESS_HALF_WIDTH[tier], 0.32, PRESS_METAL_HEIGHT
    px, py = PRESS_POST[tier]
    top = H + PRESS_BEAM_HALF
    base = 0.09 if tier >= 3 else 0.07
    s.add(rbox(hw + 0.06, hd, base, r=0.025), c["frame"], xform(pos=(0, 0, base)))
    for x in (-hw, hw):
        s.add(rbox(px, py, H / 2, r=0.025), c["body"], xform(pos=(x, 0, H / 2)))
        s.add(slab(px + 0.02, py + 0.02, 0.04), c["frame"], xform(pos=(x, 0, 2 * base + 0.03)))
        for z in (0.34, 0.56, 0.78):
            s.add(sphere(0.022, 5, 3), c["rivet"], xform(pos=(x, -py - 0.006, z)))
    # The beam reaches out to the left, away from the belt that climbs in on the right.
    left, right = -hw - px - 0.04, hw + 0.03
    middle, half = (left + right) / 2, (right - left) / 2
    s.add(rbox(half, hd * 0.6, PRESS_BEAM_HALF, r=0.03), c["body"], xform(pos=(middle, 0, H)))
    for i in range(5 + tier):
        x = left + 0.07 + (right - left - 0.14) * i / (4 + tier)
        s.add(sphere(0.022, 5, 3), c["rivet"], xform(pos=(x, -hd * 0.6 - 0.004, H - 0.05)))
    low, high = PRESS_CYLINDER
    radius = 0.13 if tier >= 3 else 0.11
    for x in PRESS_RAMS[tier]:
        s.add(cylinder(radius + 0.03, 0.06, 0.012, 12), c["frame"], xform(pos=(x, 0, low - 0.03)))
        s.add(cylinder(radius, high - low, 0.02, 12), c["body"], xform(pos=(x, 0, low)))
        s.add(cylinder(radius + 0.018, 0.05, 0.012, 12), c["steel"], xform(pos=(x, 0, low + 0.3)))
        s.add(cylinder(radius + 0.025, 0.07, 0.015, 12), c["frame"], xform(pos=(x, 0, high - 0.05)))
    # The pump on the left post and its hose to the ram.
    out = -hw - px - 0.07
    s.add(rbox(0.09, 0.11, 0.12, r=0.03, inner=1), c["frame"], xform(pos=(out, 0.0, 0.42)))
    s.add(cylinder(0.065, 0.07, 0.012, 10), c["accent"], xform(pos=(out, -0.1, 0.42), rot=(90, 0, 0)))
    ram = min(PRESS_RAMS[tier])
    bend = [(out, 0.02, 0.52), (out - 0.03, 0.03, 0.85), (out - 0.01, 0.04, H + 0.13), (out + 0.07, 0.05, H + 0.27),
            (out + 0.2, 0.05, H + 0.32), (ram - 0.09, 0.05, H + 0.3)]
    s.add(tube(bend, 0.024, 6), c["stripe"])
    if tier >= 2:
        stripes(s, c, (0, -hd - 0.012, base), hw + 0.04, 2 * base, 11)
        # A round gauge on the left post's front (the belt hides the right one), its needle in the red.
        gy, gz = -py - 0.02, 0.66
        s.add(cylinder(0.11, 0.04, 0.01, 12), c["rivet"], xform(pos=(-hw, gy, gz), rot=(90, 0, 0)))
        s.add(cylinder(0.082, 0.015, 0.004, 12), c["stripe"], xform(pos=(-hw, gy - 0.038, gz), rot=(90, 0, 0)))
        s.add(slab(0.01, 0.006, 0.058), c["lamp"], xform(pos=(-hw + 0.018, gy - 0.056, gz + 0.018), rot=(0, 40, 0)))
        small_beacon(s, c, (left + 0.09, 0, top), 1.35 if tier >= 3 else 1.1)
    if tier >= 3:
        stripes(s, c, (middle, -hd * 0.6 - 0.012, H + 0.065), half - 0.05, 0.055, 13)
        a, b = PRESS_RAMS[tier]
        s.add(rbox((a - b) / 2 + radius, 0.07, 0.05, r=0.02), c["accent"], xform(pos=((a + b) / 2, 0, high + 0.05)))
        for x in (a, b):
            s.add(sphere(0.045, 8, 4), c["steel"], xform(pos=(x, 0, high + 0.1)))
        for x in (-0.12, 0.3):  # pressure tanks behind
            s.add(cylinder(0.14, 1.4, 0.05, 12), c["accent"], xform(pos=(x, 0.5, 0.0)))
            s.add(sphere(0.14, 10, 4), c["accent"], xform(pos=(x, 0.5, 1.4), scale=(1.0, 1.0, 0.6)))
            for z in (0.45, 1.1):
                s.add(cylinder(0.155, 0.07, 0.012, 10), c["frame"], xform(pos=(x, 0.5, z)))
            s.add(tube([(x, 0.5, 1.46), (x, 0.4, 1.6), (a, 0.08, high - 0.1)], 0.03, 6), c["steel"])
    return s, pal, {"height": top}


# The machines' moving pieces (IR.4f, D6 item 2): written apart from the bodies (which leave them out) and placed and moved by
# the game (PlayScene, LineMachines). Each is built round its own pivot, in the sheet's metres (the game scales it by
# LINE_SCALE): the crusher's toothed rollers (axle front to back) and the last model's side gears (axle across), the press's
# plate and its screw with the wheel, and one cleat of a belt (the game draws them moving along the belts, in a batch).

# The press's plate at rest, its middle over the press's floor (sheet metres), and how high over the plate the screw's wheel
# turns: the sheet had the plate low on a bale; the game's press is empty until a block comes, and the plate goes down onto
# it, so it rests just under the top beam (1.06) and the screw is long enough for the wheel to stay over the beam (1.24) at
# the bottom of its stroke (PlayScene.PlateRest and PlateLowest, the same numbers at the line's scale).
PRESS_PLATE_REST = 0.95
PRESS_WHEEL_OVER_PLATE = 0.85


def crusher_roller(tier):
    pal = f.Palette()
    c = f.machine_pal(pal, tier)
    s = Shape()
    _, length, radius = f.crusher_rollers(tier)[0]
    f.toothed_roller(s, c, (0.0, 0.0, 0.0), length, radius, 10)
    return s, pal, {"height": radius}


def crusher_gear(tier):
    pal = f.Palette()
    c = f.machine_pal(pal, tier)
    s = Shape()
    f.crusher_gear(s, c, tier, (0.0, 0.0, 0.0))
    return s, pal, {"height": 0.2}


def press_plate(tier):
    """The plate that goes down onto the block, as wide as the model's posts leave; riveted on the metal ones."""
    pal = f.Palette()
    c = f.machine_pal(pal, tier)
    s = Shape()
    hd = 0.32
    if tier == 0:
        s.add(rbox(PRESS_HALF_WIDTH[0] - 0.04, hd * 0.85, 0.035, r=0.012), c["steel"], xform())
    else:
        half = PRESS_HALF_WIDTH[tier] - PRESS_POST[tier][0] - 0.02
        s.add(rbox(half, hd * 0.85, 0.04, r=0.012), c["steel"], xform())
        for i in range(3 + tier):
            x = -half + 0.05 + (2 * half - 0.1) * i / (2 + tier)
            s.add(sphere(0.018, 5, 3), c["rivet"], xform(pos=(x, -hd * 0.85 - 0.004, 0.0)))
    return s, pal, {"height": 0.04}


def press_ram(tier):
    """The hydraulic rods standing on the metal models' plate, sliding out of the cylinders over the beam."""
    pal = f.Palette()
    c = f.machine_pal(pal, tier)
    s = Shape()
    for x in PRESS_RAMS[tier]:
        s.add(cylinder(0.075, 0.05, 0.012, 10), c["frame"], xform(pos=(x, 0.0, 0.03)))
        s.add(cylinder(0.048, PRESS_ROD, 0.005, 8), c["rivet"], xform(pos=(x, 0.0, 0.0)))
    return s, pal, {"height": PRESS_ROD}


def press_screw():
    """The screw standing on the plate's middle, with the sheet's wheel (a ring and three spokes) near its top."""
    pal = f.Palette()
    c = f.machine_pal(pal, 0)
    s = Shape()
    wheel = PRESS_WHEEL_OVER_PLATE
    s.add(tube([(0.0, 0.0, 0.0), (0.0, 0.0, wheel + 0.05)], 0.03, 10), c["band"])
    s.add(f.torus(0.18, 0.02, 22, 6), c["band"], xform(pos=(0, 0, wheel)))
    for a in (0, 60, 120):
        s.add(rbox(0.18, 0.012, 0.012, r=0.004), c["band"], xform(pos=(0, 0, wheel), rot=(0, 0, a)))
    s.add(sphere(0.035, 10, 6), c["band"], xform(pos=(0, 0, wheel + 0.05)))
    return s, pal, {"height": wheel + 0.08}


def belt_cleat(wooden):
    """One cleat of a belt, as the sheet's (the wooden belt's in its frame wood, the others' in steel), at the first model's
    size: across the belt along Unity z, thin along x."""
    pal = f.Palette()
    c = f.machine_pal(pal, 0 if wooden else 1)
    s = Shape()
    s.add(rbox(0.012, 0.24 * 0.9, 0.012, r=0.004), c["frame"] if wooden else c["steel"], xform())
    return s, pal, {"height": 0.024}


# The bale table (IR.4f): bales wait on it, two by two by two, while the truck is away, and hop onto its bed one by one when
# it is back. A low wooden pallet with metal straps, like the first models of the machines. Unity metres, the middle of its
# top's floor over the origin at TABLE_TOP (PlayScene.TableTop carries the same number).
TABLE_TOP = 0.2
TABLE_HALF = 0.4


def bale_table():
    pal = f.Palette()
    c = f.machine_pal(pal, 0)
    s = Shape()

    def box(cx, cy, cz, lx, ly, lz, part, r=0.015, inner=1):
        s.add(rbox(lx / 2, lz / 2, ly / 2, r=r, inner=inner), part, xform(pos=U(cx, cy, cz)))

    half = TABLE_HALF
    # Feet and the two runners under the slats.
    for x in (-half + 0.07, half - 0.07):
        for z in (-half + 0.07, half - 0.07):
            box(x, 0.06, z, 0.12, 0.12, 0.12, c["frame"], r=0.02)
        box(x, 0.14, 0.0, 0.1, 0.05, 2 * half - 0.04, c["frame"], r=0.012)
    # The top: five slats across, a little gap between them.
    for i in range(5):
        x = -half + 0.085 + i * (2 * half - 0.17) / 4
        box(x, TABLE_TOP - 0.02, 0.0, 0.15, 0.04, 2 * half, c["body"], r=0.01)
    # Two metal straps along the slats, riveted at the ends.
    for z in (-half * 0.55, half * 0.55):
        box(0.0, TABLE_TOP + 0.003, z, 2 * half + 0.02, 0.012, 0.05, c["band"], r=0.004)
        for x in (-half + 0.03, half - 0.03):
            s.add(sphere(0.016, 8, 5), c["rivet"], xform(pos=U(x, TABLE_TOP + 0.012, z)))
    return s, pal, {"height": TABLE_TOP}


# The far land behind the lot (IR.4e, D10 "B+"): a row of low rounded hills just past the field's back and a range of
# mountains behind them, under the kit's sky gradient. Dusty and paler than the lot (the art standard's background at
# 60-70% of the characters' saturation); the IR.4b only enriches it. Unity metres: the hills stand on the far ground
# (StageScene.FarGround, z ~ -10 to -15) and cover its end; everything is sunk below the ground so no gap shows.
HILLS_Z = -13.6
MOUNTAINS_Z = -19.0


def backdrop():
    import random
    rng = random.Random(31)
    pal = f.Palette()
    hill = pal.add("paper.hill", "#94806A")
    hill_light = pal.add("paper.hilllight", "#A99377")
    rock = pal.add("paper.mountain", "#8E8AA3")
    ridge = pal.add("paper.mountainridge", "#A7A3B8")
    s = Shape()
    # Mountains: rounded cones of different heights and widths, each with a paler cap (its secondary detail), overlapping
    # into one ridge from side to side.
    x = -22.0
    while x <= 22.0:
        height = rng.uniform(1.0, 2.0)
        radius = rng.uniform(2.8, 3.8)
        z = MOUNTAINS_Z - rng.uniform(0.0, 1.5)
        profile = [(radius, -2.5), (radius * 0.86, 0.0), (radius * 0.6, height * 0.42), (radius * 0.34, height * 0.74),
                   (radius * 0.14, height * 0.95), (0.0, height)]
        squash = (1.0, rng.uniform(0.55, 0.75))
        s.add(g.lathe(profile, 14, scale_xy=squash), rock, xform(pos=U(x, 0.0, z), rot=(0, 0, rng.uniform(0, 30))))
        cap = [(radius * 0.36, height * 0.72), (radius * 0.16, height * 0.95), (0.0, height + 0.03)]
        s.add(g.lathe([(radius * 0.37, height * 0.68)] + cap, 14, cap_bottom=False, scale_xy=(1.02, squash[1] * 1.02)), ridge,
              xform(pos=U(x, 0.0, z + 0.02), rot=(0, 0, rng.uniform(0, 30))))
        x += radius * rng.uniform(1.0, 1.3)
    # Hills: soft lumps in front of the mountains, a lighter one here and there.
    x = -20.0
    i = 0
    while x <= 20.0:
        r = rng.uniform(1.6, 2.3)
        part = hill_light if i % 3 == 1 else hill
        s.add(blob(r, 500 + i, 0.08, 2, flat_bottom=-0.2, scale=(1.4, 0.8, rng.uniform(0.3, 0.42))), part,
              xform(pos=U(x, -0.3, HILLS_Z - rng.uniform(-0.6, 0.6))))
        x += r * rng.uniform(1.6, 2.0)
        i += 1
    return s, pal, {"height": 2.4}


# The lot revived (IR.4b, D6 item 3): as each area is cleaned its earth turns to grass (the game paints the ground's
# vertices, TerrainRevival) and what the junk hid comes back, piece by piece, drawn in batches: the park of the art sheet's
# "after" (ficha_models.scenery("after"), approved in D1) cut into pieces the game lays out per area, and the dump's own
# props (the stumps and the broken fence of "before") as pieces that go away. Each piece stands round its own foot, in the
# sheet's metres (the lot's scale is 1): x is the screen's right, y away from the camera, z up.

def lot_slab():
    """The lot's slab without its top: the game lays the top as a grid of vertices it paints from earth to grass
    (StageScene.GroundTop), so the change costs no pixel more (IR.4b, option A1 of the analysis)."""
    pal = f.Palette()
    side = pal.add("paper.dirtside", "#6E5A45")
    s = Shape()
    s.add(rbox(6.2, 7.4 + FIELD_BACK / 2, 0.3, r=0.12, inner=1), side, xform(pos=(0, FIELD_BACK / 2, -0.3)))
    return s, pal, {"height": 0.0}


def lot_stump():
    """A dead stump of the dump with a broken branch (sheet, "before")."""
    pal = f.Palette()
    stump = pal.add("wood.stump", "#6F5A47")
    ring = pal.add("wood.stumpring", "#A88B68")
    s = Shape()
    s.add(lathe([(0.24, 0.0), (0.2, 0.08), (0.18, 0.32), (0.15, 0.36), (0.0, 0.37)], 14), stump)
    s.add(lathe([(0.13, 0.0), (0.0, 0.004)], 14, cap_bottom=False), ring, xform(pos=(0, 0, 0.368)))
    s.add(tube([(0.0, 0.0, 0.3), (0.2, -0.05, 0.62), (0.32, -0.08, 0.7)], 0.05, 8, radius_end=0.02), stump)
    return s, pal, {"height": 0.7}


def lot_fence_post(wire):
    """A post of the dump's broken fence (sheet, "before"), with the sagging wire to the next post or without it (a gap);
    the game tilts each post its own way."""
    pal = f.Palette()
    wood = pal.add("wood.post", "#8F6B48")
    s = Shape()
    s.add(rbox(0.06, 0.06, 0.45, r=0.02), wood, xform(pos=(0, 0, 0.42)))
    if wire:
        metal = pal.add("metal.wire", "#7E8790")
        s.add(rbox(0.5, 0.012, 0.012, r=0.004), metal, xform(pos=(0.52, 0, 0.6), rot=(0, 4, 0)))
        s.add(rbox(0.46, 0.012, 0.012, r=0.004), metal, xform(pos=(0.5, 0, 0.36), rot=(0, -7, 0)))
    return s, pal, {"height": 0.9}


def park_pal(pal):
    return {
        "leaf": pal.add("paper.leaf", "#4FA35A"),
        "leaf_d": pal.add("paper.leafdark", "#3C8A4F"),
        "leaf_l": pal.add("paper.leaflight", "#7CC067"),
        "trunk": pal.add("wood.trunk", "#8A6444"),
        "petal": [pal.add("paper.petal1", "#FF7A8A"), pal.add("paper.petal2", "#FFD45A"), pal.add("paper.petal3", "#F7F3EA"),
                  pal.add("paper.petal4", "#B58AE6")],
        "heart": pal.add("paper.petalheart", "#F2A33D"),
    }


def park_butterfly(variant):
    """A butterfly's wing for an area's party (D11): a forewing and a smaller hindwing with a dark rim and a spot, hinged at
    the body (the origin) and reaching out along +x; the game draws it twice, mirrored, flapping (no ink or shadow). The
    left one carries the thin body along y."""
    pal = f.Palette()
    wing = pal.add("paper.wing%d" % variant, ("#F29A38", "#7EC8F0")[variant])
    rim = pal.add("paper.wingrim", "#3A2E3F")
    spot = pal.add("paper.wingspot", "#FFF3D6")
    s = Shape()
    for (cx, cy, rx, ry) in ((0.085, 0.035, 0.085, 0.06), (0.065, -0.045, 0.06, 0.045)):
        s.add(sphere(1.0, 10, 4), rim, xform(pos=(cx, cy, 0.0), scale=(rx + 0.01, ry + 0.01, 0.004)))
        s.add(sphere(1.0, 10, 4), wing, xform(pos=(cx, cy, 0.002), scale=(rx, ry, 0.005)))
    s.add(sphere(1.0, 6, 3), spot, xform(pos=(0.11, 0.045, 0.006), scale=(0.02, 0.016, 0.003)))
    s.add(tube([(0.0, -0.06, 0.0), (0.0, 0.065, 0.0)], 0.012, 6, radius_end=0.008), rim)
    return s, pal, {"height": 0.02}


def park_tree(seed):
    """A tree of the park (sheet: a trunk and five leafy blobs), two shapes: a round one and a taller one."""
    pal = f.Palette()
    c = park_pal(pal)
    s = Shape()
    tall = seed == 2
    k = 1.0
    top = 0.95 if tall else 0.8
    s.add(lathe([(0.13, 0.0), (0.1, 0.12), (0.08, top * 0.94), (0.0, top)], 12), c["trunk"])
    # Two roots at the foot, the sheet's trunk otherwise.
    for a in (40, 200):
        r = math.radians(a)
        s.add(tube([(0.0, 0.0, 0.08), (0.2 * math.cos(r), 0.2 * math.sin(r), 0.01)], 0.045, 8, radius_end=0.02), c["trunk"])
    crowns = ((0.0, 0.0, 1.25, 0.5, c["leaf"]), (-0.32, 0.1, 1.0, 0.4, c["leaf"]), (0.33, -0.12, 0.98, 0.42, c["leaf_d"]),
              (0.05, 0.3, 0.92, 0.38, c["leaf_d"]), (0.08, -0.05, 1.6, 0.3, c["leaf_l"]))
    if tall:
        crowns = ((0.0, 0.0, 1.35, 0.44, c["leaf"]), (-0.26, 0.08, 1.08, 0.36, c["leaf_d"]), (0.27, -0.1, 1.1, 0.37, c["leaf"]),
                  (0.03, 0.22, 1.0, 0.34, c["leaf_d"]), (0.05, -0.04, 1.78, 0.3, c["leaf_l"]), (0.0, 0.05, 2.05, 0.2, c["leaf_l"]))
    for i, (dx, dy, dz, r, part) in enumerate(crowns):
        # the three big crowns smooth, the small ones a step coarser (IR.4b, D11: the park within the triangle budget)
        s.add(blob(r * k, seed * 10 + i, 0.18, 2 if i < 3 else 1, waves=8), part, xform(pos=(dx * k, dy * k, dz * k)))
    return s, pal, {"height": 2.3 if tall else 1.9}


def park_bush(variant):
    """A round bush with flowers (sheet), in two colourings of the flowers."""
    pal = f.Palette()
    c = park_pal(pal)
    s = Shape()
    s.add(blob(0.3, 400 + variant, 0.14, 2, scale=(1.2, 1.0, 0.75)), c["leaf_d"], xform(pos=(0, 0, 0.16)))
    s.add(blob(0.18, 420 + variant, 0.14, 1, scale=(1.1, 1.0, 0.8)), c["leaf"], xform(pos=(0.12, -0.08, 0.3)))
    colours = (c["petal"][0], c["petal"][2]) if variant == 0 else (c["petal"][1], c["petal"][3])
    for i, a in enumerate((20, 100, 165, 230, 300)):
        r = math.radians(a)
        x, y = 0.3 * math.cos(r), 0.24 * math.sin(r)
        z = 0.26 + 0.06 * (i % 2)
        s.add(sphere(0.07, 6, 4), colours[i % 2], xform(pos=(x, y, z)))
        s.add(sphere(0.03, 4, 2), c["heart"], xform(pos=(x, y - 0.045, z + 0.02)))
    return s, pal, {"height": 0.45}


def park_tuft(variant):
    """A tuft of new grass: a few soft blades in two greens (drawn without ink or shadow)."""
    pal = f.Palette()
    c = park_pal(pal)
    s = Shape()
    for i in range(5):
        a = math.radians(i * 72 + 15 * variant)
        lean = 0.05 + 0.02 * (i % 2)
        h = 0.16 + 0.05 * ((i + variant) % 3)
        base = (0.04 * math.cos(a), 0.04 * math.sin(a), 0.0)
        s.add(tube([base, (base[0] + lean * math.cos(a), base[1] + lean * math.sin(a), h)], 0.028, 6, radius_end=0.006),
              c["leaf_l"] if i % 2 else c["leaf"])
    return s, pal, {"height": 0.22}


def park_flowers(variant):
    """A patch of small flowers on stems (drawn without ink or shadow)."""
    pal = f.Palette()
    c = park_pal(pal)
    s = Shape()
    spots = ((0.0, 0.0, 0.2), (0.1, 0.06, 0.15), (-0.09, 0.05, 0.17), (0.04, -0.09, 0.13))
    for i, (x, y, h) in enumerate(spots):
        s.add(tube([(x, y, 0.0), (x, y, h)], 0.012, 5), c["leaf_d"])
        colour = c["petal"][(i + variant * 2) % 4]
        for p in range(4):
            a = 2 * math.pi * p / 4 + 0.4 * i
            s.add(sphere(0.028, 6, 3), colour, xform(pos=(x + 0.03 * math.cos(a), y + 0.03 * math.sin(a), h)))
        s.add(sphere(0.02, 6, 3), c["heart"], xform(pos=(x, y, h + 0.012)))
    s.add(blob(0.08, 70 + variant, 0.15, 1, scale=(1.4, 1.0, 0.5)), c["leaf"], xform(pos=(0.0, 0.0, 0.02)))
    return s, pal, {"height": 0.22}


def park_pond():
    """The pond where the villain stood (sheet): a stone rim, the water, stones round it, lily pads and reeds."""
    pal = f.Palette()
    c = park_pal(pal)
    rim = pal.add("paper.stone", "#C9C2B5")
    water = pal.add("glow.water", "#5FB8E0")
    water_l = pal.add("glow.waterlight", "#9AD6EE")
    stone = pal.add("paper.rock", "#A9A49A")
    s = Shape()
    sx, sy = 1.3, 0.85
    s.add(lathe([(1.3, 0.0), (1.35, 0.06), (1.3, 0.12), (1.15, 0.12), (1.12, 0.04)], 28, scale_xy=(sx, sy)), rim)
    s.add(lathe([(1.15, 0.0), (1.15, 0.07), (0.0, 0.07)], 28, scale_xy=(sx, sy)), water)
    for (px, py, r) in ((-0.35, 0.2, 0.22), (0.45, -0.25, 0.16)):  # light on the water
        s.add(lathe([(r, 0.0), (0.0, 0.004)], 16, cap_bottom=False, scale_xy=(1.8, 0.5)), water_l, xform(pos=(px, py, 0.07)))
    for i in range(16):  # stones round the rim
        a = 2 * math.pi * i / 16 + 0.1
        s.add(blob(0.16 + 0.05 * (i % 3), 500 + i, 0.2, 0, scale=(1.2, 1.0, 0.6)), stone,
              xform(pos=(1.42 * sx * math.cos(a), 1.42 * sy * math.sin(a), 0.06)))
    for (px, py) in ((-0.5, -0.3), (0.6, 0.3), (0.1, -0.5)):  # lily pads, two with a flower
        s.add(cylinder(0.2, 0.02, 0.005, 14), c["leaf_d"], xform(pos=(px, py, 0.07)))
        if py > -0.4:
            s.add(sphere(0.05, 10, 6), c["petal"][0], xform(pos=(px + 0.05, py, 0.11)))
    for (px, py) in ((1.45, 0.55), (1.6, 0.35), (-1.5, 0.5)):  # reeds at the back
        for j in range(3):
            h = 0.45 + 0.1 * j
            x, y = px + 0.06 * j, py + 0.03 * (j % 2)
            s.add(tube([(x, y, 0.05), (x + 0.03, y, h)], 0.015, 5), c["leaf"])
            s.add(tube([(x + 0.03, y, h - 0.04), (x + 0.03, y, h + 0.1)], 0.03, 6), c["trunk"])
    return s, pal, {"height": 0.7}


def park_bench():
    """A bench of the park (sheet: wooden seat and back on dark metal legs), facing the camera."""
    pal = f.Palette()
    wood = pal.add("wood.post", "#8F6B48")
    metal = pal.add("metal.lamp", "#3E4A5A")
    s = Shape()
    for dz, dy in ((0.38, 0.0), (0.62, 0.17)):
        s.add(rbox(0.55, 0.09 if dz < 0.5 else 0.03, 0.03 if dz < 0.5 else 0.09, r=0.015), wood, xform(pos=(0, dy, dz)))
    for x in (-0.45, 0.45):
        s.add(rbox(0.04, 0.12, 0.19, r=0.012), metal, xform(pos=(x, 0.03, 0.19)))
        s.add(rbox(0.03, 0.03, 0.17, r=0.01), metal, xform(pos=(x, 0.16, 0.52)))
    return s, pal, {"height": 0.75}


def park_lamp():
    """A lamp post of the park (sheet)."""
    pal = f.Palette()
    metal = pal.add("metal.lamp", "#3E4A5A")
    lampc = pal.add("glow.lamp", "#FFE07A")
    s = Shape()
    s.add(cylinder(0.09, 0.08, 0.02, 12), metal)
    s.add(cylinder(0.05, 1.6, 0.01, 12), metal)
    s.add(lathe([(0.12, 0.0), (0.14, 0.05), (0.1, 0.2), (0.0, 0.24)], 14), lampc, xform(pos=(0, 0, 1.6)))
    s.add(lathe([(0.15, 0.0), (0.06, 0.06), (0.0, 0.07)], 14), metal, xform(pos=(0, 0, 1.82)))
    return s, pal, {"height": 1.9}


def park_fence():
    """A bay of the painted fence at the back (sheet): a post and a rail to the next post."""
    pal = f.Palette()
    paint = pal.add("wood.fence", "#F2EEE4")
    s = Shape()
    s.add(rbox(0.05, 0.05, 0.36, r=0.02), paint, xform(pos=(0, 0, 0.36)))
    s.add(sphere(0.06, 10, 6), paint, xform(pos=(0, 0, 0.74)))
    for z in (0.3, 0.52):
        s.add(rbox(0.5, 0.02, 0.035, r=0.01), paint, xform(pos=(0.52, 0, z)))
    return s, pal, {"height": 0.8}


def park_stone():
    """A flat stone of the path (sheet), lying on the grass."""
    pal = f.Palette()
    spot = pal.add("paper.path", "#E2CFA4")
    s = Shape()
    s.add(rbox(0.26, 0.19, 0.02, r=0.04, inner=1), spot, xform(pos=(0, 0, 0.0)))
    return s, pal, {"height": 0.02}



# The tantrum's leftovers (IR.4h, D13 and D14): the junk turned gold when the Bibopzis dodged it, the workshop where a struck
# Bibopzi is mended, and the villain turned into a flower bed of the park.

def gold_item(kind):
    """An item of the line in gold (D13: the junk the Bibopzis dodged), by the gold recolour every world's junk shares
    (beach_models.gold_of): the same shape on a warm gold ramp by lightness, a little four-point glint on top."""
    top = {"bottle": 0.47, "can": 0.36, "box": 0.3, "bag": 0.4, "tire": 0.3, "plank": 0.08}[kind]
    return b.gold_of(item(kind), top)


def workshop():
    """The Bibopzis' workshop (D13): a small striped awning on two posts over a workbench with a vise, a red toolbox, a
    pegboard of tools and an oil can; it faces the camera (-y)."""
    pal = f.Palette()
    wood = pal.add("wood.bench", "#A07A52")
    wood_d = pal.add("wood.benchdark", "#7C5B3C")
    metal = pal.add("metal.tool", "#7F8C99")
    metal_d = pal.add("metal.tooldark", "#3E4A5A")
    red = pal.add("plastic.toolbox", "#D9473B")
    orange = pal.add("plastic.awning", "#FF7A2F")
    cream = pal.add("plastic.awningstripe", "#F7F3EA")
    board = pal.add("paper.pegboard", "#D8C49A")
    s = Shape()
    # the bench: top, four legs, a shelf
    s.add(rbox(0.5, 0.2, 0.03, r=0.012), wood, xform(pos=(0, 0, 0.5)))
    for x in (-0.44, 0.44):
        for y in (-0.15, 0.15):
            s.add(rbox(0.03, 0.03, 0.24, r=0.01), wood_d, xform(pos=(x, y, 0.24)))
    s.add(rbox(0.46, 0.16, 0.015, r=0.008), wood_d, xform(pos=(0, 0, 0.16)))
    # the pegboard behind and its tools: a wrench, a hammer, a screwdriver and a gear
    s.add(rbox(0.5, 0.015, 0.24, r=0.01), board, xform(pos=(0, 0.21, 0.82)))
    s.add(tube([(-0.32, 0.19, 0.68), (-0.32, 0.19, 0.92)], 0.018, 6), metal)
    s.add(cylinder(0.045, 0.02, 0.004, 10), metal, xform(pos=(-0.32, 0.19, 0.95), rot=(90, 0, 0)))
    s.add(rbox(0.012, 0.01, 0.12, r=0.005), wood_d, xform(pos=(-0.12, 0.19, 0.78)))
    s.add(rbox(0.06, 0.02, 0.025, r=0.008), metal_d, xform(pos=(-0.12, 0.19, 0.91)))
    s.add(tube([(0.06, 0.19, 0.7), (0.06, 0.19, 0.8)], 0.02, 6), red)
    s.add(tube([(0.06, 0.19, 0.8), (0.06, 0.19, 0.93)], 0.008, 5), metal)
    s.add(cylinder(0.08, 0.025, 0.005, 12), metal, xform(pos=(0.3, 0.19, 0.84), rot=(90, 0, 0)))
    s.add(g.wedge_teeth(8, 0.03, 0.03, 0.025, 0.06), metal, xform(pos=(0.3, 0.19, 0.92)))
    # the vise on the bench's left, the toolbox on its right
    s.add(rbox(0.07, 0.06, 0.05, r=0.012), metal_d, xform(pos=(-0.36, -0.12, 0.58)))
    s.add(rbox(0.07, 0.015, 0.04, r=0.008), metal, xform(pos=(-0.36, -0.19, 0.6)))
    s.add(tube([(-0.44, -0.2, 0.6), (-0.28, -0.2, 0.6)], 0.01, 5), metal)
    s.add(rbox(0.13, 0.08, 0.06, r=0.015, inner=1), red, xform(pos=(0.28, -0.04, 0.59)))
    s.add(rbox(0.135, 0.085, 0.012, r=0.006), metal_d, xform(pos=(0.28, -0.04, 0.66)))
    s.add(tube([(0.2, -0.04, 0.67), (0.22, -0.04, 0.72), (0.34, -0.04, 0.72), (0.36, -0.04, 0.67)], 0.012, 6), metal_d)
    # the oil can on the floor
    s.add(lathe([(0.07, 0.0), (0.075, 0.1), (0.05, 0.14), (0.0, 0.15)], 12), red, xform(pos=(0.52, -0.22, 0.0)))
    s.add(tube([(0.52, -0.22, 0.13), (0.55, -0.3, 0.22)], 0.012, 5, radius_end=0.006), metal, )
    # the awning: two posts and a striped roof sloping to the front
    for x in (-0.58, 0.58):
        s.add(cylinder(0.025, 1.22, 0.008, 8), metal_d, xform(pos=(x, 0.24, 0.0)))
    for i in range(6):
        x = -0.55 + 0.22 * i
        s.add(rbox(0.11, 0.3, 0.012, r=0.006), orange if i % 2 == 0 else cream,
              xform(pos=(x + 0.11, 0.0, 1.18), rot=(-14, 0, 0)))
    for i in range(6):  # the scalloped hem at the front
        x = -0.55 + 0.22 * i + 0.11
        s.add(sphere(0.11, 10, 4), orange if i % 2 == 0 else cream, xform(pos=(x, -0.29, 1.1), scale=(1.0, 0.1, 0.55)))
    return s, pal, {"height": 1.3}


def montao_bed():
    """The villain in the park (D14): its heap grown over with grass and flowers, its cone worn crooked, and a face that is
    content against its will (heavy lids, a small lopsided smile); a third of its size, it faces the camera (-y)."""
    pal = f.Palette()
    c = park_pal(pal)
    cone = pal.add("plastic.cone", "#FF7A2F")
    stripe = pal.add("plastic.conestripe", "#F7F3EA")
    earth = pal.add("paper.earth", "#8A6A4A")
    s = Shape()
    k = 0.45
    s.add(blob(1.0 * k, 11, 0.1, 2, scale=(1.4, 1.05, 0.8), flat_bottom=-0.55), c["leaf"], xform(pos=(0, 0, 0.46 * k)))
    s.add(blob(0.62 * k, 12, 0.12, 2, scale=(1.0, 0.95, 0.85)), c["leaf_d"], xform(pos=(0.05 * k, 0.1 * k, 1.05 * k)))
    s.add(lathe([(1.5 * k, 0.0), (1.45 * k, 0.05), (1.2 * k, 0.07), (0.0, 0.07)], 20, scale_xy=(1.0, 0.8)), earth)
    import random
    rng = random.Random(77)
    for i in range(18):  # flowers dotted over the mound, none on the face
        a = rng.uniform(0, 2 * math.pi)
        up = rng.uniform(0.25, 0.95)
        x, y = 1.3 * k * math.cos(a) * (1.0 - 0.45 * up), 0.95 * k * math.sin(a) * (1.0 - 0.45 * up)
        if y < -0.2 * k and abs(x) < 0.6 * k:
            continue
        z = 0.46 * k + 0.75 * k * up
        colour = c["petal"][i % 4]
        for p in range(5):
            t = 2 * math.pi * p / 5 + i
            s.add(sphere(0.05, 6, 3), colour, xform(pos=(x + 0.055 * math.cos(t), y + 0.055 * math.sin(t), z)))
        s.add(sphere(0.034, 6, 3), c["heart"], xform(pos=(x, y, z + 0.02)))
    for side in (-1.0, 1.0):  # two leaves as the arms, folded in front
        s.add(blob(0.16, 90 + int(side), 0.12, 1, scale=(1.6, 0.6, 0.7)), c["leaf_l"],
              xform(pos=(side * 0.5, -0.36, 0.28), rot=(0, side * 20, side * 25)))
    f.add_face(s, pal, center=(0.02, -0.44, 0.58), spacing=0.14, eye=0.11, mood="defeated", brow_part=c["leaf_d"],
               look=(0.15, -0.2), lid_part=c["leaf"])
    inner = pal.add("ink.mouth", f.INK_INNER)
    s.add(tube([(-0.09, -0.47, 0.43), (-0.02, -0.485, 0.405), (0.06, -0.48, 0.42), (0.1, -0.465, 0.45)], 0.014, 6), inner)
    hat = xform(pos=(0.12, 0.05, 0.98), rot=(-8, 18, 0))
    s.add(rbox(0.13, 0.13, 0.02, r=0.01), cone, hat)
    s.add(lathe([(0.095, 0.02), (0.022, 0.28), (0.0, 0.29)], 16, cap_top=False), cone, hat)
    s.add(lathe([(0.075, 0.08), (0.076, 0.09), (0.055, 0.15), (0.053, 0.14)], 16, cap_bottom=False, cap_top=False), stripe, hat)
    return s, pal, {"height": 1.3}

# The first lot: the line's upgraded machines in their four models (wood with metal straps, steel blue with
# rivets, safety bands and beacon, bigger and doubled: the sheet's tiers 0-3, the game's levels 0, 10, 25 and 50), the
# press, the villain in its three moods (angry, worried, defeated), the lot's ground and fixed props (the loose junk is
# laid per area by the game, IR.4), the items and the bale.
# The crew's gear (IR.5d, D19): past the 8th Bibopzi every level is a bigger backpack or new shoes. The backpack hangs on a
# Bibopzi's back (the game places it behind the figure, its outer face away from the way it goes); the shoes are a pair under
# its feet, the toes along the way it goes (Unity +z = Blender -y). Unity metres at the figure's size.
def crew_backpack():
    pal = f.Palette()
    pack = pal.add("plastic.pack", "#2F9C8F")
    pack_d = pal.add("plastic.packdark", "#226F67")
    flap = pal.add("plastic.packflap", "#F2B33D")
    strap = pal.add("plastic.strap", "#2B2C33")
    buckle = pal.add("metal.buckle", "#C9D3DA")
    s = Shape()
    s.add(rbox(0.12, 0.065, 0.15, r=0.04, inner=1), pack, xform(pos=(0, 0.02, 0.15)))
    s.add(rbox(0.125, 0.07, 0.05, r=0.035), flap, xform(pos=(0, 0.025, 0.27)))
    s.add(rbox(0.08, 0.03, 0.06, r=0.02), pack_d, xform(pos=(0, 0.09, 0.1)))
    for x in (-0.05, 0.05):
        s.add(rbox(0.012, 0.008, 0.03, r=0.004), strap, xform(pos=(x, 0.098, 0.22)))
        s.add(rbox(0.014, 0.006, 0.01, r=0.003), buckle, xform(pos=(x, 0.1, 0.19)))
        s.add(tube([(x * 1.6, -0.04, 0.27), (x * 1.8, -0.06, 0.15), (x * 1.6, -0.04, 0.04)], 0.012, 6), strap)
    s.add(tube([(-0.04, 0.0, 0.31), (0.0, 0.0, 0.34), (0.04, 0.0, 0.31)], 0.01, 6), strap)
    return s, pal, {"height": 0.35}


def crew_shoes():
    pal = f.Palette()
    upper = pal.add("plastic.shoe", "#D9473B")
    sole = pal.add("plastic.sole", "#F7F3EA")
    lace = pal.add("plastic.lace", "#F7F3EA")
    stripe = pal.add("plastic.shoestripe", "#2B2C33")
    s = Shape()
    for x in (-0.065, 0.065):
        s.add(rbox(0.04, 0.085, 0.012, r=0.01), sole, xform(pos=(x, -0.005, 0.012)))
        s.add(blob(0.05, 31 if x < 0 else 32, 0.04, 2, scale=(0.8, 1.55, 0.7), flat_bottom=-0.02), upper, xform(pos=(x, 0.005, 0.03)))
        s.add(sphere(0.03, 10, 5), sole, xform(pos=(x, -0.06, 0.025), scale=(1.15, 0.9, 0.7)))
        for k in range(3):
            s.add(rbox(0.022, 0.004, 0.004, r=0.002), lace, xform(pos=(x, -0.02 + 0.022 * k, 0.062 - 0.004 * k)))
        s.add(rbox(0.004, 0.035, 0.008, r=0.002), stripe, xform(pos=(x + (0.041 if x > 0 else -0.041), 0.02, 0.035)))
    return s, pal, {"height": 0.08}


# The machines' bodies take the paint of the seed shop (D19): their body colour is the kit's vinyl accent (UV3.x = 1), so the
# game repaints every machine with one global colour and no new material or draw (ToonVinylAccent).
PAINTED_PARTS = ("wood.body", "metal.body")


def painted(build):
    def wrapped():
        s, pal, meta = build()
        for index, entry in enumerate(pal.entries):
            if entry["name"] in PAINTED_PARTS:
                pal.entries[index] = simple_mesh.palette_entry(entry["name"], entry["srgb"], entry["tint"], accent=True)
        return s, pal, meta
    return wrapped


MODELS = {
    "montao_angry": lambda: f.villain_heap("angry"),
    "montao_worried": lambda: f.villain_heap("worried"),
    "montao_defeated": lambda: f.villain_heap("defeated"),
    "press_1_screw": press_screw,
    "crusher_4_gear": lambda: crusher_gear(3),
    "belt_cleat_wood": lambda: belt_cleat(True),
    "belt_cleat_steel": lambda: belt_cleat(False),
    "bale_table": bale_table,
    "bale": lambda: bale(0),
    "ground_lot1": lot_slab,
    "lot1_stump": lot_stump,
    "lot1_fence_post": lambda: lot_fence_post(False),
    "lot1_fence_wire": lambda: lot_fence_post(True),
    "park_tree_round": lambda: park_tree(1),
    "park_tree_tall": lambda: park_tree(2),
    "park_bush_pink": lambda: park_bush(0),
    "park_bush_yellow": lambda: park_bush(1),
    "park_tuft": lambda: park_tuft(0),
    "park_flowers_warm": lambda: park_flowers(0),
    "park_flowers_cool": lambda: park_flowers(1),
    "park_pond": park_pond,
    "park_bench": park_bench,
    "park_lamp": park_lamp,
    "park_fence": park_fence,
    "park_stone": park_stone,
    "park_butterfly_orange": lambda: park_butterfly(0),
    "park_butterfly_blue": lambda: park_butterfly(1),
}
for _tier in range(4):
    MODELS[f"funnel_{_tier + 1}"] = (lambda t=_tier: f.funnel(t))
    MODELS[f"belt_{_tier + 1}"] = (lambda t=_tier: f.belt(t, cleats=False))
    MODELS[f"crusher_{_tier + 1}"] = (lambda t=_tier: f.crusher(t, rollers=False))
    MODELS[f"crusher_{_tier + 1}_roller"] = (lambda t=_tier: crusher_roller(t))
    MODELS[f"belt_curve_{_tier + 1}"] = (lambda t=_tier: belt_curve(t))
    MODELS[f"press_{_tier + 1}"] = (lambda t=_tier: press(t))
    MODELS[f"press_{_tier + 1}_plate"] = (lambda t=_tier: press_plate(t))
    MODELS[f"truck_{_tier + 1}"] = (lambda t=_tier: truck(t))
    if _tier > 0:
        MODELS[f"press_{_tier + 1}_ram"] = (lambda t=_tier: press_ram(t))
        MODELS[f"bale_{_tier + 1}"] = (lambda t=_tier: bale(t))
MODELS["backdrop_lot1"] = backdrop
for _kind in ("bottle", "can", "box", "bag", "tire", "plank"):
    MODELS[f"item_{_kind}"] = (lambda k=_kind: item(k))
for _kind in ("bottle", "can", "box", "bag"):
    MODELS[f"item_{_kind}_gold"] = (lambda k=_kind: gold_item(k))
MODELS["workshop"] = workshop
MODELS["montao_bed"] = montao_bed
MODELS["crew_backpack"] = crew_backpack
MODELS["crew_shoes"] = crew_shoes
MODELS.update(b.MODELS)
MODELS.update(sm.MODELS)
for _name in [k for k in MODELS if k.startswith(("funnel_", "belt_", "crusher_", "washer_", "magnet_", "press_")) and k[-1].isdigit()]:
    MODELS[_name] = painted(MODELS[_name])


def main():
    if not bpy.app.version_string.startswith(BLENDER):
        raise SystemExit(f"Blender {BLENDER} is pinned; this is {bpy.app.version_string}")
    os.makedirs(OUT, exist_ok=True)
    scripts = [os.path.join(HERE, name) for name in ("stage_models.py", "beach_models.py", "scrap_models.py", "ficha_models.py", "ir_geometry.py")]
    scripts.append(os.path.join(KIT, "simple_mesh.py"))
    total = 0
    for name, build in MODELS.items():
        shape, pal, meta = build()
        mesh = f.to_mesh(name, shape)
        tris, verts = simple_mesh.export(
            mesh, os.path.join(OUT, f"{name}.json"), name=name, level=LEVEL, palette=pal.entries,
            part_color=lambda part: part, vertex_data=lambda part, p: ((0.0, 0.0), (0.0, 0.0, 0.0, 0.0)),
            normal_override=lambda part, p: None, meta=meta, script_paths=scripts, blender_version=bpy.app.version_string)
        total += tris
        print(f"[stage] {name}: {tris} triangles, {verts} vertices")
    print(f"[stage] {len(MODELS)} models, {total} triangles")


if __name__ == "__main__":
    try:
        main()
    except SystemExit as e:
        if e.code not in (None, 0):
            print(f"[stage] FAILED: {e.code}")
            sys.stdout.flush()
            os._exit(1)
    except Exception as e:  # noqa: BLE001 - shown to run.sh as a failure line
        import traceback
        traceback.print_exc()
        print(f"[stage] FAILED: {e}")
        sys.stdout.flush()
        os._exit(1)
