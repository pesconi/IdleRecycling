"""The Praia's models (IR.5b, decision D18: world 2): the Washer of the line in its four models with its spinning brush, the
boss Marolao (the Montao's skeleton with a new silhouette and colours, D14) and his bed in the finished beach, the beach's
lot in the same slots as the Lixao's (LotRevival.Looks: what goes away and what comes back), the beach junk with its gold,
and the tantrum's wave and soaked machine. Built in plain Python on ficha_models.py and ir_geometry.py and registered in
stage_models.py (MODELS.update), which writes them with every other model of the game and hashes this script with them.

Frames as in stage_models.py: x is the screen's right of the model, -y faces the camera, z up, the origin at the model's
foot; the backdrop is laid out in Unity metres through U(). Seeded randomness only: two runs give the same bytes.
"""

import math
import random

import simple_mesh
import ficha_models as f
import ir_geometry as g
from ir_geometry import Shape, xform, rbox, blob, sphere, tube, cylinder, lathe, torus

# Shared with stage_models.py (FIELD_BACK, HILLS_Z): the beach's backdrop hides the same far-ground edge.
FIELD_BACK = 2.5
HILLS_Z = -13.6

# The Washer's tunnel (sheet units; the game scales the line by 0.8). It straddles the straight belt of any model: the
# biggest belt (k 1.5) is 0.36 to each side of the line with its rails at 0.42 and carries items up to ~0.98 over the
# ground, so the walls stand from WASHER_INNER outwards and the roof's underside never comes below WASHER_CLEAR.
WASHER_K = (1.0, 1.15, 1.32, 1.5)
WASHER_INNER = 0.62
WASHER_CLEAR = 1.22
# The brush spins across the belt just over the items, at the same place in every model.
BRUSH_AT = (0.0, 0.0, 1.1)
BRUSH_LENGTH = 0.55
BRUSH_RADIUS = 0.12

WATER = "#5FB8E0"
WATER_LIGHT = "#9AD6EE"
FOAM = "#F4FBFB"


def U(x, y, z):
    """A point given in Unity's frame (x right, y up, z towards the camera) in Blender's (as stage_models.U)."""
    return (-x, -z, y)


# --- shapes these models share ----------------------------------------------------------------------------------------

def sweep_var(points, profiles):
    """ir_geometry.sweep with a section of its own at every point (a blade that narrows, a ribbon that waves); every
    section has the same number of corners. The path must never run straight up (its side is horizontal)."""
    n = len(points)
    m = len(profiles[0])
    verts, faces, centers = [], [], []
    for i, p in enumerate(points):
        t = g.vnorm(g.vsub(points[min(i + 1, n - 1)], points[max(i - 1, 0)]))
        side = g.vnorm(g.vcross((0.0, 0.0, 1.0), t))
        up = g.vcross(t, side)
        prof = profiles[i]
        mid = (sum(q[0] for q in prof) / m, sum(q[1] for q in prof) / m)
        centers.append(g.vadd(p, g.vadd(g.vmul(side, mid[0]), g.vmul(up, mid[1]))))
        for a, b in prof:
            verts.append(g.vadd(p, g.vadd(g.vmul(side, a), g.vmul(up, b))))
    for i in range(n - 1):
        for j in range(m):
            k = (j + 1) % m
            faces.append((i * m + j, i * m + k, (i + 1) * m + k, (i + 1) * m + j))

    def nearest(c):
        best, best_d = centers[0], 1e9
        for q in centers:
            d = g.vlen(g.vsub(c, q))
            if d < best_d:
                best, best_d = q, d
        return best

    faces = g._orient(verts, faces, nearest)
    for ring, ahead in ((0, -1.0), (n - 1, 1.0)):
        t = g.vnorm(g.vsub(points[min(ring + 1, n - 1)], points[max(ring - 1, 0)]))
        c = len(verts)
        verts.append(centers[ring])
        for j in range(m):
            face = (c, ring * m + j, ring * m + (j + 1) % m)
            pts = [verts[i] for i in face]
            normal = g.vcross(g.vsub(pts[1], pts[0]), g.vsub(pts[2], pts[0]))
            faces.append(face if g.vdot(normal, t) * ahead >= 0.0 else tuple(reversed(face)))
    return verts, faces


def blade(points, widths, thick=0.012, ridge=0.02):
    """A flat leaf or ribbon along a path: a diamond section of half-width widths[i] with a raised ridge."""
    return sweep_var(points, [[(-w, 0.0), (0.0, -thick), (w, 0.0), (0.0, ridge * min(1.0, w * 8.0) + thick * 0.5)]
                              for w in widths])


def arc_sheet(profile, a0, a1, segments):
    """A surface of revolution about z over the angles a0..a1 (degrees), one-sided, facing up and out: a stripe laid on a
    solid underneath it (an umbrella's canopy)."""
    verts, faces = [], []
    for radius, z in profile:
        for j in range(segments + 1):
            a = math.radians(a0 + (a1 - a0) * j / segments)
            verts.append((radius * math.cos(a), radius * math.sin(a), z))
    w = segments + 1
    for i in range(len(profile) - 1):
        for j in range(segments):
            faces.append((i * w + j, i * w + j + 1, (i + 1) * w + j + 1, (i + 1) * w + j))
    return verts, g._orient(verts, faces, lambda c: (0.0, 0.0, -10.0))


def drop(s, part, pos, size=0.03, stretch=1.8):
    """A drop of water hanging (stretched down)."""
    s.add(sphere(size, 8, 5), part, xform(pos=pos, scale=(1.0, 1.0, stretch)))


def starfish(s, body, dots, transform, size=1.0):
    """A starfish lying flat: five tapering arms round a middle, with light dots along them."""
    k = size
    s.add(sphere(0.04 * k, 8, 4), body, g.chain(xform(pos=(0, 0, 0.012 * k), scale=(1.0, 1.0, 0.45)), transform))
    for i in range(5):
        a = math.radians(90 + 72 * i)
        tip = (0.11 * k * math.cos(a), 0.11 * k * math.sin(a), 0.006 * k)
        mid = (0.06 * k * math.cos(a + 0.12), 0.06 * k * math.sin(a + 0.12), 0.014 * k)
        s.add(tube([(0.0, 0.0, 0.014 * k), mid, tip], 0.03 * k, 5, radius_end=0.01 * k), body,
              g.chain(xform(scale=(1.0, 1.0, 0.6)), transform))
        s.add(sphere(0.008 * k, 4, 2), dots, g.chain(xform(pos=(0.06 * k * math.cos(a), 0.06 * k * math.sin(a), 0.026 * k)), transform))


def scallop(s, shell, ridge, transform, size=1.0):
    """A scallop shell lying flat: a fan with raised ribs and a little hinge."""
    k = size
    s.add(sphere(0.065 * k, 10, 5), shell, g.chain(xform(pos=(0, 0.0, 0.0), scale=(1.0, 0.9, 0.34)), transform))
    for i in range(5):
        a = math.radians(50 + 20 * i)
        s.add(tube([(0.0, -0.035 * k, 0.016 * k), (0.05 * k * math.cos(a), -0.035 * k + 0.075 * k * math.sin(a), 0.017 * k)],
                   0.007 * k, 4), ridge, transform)
    s.add(sphere(0.016 * k, 6, 3), ridge, g.chain(xform(pos=(0, -0.052 * k, 0.006 * k), scale=(1.6, 0.8, 0.6)), transform))


def conch(s, shell, lip, transform, size=1.0):
    """A spiral shell lying on its side: stacked whorls narrowing to a point, a pink lip at the mouth."""
    k = size
    prof = [(0.0, 0.0), (0.035 * k, 0.01 * k), (0.045 * k, 0.03 * k), (0.036 * k, 0.05 * k), (0.04 * k, 0.065 * k),
            (0.026 * k, 0.085 * k), (0.028 * k, 0.098 * k), (0.012 * k, 0.12 * k), (0.0, 0.135 * k)]
    s.add(lathe(prof, 10), shell, g.chain(xform(rot=(0, 80, 0), pos=(0.0, 0.0, 0.04 * k)), transform))
    s.add(sphere(0.03 * k, 8, 4), lip, g.chain(xform(pos=(-0.005 * k, -0.025 * k, 0.04 * k), scale=(0.8, 0.5, 1.0)), transform))


def dune_tuft(s, parts, transform, size=1.0, seed=0):
    """A few blades of dune grass leaning with the sea wind."""
    rng = random.Random(seed)
    for i in range(5):
        a = math.radians(i * 72 + rng.uniform(-20, 20))
        h = (0.18 + 0.08 * rng.random()) * size
        lean = (0.07 + 0.04 * rng.random()) * size
        base = (0.03 * size * math.cos(a), 0.03 * size * math.sin(a), 0.0)
        tip = (base[0] + lean * math.cos(a) + 0.04 * size, base[1] + lean * math.sin(a), h)
        mid = ((base[0] + tip[0]) / 2 - 0.01 * size, (base[1] + tip[1]) / 2, h * 0.55)
        s.add(tube([base, mid, tip], 0.02 * size, 5, radius_end=0.004 * size), parts[i % len(parts)], transform)


# The section of a breaking wave (y away from the camera, z up, height 1.1): the back slope, the crest, the lip curling
# over to the front and its tip turning back, the hollow under it and the face down to the foot.
CURL = [(0.7, 0.0), (0.45, 0.35), (0.22, 0.7), (0.02, 0.98), (-0.22, 1.1), (-0.45, 1.05), (-0.62, 0.9), (-0.66, 0.72),
        (-0.56, 0.64), (-0.44, 0.72), (-0.3, 0.6), (-0.26, 0.32), (-0.34, 0.0)]


def curl(x0, x1, n, depth, height, lean=0.0, base=0.0, y=0.0, ends=(0.3, 0.08)):
    """A breaking wave swept from x0 to x1: CURL scaled by depth (y) and height (z), lower and thinner towards both ends
    (to ends[0] of its depth and ends[1] of its height). Returns the geometry and, per section, its point on the path
    and its (depth, height) scale, for the foam laid along it."""
    pts, profs, env = [], [], []
    for i in range(n):
        t = i / (n - 1)
        e = math.sin(math.pi * t) ** 0.6
        pts.append((x0 + (x1 - x0) * t, y + lean * math.sin(2 * math.pi * t), base))
        env.append((depth * (ends[0] + (1.0 - ends[0]) * e), height * (ends[1] + (1.0 - ends[1]) * e)))
        profs.append([(sy * env[i][0], sz * env[i][1] / 1.1) for sy, sz in CURL])
    # The path runs along +x: a section's side is +y (away from the camera) and its up is z.
    return sweep_var(pts, profs), pts, env


# --- the Washer (D18: the item washed is worth more) -------------------------------------------------------------------

def washer(tier):
    """The Washer in the line's four models: a washing tunnel over the straight belt (origin at the belt's middle on the
    ground). Wood with straps and a hand pump; steel with rivets, a spray bar, a gauge and a tank; safety bands, a beacon,
    a soap tank and a ladder; bigger and doubled with two tanks, pipes and a dryer."""
    pal = f.Palette()
    c = f.machine_pal(pal, tier)
    water = pal.add("glow.water", WATER)
    water_l = pal.add("glow.waterlight", WATER_LIGHT)
    foam = pal.add("plastic.foam", FOAM)
    s = Shape()
    k = WASHER_K[tier]
    Y = WASHER_INNER
    hl = 0.29 + 0.035 * tier  # half its length along the belt
    if tier == 0:
        return washer_wooden(s, pal, c, water, water_l, foam, hl)
    t = 0.06  # half a wall's thickness
    top = WASHER_CLEAR + 0.04 * tier  # the roof's underside
    roof_h = 0.09 + 0.02 * tier
    front = -(Y + 2 * t)
    for side in (-1, 1):
        wy = side * (Y + t)
        s.add(rbox(hl, t, top / 2, r=0.03, inner=2), c["body"], xform(pos=(0, wy, top / 2)))
        s.add(rbox(hl + 0.045, t + 0.035, 0.045, r=0.015), c["frame"], xform(pos=(0, wy, 0.045)))  # foot rail
        for x in (-hl, hl):  # corner posts
            s.add(rbox(0.04, t + 0.02, top / 2 + 0.01, r=0.014), c["frame"], xform(pos=(x, wy, top / 2)))
    s.add(rbox(hl + 0.06, Y + 2 * t + 0.06, roof_h, r=0.04, inner=2), c["body"], xform(pos=(0, 0, top + roof_h)))
    s.add(rbox(hl + 0.08, Y + 2 * t + 0.08, 0.025, r=0.01), c["frame"], xform(pos=(0, 0, top + 2 * roof_h + 0.01)))
    roof_top = top + 2 * roof_h + 0.035
    # The tunnel's dark mouths and its rubber curtains, cut in strips, at both ends.
    for x in (-hl - 0.005, hl + 0.005):
        s.add(rbox(0.012, Y + 0.02, 0.05, r=0.006), c["inner"], xform(pos=(x, 0, top - 0.04)))
        for i in range(4):
            y = -Y + 0.1 + i * (2 * Y - 0.2) / 3
            s.add(rbox(0.006, 0.13, 0.07, r=0.004), c["rubber"], xform(pos=(x, y, top - 0.12)))
    # Rivets along the roof's front edge and down the posts.
    f.rivets_line(s, c["rivet"], (-hl * 0.9, front - 0.065, top + roof_h), (hl * 0.9, front - 0.065, top + roof_h), 6 + 2 * tier, 0.02)
    # The porthole on the front wall: water and suds turning inside.
    pz = top * 0.58
    pr = 0.15 + 0.015 * tier
    s.add(torus(pr, 0.032, 16, 6), c["steel"], xform(pos=(0, front - 0.012, pz), rot=(90, 0, 0)))
    s.add(cylinder(pr, 0.02, 0.005, 16), water, xform(pos=(0, front + 0.006, pz), rot=(90, 0, 0)))
    s.add(lathe([(pr * 0.55, 0.0), (0.0, 0.003)], 14, cap_bottom=False), water_l,
          xform(pos=(-pr * 0.25, front - 0.016, pz + pr * 0.3), rot=(90, 0, 0), scale=(1.0, 0.45, 1.0)))
    for (bx, bz, br) in ((0.05, -0.05, 0.035), (-0.06, -0.08, 0.025), (0.08, 0.04, 0.02), (-0.02, -0.11, 0.03)):
        s.add(sphere(br, 8, 5), foam, xform(pos=(bx * pr / 0.15, front - 0.018, pz + bz * pr / 0.15), scale=(1.0, 0.4, 1.0)))
    f.rivets_line(s, c["rivet"], (-pr - 0.06, front - 0.01, pz), (-pr - 0.06, front - 0.01, pz), 1, 0.022)
    f.rivets_line(s, c["rivet"], (pr + 0.06, front - 0.01, pz), (pr + 0.06, front - 0.01, pz), 1, 0.022)
    # The spray bar under the front eave: nozzles and the drops they shed.
    bar_z = top + 0.03
    s.add(tube([(-hl + 0.05, front - 0.05, bar_z), (hl - 0.05, front - 0.05, bar_z)], 0.022, 10), c["steel"])
    n = 4 + tier
    for i in range(n):
        x = -hl + 0.09 + i * (2 * hl - 0.18) / (n - 1)
        s.add(cylinder(0.018, 0.045, 0.006, 10), c["frame"], xform(pos=(x, front - 0.05, bar_z - 0.06)))
        drop(s, water_l, (x, front - 0.05, bar_z - 0.1 - 0.03 * (i % 2)), 0.017)
    # The pressure gauge on the front wall's right.
    gx, gz = hl * 0.62, top * 0.84
    s.add(cylinder(0.065, 0.03, 0.008, 16), c["steel"], xform(pos=(gx, front + 0.005, gz), rot=(90, 0, 0)))
    face = pal.add("paper.gauge", "#F7F3EA")
    s.add(cylinder(0.05, 0.012, 0.004, 16), face, xform(pos=(gx, front - 0.022, gz), rot=(90, 0, 0)))
    s.add(rbox(0.004, 0.003, 0.036, r=0.001), c["stripe"], xform(pos=(gx, front - 0.036, gz + 0.012), rot=(0, 35, 0)))
    s.add(sphere(0.008, 6, 4), c["lamp"], xform(pos=(gx, front - 0.038, gz)))
    # The water tank on the roof and its pipe down into the tunnel.
    def tank(x, y, radius, height, part):
        s.add(lathe([(radius, 0.0), (radius, height * 0.86), (radius * 0.8, height * 0.97), (radius * 0.3, height), (0.0, height)], 14),
              part, xform(pos=(x, y, roof_top)))
        for zz in (height * 0.22, height * 0.66):
            s.add(cylinder(radius + 0.012, 0.03, 0.008, 14), c["frame"], xform(pos=(x, y, roof_top + zz)))
        s.add(cylinder(0.035, 0.05, 0.01, 10), c["frame"], xform(pos=(x, y, roof_top + height)))

    tank_r = 0.16 * k
    tank_h = 0.36 * k
    tank(-hl * 0.42, 0.12, tank_r, tank_h, c["band"])
    s.add(tube([(-hl * 0.42 + tank_r, 0.12, roof_top + 0.08), (-hl * 0.42 + tank_r + 0.08, 0.12, roof_top + 0.08),
                (-hl * 0.42 + tank_r + 0.08, 0.12, roof_top - 0.02)], 0.025, 8), c["steel"])
    s.add(lathe([(tank_r * 0.7, 0.0), (0.0, 0.004)], 14, cap_bottom=False), water_l,
          xform(pos=(-hl * 0.42, 0.12, roof_top + tank_h * 0.98)))  # a glint of water at the filler
    if tier >= 2:
        f.hazard_band(s, c, (0, 0, 0.2), hl * 0.92, Y + 2 * t, 0.12 * k, 9)
        f.beacon(s, c, (hl * 0.85, front + 0.05, roof_top), k)
        soap = pal.add("plastic.soap", "#F4A7C1")
        soap_l = pal.add("plastic.soaplight", "#FBD3E2")
        sx = hl * 0.45
        s.add(lathe([(0.1 * k, 0.0), (0.1 * k, 0.2 * k), (0.07 * k, 0.24 * k), (0.035 * k, 0.26 * k), (0.035 * k, 0.3 * k), (0.0, 0.3 * k)], 16),
              soap, xform(pos=(sx, 0.2, roof_top)))
        s.add(cylinder(0.104 * k, 0.05 * k, 0.008, 16), soap_l, xform(pos=(sx, 0.2, roof_top + 0.08 * k)))
        for (bx, by, bz, br) in ((0.0, 0.0, 0.33, 0.045), (0.05, -0.03, 0.37, 0.03), (-0.04, 0.02, 0.4, 0.025)):
            s.add(sphere(br * k, 8, 5), foam, xform(pos=(sx + bx * k, 0.2 + by * k, roof_top + bz * k)))
        for y in (-0.07, 0.07):  # the ladder up the right end
            s.add(rbox(0.014, 0.014, roof_top / 2, r=0.005), c["steel"], xform(pos=(hl + 0.1, y - 0.25, roof_top / 2)))
        for zi in range(6):
            s.add(rbox(0.012, 0.08, 0.012, r=0.005), c["steel"], xform(pos=(hl + 0.1, -0.25, 0.18 + zi * roof_top / 6.4)))
    if tier >= 3:
        tank(-hl * 0.42, -0.32, tank_r * 0.85, tank_h * 0.8, c["band"])
        s.add(tube([(-hl * 0.42, -0.32 + tank_r * 0.85, roof_top + 0.2), (-hl * 0.42, 0.12 - tank_r, roof_top + 0.2)], 0.022, 8), c["steel"])
        s.add(tube([(sx, 0.2 - 0.1 * k, roof_top + 0.1), (sx, -0.05, roof_top + 0.1), (0.0, -0.05, roof_top + 0.12),
                    (-hl * 0.42 + tank_r, -0.05, roof_top + 0.12)], 0.02, 8), c["accent"])
        # The dryer on the exit end (the screen's left): a round housing with a grille and a hub.
        dx = -hl - 0.13
        dz = top * 0.62
        s.add(cylinder(0.26, 0.16, 0.03, 16), c["frame"], xform(pos=(dx + 0.08, -0.3, dz), rot=(0, 90, 0)))
        s.add(torus(0.25, 0.03, 16, 6), c["steel"], xform(pos=(dx - 0.085, -0.3, dz), rot=(0, 90, 0)))
        for a in range(4):
            s.add(rbox(0.008, 0.24, 0.012, r=0.004), c["steel"], xform(pos=(dx - 0.09, -0.3, dz), rot=(a * 45, 0, 0)))
        s.add(sphere(0.05, 10, 6), c["lamp"], xform(pos=(dx - 0.095, -0.3, dz)))
        s.add(rbox(0.06, 0.06, dz / 2, r=0.02), c["frame"], xform(pos=(dx + 0.08, -0.3, dz / 2)))
        f.beacon(s, c, (-hl * 0.85, front + 0.05, roof_top), k)
        f.hazard_band(s, c, (0, 0, top - 0.08), hl * 0.92, Y + 2 * t, 0.08, 9)
        height = roof_top + tank_h + 0.05
    else:
        height = roof_top + max(tank_h, 0.3 * k if tier >= 2 else 0.0) + 0.05
    return s, pal, {"height": height}


def washer_wooden(s, pal, c, water, water_l, foam, hl):
    """The Washer's first model: a wooden tub on four legs over the belt, strapped in metal, a hand pump pouring into it, a
    water barrel on top and drops falling through the slats on the junk below."""
    Y = WASHER_INNER
    legs_h = WASHER_CLEAR
    for x in (-hl + 0.04, hl - 0.04):
        for y in (-(Y + 0.06), Y + 0.06):
            s.add(rbox(0.045, 0.045, legs_h / 2, r=0.014), c["frame"], xform(pos=(x, y, legs_h / 2)))
    for y in (-(Y + 0.06), Y + 0.06):  # a cross brace on each side
        s.add(rbox(hl * 1.05, 0.018, 0.022, r=0.008), c["frame"], xform(pos=(0, y + math.copysign(0.03, y), legs_h * 0.45), rot=(0, 52, 0)))
        s.add(rbox(hl * 0.95, 0.025, 0.03, r=0.01), c["frame"], xform(pos=(0, y, 0.18)))
    tub_h = 0.15
    tz = legs_h + tub_h
    s.add(rbox(hl + 0.05, Y + 0.13, tub_h, r=0.045, inner=2), c["body"], xform(pos=(0, 0, tz)))
    for x in (-0.6, -0.2, 0.2, 0.6):  # plank seams on the front
        s.add(rbox(0.007, 0.01, tub_h * 0.86, r=0.003), c["frame"], xform(pos=(x * hl, -(Y + 0.175), tz)))
    for x in (-hl * 0.72, hl * 0.72):  # metal straps round the tub
        s.add(rbox(0.025, Y + 0.145, tub_h + 0.012, r=0.01), c["band"], xform(pos=(x, 0, tz)))
        f.rivets_line(s, c["rivet"], (x, -(Y + 0.16), tz - tub_h * 0.6), (x, -(Y + 0.16), tz + tub_h * 0.6), 3, 0.016)
    s.add(rbox(hl - 0.01, Y + 0.08, 0.012, r=0.004), water, xform(pos=(0, 0, tz + tub_h - 0.015)))
    s.add(lathe([(0.12, 0.0), (0.0, 0.003)], 12, cap_bottom=False), water_l,
          xform(pos=(0.05, -0.2, tz + tub_h - 0.001), scale=(1.8, 0.6, 1.0)))
    top = tz + tub_h
    for (x, y) in ((-0.15, -0.3), (0.12, 0.1), (-0.05, 0.35), (0.18, -0.12)):  # drops through the slats on the junk
        drop(s, water_l, (x, y, legs_h - 0.04), 0.02, 2.0)
        drop(s, water_l, (x + 0.02, y, legs_h - 0.16), 0.014, 2.0)
    # The barrel on the tub.
    bx, by = -hl * 0.45, 0.32
    s.add(lathe([(0.13, 0.0), (0.155, 0.08), (0.16, 0.16), (0.155, 0.24), (0.13, 0.32), (0.0, 0.32)], 16), c["body"],
          xform(pos=(bx, by, top)))
    for z in (0.05, 0.27):
        s.add(cylinder(0.152, 0.025, 0.006, 16), c["band"], xform(pos=(bx, by, top + z - 0.012)))
    s.add(cylinder(0.11, 0.008, 0.003, 14), water, xform(pos=(bx, by, top + 0.316)))
    # The hand pump pouring into the tub.
    px, py = hl * 0.55, -0.22
    s.add(cylinder(0.06, 0.05, 0.01, 12), c["frame"], xform(pos=(px, py, top)))
    s.add(tube([(px, py, top + 0.04), (px, py, top + 0.42)], 0.038, 10), c["band"])
    s.add(sphere(0.05, 10, 6), c["band"], xform(pos=(px, py, top + 0.44)))
    s.add(tube([(px, py, top + 0.4), (px - 0.12, py, top + 0.5), (px - 0.3, py, top + 0.48)], 0.016, 6), c["steel"])
    s.add(sphere(0.03, 8, 5), c["frame"], xform(pos=(px - 0.3, py, top + 0.48)))
    s.add(tube([(px, py - 0.03, top + 0.3), (px, py - 0.14, top + 0.3), (px, py - 0.18, top + 0.24)], 0.02, 8), c["band"])
    drop(s, water_l, (px, py - 0.18, top + 0.17), 0.022, 2.0)
    s.add(sphere(0.04, 8, 5), foam, xform(pos=(px - 0.02, py - 0.17, top + 0.002), scale=(1.4, 1.0, 0.4)))
    return s, pal, {"height": top + 0.5}


def washer_brush():
    """The Washer's brush: a core across the belt (along y) with rings of soft bristles and caps at both ends; the game
    puts its middle at BRUSH_AT in every model and spins it about y."""
    pal = f.Palette()
    core = pal.add("metal.steel", "#A9B6C0")
    bristle = pal.add("plastic.bristle", "#3F7CC4")
    bristle_l = pal.add("plastic.bristlelight", "#7FB4E6")
    s = Shape()
    half = BRUSH_LENGTH / 2
    s.add(cylinder(0.04, BRUSH_LENGTH + 0.06, 0.01, 12), core, xform(pos=(0, half + 0.03, 0), rot=(90, 0, 0)))
    rings = 7
    for i in range(rings):
        y = -half + 0.04 + i * (BRUSH_LENGTH - 0.08) / (rings - 1)
        part = bristle if i % 2 == 0 else bristle_l
        # A fat ring of bristles about the core (axis y), tufts sticking out of every other one.
        s.add(torus(BRUSH_RADIUS - 0.04, 0.04, 10, 5), part, xform(pos=(0, y, 0), rot=(90, 0, 0)))
        if i % 2 == 0:
            for a in range(6):
                t = math.radians(60 * a + 30 * (i % 4 == 0))
                s.add(sphere(0.026, 5, 3), part, xform(pos=((BRUSH_RADIUS - 0.012) * math.cos(t), y, (BRUSH_RADIUS - 0.012) * math.sin(t)),
                                                       scale=(1.0, 0.8, 1.0)))
    for y in (-half - 0.02, half + 0.02):
        s.add(cylinder(0.06, 0.03, 0.008, 14), core, xform(pos=(0, y + (0.015 if y > 0 else -0.015), 0), rot=(90, 0, 0)))
    return s, pal, {"height": BRUSH_RADIUS}


# --- beach junk (the lot, the line, the boss and the wave) --------------------------------------------------------------

def beach_pal(pal):
    return {
        "sole": pal.add("plastic.flipflop", "#3FA9D9"),
        "sole_top": pal.add("plastic.flipfloptop", "#F7E36A"),
        "strap": pal.add("plastic.flipflopstrap", "#E8483F"),
        "buoy": pal.add("plastic.buoy", "#E8483F"),
        "buoy_w": pal.add("plastic.buoywhite", "#F7F3EA"),
        "rope": pal.add("paper.rope", "#D8C08A"),
        "pail": pal.add("plastic.pailblue", "#4A8FD8"),
        "pail_rim": pal.add("plastic.pailrimwhite", "#F7F3EA"),
        "star": pal.add("plastic.pailstar", "#FFD45A"),
        "inner": pal.add("ink.inner", f.INK_INNER),
    }


def flipflop(s, c, transform, size=1.0):
    k = size

    def waist(v):
        pinch = 1.0 - 0.24 * math.exp(-((v[1] / k + 0.005) / 0.05) ** 2)
        return (v[0] * pinch, v[1], v[2])

    s.add(rbox(0.06 * k, 0.15 * k, 0.012 * k, r=0.01 * k, inner=2, bend=waist), c["sole"], g.chain(xform(pos=(0, 0, 0.012 * k)), transform))
    s.add(rbox(0.052 * k, 0.142 * k, 0.004 * k, r=0.003 * k, inner=2, bend=waist), c["sole_top"],
          g.chain(xform(pos=(0, 0, 0.026 * k)), transform))
    post = (0.0, -0.085 * k, 0.03 * k)
    for side in (-1, 1):
        s.add(tube([post, (side * 0.035 * k, -0.04 * k, 0.06 * k), (side * 0.058 * k, 0.015 * k, 0.03 * k)], 0.009 * k, 5), c["strap"], transform)
    s.add(sphere(0.012 * k, 6, 3), c["strap"], g.chain(xform(pos=post), transform))


def buoy(s, c, transform, size=1.0):
    k = size
    s.add(torus(0.17 * k, 0.062 * k, 20, 8), c["buoy"], transform)
    for i in range(4):  # white bands
        a0 = math.radians(90 * i + 20)
        pts = [(0.17 * k * math.cos(a0 + 0.14 * j), 0.17 * k * math.sin(a0 + 0.14 * j), 0.0) for j in range(3)]
        s.add(tube(pts, 0.066 * k, 8), c["buoy_w"], transform)
    pts = [(0.235 * k * math.cos(2 * math.pi * j / 16), 0.235 * k * math.sin(2 * math.pi * j / 16),
            0.012 * k * math.sin(4 * math.pi * j / 16)) for j in range(17)]
    s.add(tube(pts, 0.011 * k, 4), c["rope"], transform)


def pail(s, c, transform, size=1.0):
    k = size
    s.add(lathe([(0.088 * k, 0.0), (0.094 * k, 0.01 * k), (0.122 * k, 0.2 * k), (0.13 * k, 0.212 * k)], 14), c["pail"], transform)
    s.add(cylinder(0.112 * k, 0.006 * k, 0.002, 16), c["inner"], g.chain(xform(pos=(0, 0, 0.2 * k)), transform))
    s.add(torus(0.126 * k, 0.012 * k, 16, 5), c["pail_rim"], g.chain(xform(pos=(0, 0, 0.212 * k)), transform))
    s.add(tube([(0.125 * k * math.cos(a), 0.125 * k * math.sin(a) * 0.15, 0.2 * k + 0.09 * k * math.sin(a)) for a in
                [math.pi * t / 8 for t in range(9)]], 0.007 * k, 5), c["pail_rim"], transform)
    starfish(s, c["star"], c["pail_rim"], g.chain(xform(rot=(-80, 0, 0), pos=(0, -0.112 * k, 0.11 * k)), transform), 0.45 * k)


def beach_item(kind):
    """A piece of beach junk on its own, lying as it lies on the lot or the belt."""
    pal = f.Palette()
    c = beach_pal(pal)
    s = Shape()
    if kind == "flipflop":
        flipflop(s, c, xform(rot=(0, 0, 25)), 1.2)
    elif kind == "buoy":
        buoy(s, c, xform(pos=(0, 0, 0.13), rot=(35, 0, 0)), 0.8)
    elif kind == "pail":
        pail(s, c, xform(pos=(0, 0.1, 0.125), rot=(90, 0, 20)), 1.0)
    else:
        raise ValueError(kind)
    return s, pal, {"height": 0.35}


# The gold of the tantrum's dodged junk (D13), for any item: every colour moved onto a warm gold ramp by its lightness (the
# darks stay dark, so the item still reads) and a four-point glint on top. stage_models.gold_item uses it for the Lixao's.
GOLD_RAMP = ("#7A4E10", "#C98A1E", "#F2B83A", "#FFE68A")


def _luma(hex_rgb):
    r, gr, b = (int(hex_rgb[i:i + 2], 16) / 255.0 for i in (1, 3, 5))
    return 0.299 * r + 0.587 * gr + 0.114 * b


def _ramp(t):
    """A gold of the ramp at t (0 dark to 1 light), blended between its four stops."""
    stops = [tuple(int(c[i:i + 2], 16) for i in (1, 3, 5)) for c in GOLD_RAMP]
    t = max(0.0, min(1.0, t)) * (len(stops) - 1)
    i = min(int(t), len(stops) - 2)
    k = t - i
    rgb = [round(a + (b - a) * k) for a, b in zip(stops[i], stops[i + 1])]
    return "#%02X%02X%02X" % tuple(rgb)


def gold_of(built, top):
    s, pal, meta = built
    lumas = [_luma(e["srgb"]) for e in pal.entries]
    low, high = min(lumas), max(lumas)
    for index, entry in enumerate(pal.entries):
        t = 0.25 + 0.75 * ((lumas[index] - low) / (high - low) if high > low else 0.5)
        pal.entries[index] = simple_mesh.palette_entry(entry["name"], _ramp(t), entry["tint"], accent=entry["accent"])
    glint = pal.add("glow.glint", "#FFF6CF")
    for rot in ((0, 0, 0), (0, 0, 90)):
        s.add(sphere(1.0, 6, 3), glint, xform(pos=(0.08, -0.06, top), rot=rot, scale=(0.075, 0.012, 0.012)))
    return s, pal, meta


BEACH_GOLD_TOP = {"flipflop": 0.1, "buoy": 0.3, "pail": 0.3}


def beach_scatter(s, j, b, seed, mounds, count, size=1.0, avoid=None):
    """Beach junk half-buried in a heap's surface, sticking outwards (as ficha_models.junk_scatter)."""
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
        k = size * rng.uniform(1.1, 1.5)
        kind = placed % 5
        if kind == 0:
            flipflop(s, b, g.chain(xform(rot=(0, rng.uniform(50, 80), 0)), out), k * 1.1)
        elif kind == 1:
            f.can(s, j["can"], j["rim"], g.chain(xform(pos=(-0.1 * k, 0, 0.02), rot=(0, 78, 0)), out), k, crushed=rng.uniform(0.0, 0.35))
        elif kind == 2:
            f.bottle(s, j["bottle"], j["cap"], g.chain(xform(pos=(0, 0, -0.08 * k)), out), k)
        elif kind == 3:
            buoy(s, b, g.chain(xform(rot=(rng.uniform(40, 70), 0, 0)), out), k * 0.75)
        else:
            s.add(blob(0.15 * k, seed * 31 + placed, 0.18, 1, scale=(1.0, 0.9, 0.8)), j["bag"], out)
        placed += 1


# --- the boss: Marolao (D14: rabugento, not cute) ---------------------------------------------------------------------

MAROLAO_FACE = (0.05, -0.98, 1.22)


def marolao(mood):
    """The Praia's boss from the Montao's skeleton (same body, arms and face rig, same three moods): a heap of wet sand and
    seaweed with a wave curling over its back and head (its silhouette), a fishing net with corks over a shoulder, strands
    of seaweed, beach junk stuck in, and an upside-down beach pail as its warm hat, which falls off when it is beaten."""
    pal = f.Palette()
    body = pal.add("paper.marolao", "#4F7F7A")
    dark = pal.add("paper.marolaodark", "#35585A")
    sand = pal.add("paper.wetsand", "#C9B07C")
    weed = pal.add("paper.seaweed", "#3E8E5A")
    weed_d = pal.add("paper.seaweeddark", "#2D6E48")
    wave = pal.add("plastic.wave", "#3FA3B5")
    wave_l = pal.add("plastic.wavelight", "#7FCFD8")
    foam = pal.add("plastic.foam", FOAM)
    hat_c = pal.add("plastic.pail", "#F0643A")
    hat_rim = pal.add("plastic.pailrim", "#FFD45A")
    net = pal.add("paper.net", "#D8C08A")
    cork = pal.add("plastic.cork", "#F2B33D")
    j = f.junk_pal(pal)
    b = beach_pal(pal)
    s = Shape()
    low = ((0, 0, 0.55), (1.45, 1.0, 0.9))
    head = ((0.05, 0.05, 1.22), (0.6, 0.57, 0.54))
    s.add(blob(1.0, 21, 0.1, 3, scale=low[1], flat_bottom=-0.6), body, xform(pos=low[0]))
    s.add(blob(0.6, 22, 0.12, 3, scale=(1.0, 0.95, 0.9)), body, xform(pos=head[0]))
    # A skirt of wet sand spilt round its foot and patches of sand on its sides.
    s.add(blob(1.0, 23, 0.08, 2, scale=(1.75, 1.25, 0.12)), sand, xform(pos=(0, 0, 0.04)))
    for (x, y, z, rz, seed) in ((-1.05, -0.55, 0.42, -30, 24), (1.1, -0.45, 0.5, 35, 25), (0.55, 0.75, 0.75, 160, 26)):
        s.add(blob(0.32, seed, 0.18, 2, scale=(1.3, 0.45, 0.6)), sand, xform(pos=(x, y, z), rot=(0, 0, rz)))
    droop = {"angry": 1.0, "worried": 0.82, "defeated": 0.4}[mood]

    # Its wave: a breaking crest rising out of its back like a mane, curling forward over its head (lower when worried,
    # collapsed when beaten), foam along the lip.
    n = 11
    geo, pts, env = curl(-1.45, 1.05, n, 0.65, 1.5 * droop, lean=0.06, base=1.0 - 0.3 * (1.0 - droop), y=0.42, ends=(0.4, 0.12))
    s.add(geo, wave)
    rng = random.Random(31)
    for i in range(1, n - 1):
        x, y = pts[i][0], pts[i][1]
        wy, wz = env[i]
        s.add(blob(0.07, 140 + i, 0.2, 1, scale=(1.8, 0.5, 0.7)), wave_l, xform(pos=(x, y - 0.3 * wy, pts[i][2] + 0.56 * wz)))
        r = 0.06 + 0.03 * rng.random()
        s.add(blob(r, 30 + i, 0.3, 1), foam, xform(pos=(x + rng.uniform(-0.04, 0.04), y - 0.5 * wy, pts[i][2] + 0.94 * wz)))
        if i % 2:
            s.add(sphere(0.025, 6, 3), foam, xform(pos=(x, y - 0.75 * wy, pts[i][2] + 0.78 * wz)))
    beach_scatter(s, j, b, 7, [low, head], 10,
                  avoid=lambda d: (d[1] < -0.35 and abs(d[0]) < 0.75) or d[2] > 0.92 or (d[1] < -0.2 and d[0] < -0.5 and d[2] < 0.6))
    # The fishing net over the left shoulder, with corks along its hem.
    rng = random.Random(9)
    nodes = []
    for row in range(4):
        line = []
        for col in range(6):
            phi = math.radians(205 + col * 11 + row * 3)
            th = math.radians(8 + row * 11)
            d = (math.cos(phi) * math.cos(th), math.sin(phi) * math.cos(th), math.sin(th))
            line.append((low[0][0] + d[0] * low[1][0] * 1.02, low[0][1] + d[1] * low[1][1] * 1.02,
                         low[0][2] + d[2] * low[1][2] * 1.02 + rng.uniform(-0.01, 0.01)))
        nodes.append(line)
    for row in range(3):
        for col in range(6):
            if col + 1 < 6:
                s.add(tube([nodes[row][col], nodes[row + 1][col + 1]], 0.014, 4), net)
            if col - 1 >= 0:
                s.add(tube([nodes[row][col], nodes[row + 1][col - 1]], 0.014, 4), net)
    for col in range(0, 6, 2):
        s.add(sphere(0.045, 8, 5), cork, xform(pos=nodes[0][col], scale=(1.3, 1.0, 0.8)))
    # Strands of seaweed hanging off it.
    for i, (x, y, z) in enumerate(((1.25, -0.4, 0.95), (0.85, -0.7, 0.62), (-0.35, 0.92, 1.0), (1.35, 0.25, 0.9),
                                   (-0.55, -0.42, 1.68), (0.75, -0.25, 1.62))):
        out = 1.0 if x > 0 else -1.0
        pts = [(x, y, z), (x + 0.06 * out, y - 0.05, z - 0.18), (x + 0.03 * out, y - 0.09, z - 0.36), (x + 0.08 * out, y - 0.12, z - 0.5)]
        s.add(blade(pts, [0.05, 0.06, 0.045, 0.02], 0.008, 0.012), weed if i % 2 else weed_d)
    # Arms: knotted seaweed rope ending in lumpy fists, a bracelet of weed at the wrist.
    hands = {"angry": [(-1.55, -0.45, 1.55), (1.6, -0.5, 1.45)],
             "worried": [(-0.72, -0.35, 1.85), (0.78, -0.3, 1.8)],
             "defeated": [(-1.7, -0.5, 0.12), (1.75, -0.45, 0.12)]}[mood]
    for side, hand in zip((-1.0, 1.0), hands):
        shoulder = (side * 1.15, -0.15, 0.85)
        elbow = (side * 1.55, -0.35, (shoulder[2] + hand[2]) / 2 + (0.2 if mood == "angry" else 0.0))
        s.add(tube([shoulder, elbow, hand], 0.17, 10, radius_end=0.14), dark)
        wrist = g.vadd(hand, g.vmul(g.vnorm(g.vsub(elbow, hand)), 0.22))
        s.add(sphere(0.165, 10, 5), weed, xform(pos=wrist, scale=(1.0, 1.0, 0.55)))
        s.add(blob(0.27, 40 + int(side), 0.1, 2, scale=(1.1, 0.85, 1.0)), body, xform(pos=hand))
        s.add(blob(0.11, 50 + int(side), 0.1, 2), body, xform(pos=(hand[0] - side * 0.22, hand[1] - 0.12, hand[2] + 0.12)))
    f.add_face(s, pal, center=MAROLAO_FACE, spacing=0.3, eye=0.24, mood=mood, brow_part=dark,
               mouth=(-0.5, 0.46, 0.22), look={"angry": (0, -0.3), "worried": (0.2, 0.4), "defeated": (0, -0.6)}[mood],
               lid_part=body)
    hat = {"angry": xform(pos=(-0.08, 0.02, 1.76), rot=(0, -6, 0)),
           "worried": xform(pos=(0.05, 0.05, 1.72), rot=(-10, 18, 0)),
           "defeated": xform(pos=(1.6, -0.62, 0.0), rot=(0, 96, 30))}[mood]
    upside_pail(s, hat_c, hat_rim, foam, hat, 1.0)
    return s, pal, {"height": {"angry": 2.55, "worried": 2.3, "defeated": 1.6}[mood]}


def upside_pail(s, body, rim, foam, transform, k):
    """The boss's hat: a beach pail worn upside down, its rim at the bottom, its handle hanging, a star on its side."""
    s.add(lathe([(0.25 * k, 0.0), (0.26 * k, 0.03 * k), (0.2 * k, 0.36 * k), (0.19 * k, 0.375 * k), (0.0, 0.38 * k)], 16),
          body, transform)
    s.add(torus(0.255 * k, 0.03 * k, 16, 6), rim, g.chain(xform(pos=(0, 0, 0.025 * k)), transform))
    s.add(cylinder(0.232 * k, 0.04 * k, 0.01, 20), rim, g.chain(xform(pos=(0, 0, 0.2 * k)), transform))
    s.add(tube([(0.25 * k * math.cos(a), -0.05 * k * math.sin(a), 0.04 * k - 0.12 * k * math.sin(a)) for a in
                [math.pi * t / 8 for t in range(9)]], 0.014 * k, 6), rim, transform)
    starfish(s, rim, foam, g.chain(xform(rot=(-75, 0, 0), pos=(0.0, -0.215 * k, 0.12 * k)), transform), 0.8 * k)


def marolao_bed():
    """The boss in the finished beach (D14): a third of its size, a mound of dry sand built up into a little sandcastle
    with towers and a flag, shells and dune grass on it, a wisp of its wave at the back, the pail worn crooked and a face
    content against its will; it faces the camera (-y)."""
    pal = f.Palette()
    sand = pal.add("paper.sand", "#E6CF98")
    sand_d = pal.add("paper.sanddark", "#CDB07A")
    wet = pal.add("paper.wetsand", "#C9B07C")
    weed = pal.add("paper.seaweed", "#3E8E5A")
    grass = (pal.add("paper.dunegrass", "#9DB46A"), pal.add("paper.dunegrassdark", "#7E9A55"))
    wave = pal.add("plastic.wave", "#3FA3B5")
    foam = pal.add("plastic.foam", FOAM)
    hat_c = pal.add("plastic.pail", "#F0643A")
    hat_rim = pal.add("plastic.pailrim", "#FFD45A")
    shell = pal.add("paper.shell", "#F7E6D2")
    shell_r = pal.add("paper.shellrib", "#E8A88E")
    flag = pal.add("paper.flagred", "#E8483F")
    s = Shape()
    k = 0.45
    s.add(blob(1.0 * k, 61, 0.1, 2, scale=(1.4, 1.05, 0.8), flat_bottom=-0.55), sand, xform(pos=(0, 0, 0.46 * k)))
    s.add(blob(0.62 * k, 62, 0.12, 2, scale=(1.0, 0.95, 0.85)), sand, xform(pos=(0.05 * k, 0.1 * k, 1.05 * k)))
    s.add(lathe([(1.5 * k, 0.0), (1.45 * k, 0.05), (1.2 * k, 0.07), (0.0, 0.07)], 20, scale_xy=(1.0, 0.8)), wet)
    # The castle: three towers with battlements round the back of the mound and a wall between them.
    towers = ((-0.48, 0.18, 0.62), (0.5, 0.2, 0.6), (0.0, 0.42, 0.75))
    for (x, y, h) in towers:
        s.add(lathe([(0.11, 0.0), (0.1, h * 0.7), (0.12, h * 0.74), (0.12, h * 0.86), (0.0, h * 0.86)], 12), sand_d, xform(pos=(x, y, 0.05)))
        s.add(g.ring_of(rbox(0.03, 0.024, 0.035, r=0.008), 4, 0.095, 0.0, phase=45.0), sand_d, xform(pos=(x, y, 0.05 + h * 0.86 + 0.03)))
        s.add(rbox(0.018, 0.006, 0.03, r=0.004), wet, xform(pos=(x, y - 0.105, 0.05 + h * 0.5)))  # a window
    s.add(tube([(-0.48, 0.18, 0.6), (-0.48, 0.18, 0.86)], 0.008, 5), sand_d)
    s.add(blade([(-0.48, 0.18, 0.83), (-0.43, 0.18, 0.825), (-0.38, 0.18, 0.81)], [0.035, 0.03, 0.022], 0.004, 0.004), flag)
    s.add(rbox(0.36, 0.05, 0.08, r=0.02), sand_d, xform(pos=(0.0, 0.34, 0.12)))
    # A wisp of its wave at the back, tamed.
    s.add(tube([(-0.55, 0.32, 0.2), (-0.62, 0.36, 0.42), (-0.5, 0.3, 0.55), (-0.42, 0.24, 0.48)], 0.06, 8, radius_end=0.025), wave)
    s.add(sphere(0.04, 8, 5), foam, xform(pos=(-0.5, 0.28, 0.6)))
    rng = random.Random(78)
    for i in range(8):  # shells and starfish dotted over the mound, none on the face
        a = rng.uniform(0, 2 * math.pi)
        up = rng.uniform(0.15, 0.85)
        x, y = 1.3 * k * math.cos(a) * (1.0 - 0.45 * up), 0.95 * k * math.sin(a) * (1.0 - 0.45 * up)
        if y < -0.2 * k and abs(x) < 0.6 * k:
            continue
        z = 0.46 * k + 0.7 * k * up
        place = xform(pos=(x, y, z), rot=(rng.uniform(-30, 30), rng.uniform(-30, 30), rng.uniform(0, 360)))
        if i % 3 == 0:
            starfish(s, shell_r, shell, place, 0.5)
        else:
            scallop(s, shell, shell_r, place, 0.7)
    for (x, y, z, seed) in ((-0.55, 0.0, 0.32, 1), (0.6, -0.05, 0.3, 2), (0.3, 0.3, 0.55, 3)):
        dune_tuft(s, grass, xform(pos=(x, y, z)), 0.8, seed)
    for side in (-1.0, 1.0):  # two strands of seaweed as the arms, folded in front
        s.add(blob(0.1, 90 + int(side), 0.12, 1, scale=(1.7, 0.6, 0.65)), weed,
              xform(pos=(side * 0.42, -0.4, 0.26), rot=(0, side * 20, side * 25)))
    f.add_face(s, pal, center=(0.02, -0.44, 0.58), spacing=0.14, eye=0.11, mood="defeated", brow_part=sand_d,
               look=(0.15, -0.2), lid_part=sand)
    inner = pal.add("ink.mouth", f.INK_INNER)
    s.add(tube([(-0.09, -0.47, 0.43), (-0.02, -0.485, 0.405), (0.06, -0.48, 0.42), (0.1, -0.465, 0.45)], 0.014, 6), inner)
    upside_pail(s, hat_c, hat_rim, foam, xform(pos=(0.1, 0.05, 0.92), rot=(-8, 20, 0)), 0.42)
    return s, pal, {"height": 1.3}


# --- the beach's lot (the slots of LotRevival.Looks) --------------------------------------------------------------------

def lot2_slab():
    """The lot's slab without its top, its sides in wet sand (the game lays the top as a grid it paints, as on the Lixao)."""
    pal = f.Palette()
    side = pal.add("paper.sandside", "#8E7A5C")
    s = Shape()
    s.add(rbox(6.2, 7.4 + FIELD_BACK / 2, 0.3, r=0.12, inner=1), side, xform(pos=(0, FIELD_BACK / 2, -0.3)))
    return s, pal, {"height": 0.0}


def backdrop2():
    """The beach's far view (in place of the Lixao's hills and mountains): low dunes with tufts at the field's back that
    hide the far ground's edge, the shore's foam, the sea out to the horizon with lines of light on it, and rocky islets,
    one with a little lighthouse. Paler than the lot (the background at 60-70% of the characters' saturation)."""
    rng = random.Random(41)
    pal = f.Palette()
    dune = pal.add("paper.dune", "#D8BE8A")
    dune_l = pal.add("paper.dunelight", "#E6D2A2")
    tuft = (pal.add("paper.dunegrass", "#A3B06E"), pal.add("paper.dunegrassdark", "#869A5C"))
    sea_near = pal.add("paper.seanear", "#6DB3C4")
    sea_far = pal.add("paper.seafar", "#5596B2")
    shore = pal.add("paper.shore", "#E9F3EE")
    shine = pal.add("paper.seashine", "#A9D8E2")
    rock = pal.add("paper.islet", "#7E8A8E")
    rock_l = pal.add("paper.isletlight", "#9AA4A6")
    green = pal.add("paper.isletgreen", "#7FA070")
    red = pal.add("paper.lighthousered", "#D25C4E")
    white = pal.add("paper.lighthousewhite", "#F2EEE4")
    lamp = pal.add("glow.lighthouse", "#FFE07A")
    s = Shape()
    # The sea: a near band and a far one, out to the horizon, just under the far ground.
    s.add(rbox(42.0, (20.0 - 13.0) / 2, 0.02, r=0.01), sea_near, xform(pos=U(0.0, -0.06, -(13.0 + 20.0) / 2)))
    s.add(rbox(42.0, (48.0 - 20.0) / 2, 0.02, r=0.01), sea_far, xform(pos=U(0.0, -0.06, -(20.0 + 48.0) / 2)))
    for (z, width, part) in ((-14.9, 0.45, shore), (-17.5, 0.12, shine), (-21.0, 0.1, shine), (-26.0, 0.09, shine), (-33.0, 0.08, shine)):
        x = -36.0
        while x < 36.0:  # broken lines of light: the waves out at sea
            length = rng.uniform(1.6, 4.0)
            s.add(sphere(1.0, 6, 2), part, xform(pos=U(x + length / 2, -0.04, z + rng.uniform(-0.3, 0.3)), scale=(length / 2, width / 2, 0.012)))
            x += length + rng.uniform(0.8, 2.4) * (1.0 if part == shore else 2.0)
    # The islets: rocky lumps with green tops; a lighthouse on the biggest.
    for i, (x, z, r, h) in enumerate(((-9.5, -27.0, 2.4, 1.3), (7.5, -31.0, 1.6, 0.9), (13.5, -25.0, 1.1, 0.6))):
        s.add(blob(r, 700 + i, 0.14, 2, flat_bottom=-0.25, scale=(1.3, 0.8, h / r)), rock, xform(pos=U(x, -0.2, z)))
        s.add(blob(r * 0.55, 710 + i, 0.16, 1, flat_bottom=-0.1, scale=(1.2, 0.9, h * 0.6 / r)), rock_l, xform(pos=U(x - r * 0.3, 0.1, z + 0.3)))
        s.add(blob(r * 0.6, 720 + i, 0.2, 1, scale=(1.3, 0.9, 0.35)), green, xform(pos=U(x + r * 0.1, h * 0.72, z - 0.1)))
        if i == 0:
            base = U(x + 0.4, h * 0.85, z)
            for j in range(5):
                z0 = j * 0.36
                part = red if j % 2 == 0 else white
                s.add(lathe([(0.34 - 0.03 * j, 0.0), (0.31 - 0.03 * j, 0.36)], 12), part, xform(pos=(base[0], base[1], base[2] + z0)))
            s.add(cylinder(0.3, 0.32, 0.03, 12), lamp, xform(pos=(base[0], base[1], base[2] + 1.8)))
            s.add(lathe([(0.36, 0.0), (0.0, 0.3)], 12), red, xform(pos=(base[0], base[1], base[2] + 2.12)))
    # The dunes in front of the sea, at the field's back, a lighter one here and there, with tufts of grass on top.
    x = -20.0
    i = 0
    while x <= 20.0:
        r = rng.uniform(1.6, 2.3)
        part = dune_l if i % 3 == 1 else dune
        hz = rng.uniform(0.28, 0.4)
        z = HILLS_Z - rng.uniform(-0.6, 0.6)
        s.add(blob(r, 800 + i, 0.07, 2, flat_bottom=-0.2, scale=(1.4, 0.8, hz)), part, xform(pos=U(x, -0.3, z)))
        if i % 2 == 0:
            p = U(x + rng.uniform(-0.6, 0.6), r * hz * 0.6, z + 0.5)
            dune_tuft(s, tuft, xform(pos=p), 2.2, 900 + i)
        x += r * rng.uniform(1.6, 2.0)
        i += 1
    return s, pal, {"height": 2.4}


def lot2_driftwood():
    """A bleached log the sea left (the stump's slot): a knotty trunk lying along x, a broken branch up, its cut ends ringed."""
    pal = f.Palette()
    wood = pal.add("wood.drift", "#B8A88E")
    dark = pal.add("wood.driftdark", "#8C7A62")
    s = Shape()
    log = [(-0.42, 0.02, 0.1), (-0.15, -0.02, 0.12), (0.12, 0.03, 0.11), (0.4, 0.0, 0.09)]
    s.add(tube(log, 0.1, 12, radius_end=0.075), wood)
    for (p, r) in ((log[0], 0.1), (log[-1], 0.075)):
        s.add(cylinder(r * 0.8, 0.01, 0.003, 12), dark, xform(pos=(p[0] + math.copysign(0.002, p[0]), p[1], p[2]), rot=(0, 90 if p[0] > 0 else -90, 0)))
    s.add(tube([(0.05, 0.0, 0.18), (0.18, -0.06, 0.42), (0.26, -0.08, 0.5)], 0.045, 8, radius_end=0.018), wood)
    s.add(tube([(-0.2, 0.02, 0.18), (-0.3, 0.1, 0.3)], 0.03, 7, radius_end=0.012), wood)
    for (x, z) in ((-0.05, 0.13), (0.25, 0.12)):  # knots: a dark ring round a raised heart
        s.add(torus(0.026, 0.009, 10, 4), dark, xform(pos=(x, -0.095, z), rot=(90, 0, 0)))
        s.add(sphere(0.016, 8, 4), wood, xform(pos=(x, -0.098, z), scale=(1.0, 0.5, 1.0)))
    return s, pal, {"height": 0.5}


def lot2_post(rope):
    """A post of the beach's broken rope fence (the dump fence's slots), with the sagging rope to the next post or without."""
    pal = f.Palette()
    wood = pal.add("wood.postbeach", "#9A8468")
    dark = pal.add("wood.postbeachdark", "#76634C")
    s = Shape()
    s.add(rbox(0.06, 0.06, 0.45, r=0.02, inner=1, taper=lambda t: (1.0 - 0.12 * t, 1.0 - 0.12 * t)), wood, xform(pos=(0, 0, 0.42)))
    s.add(rbox(0.008, 0.062, 0.18, r=0.003), dark, xform(pos=(0.02, 0, 0.62)))  # a crack down its top
    s.add(torus(0.07, 0.016, 12, 5), dark, xform(pos=(0, 0, 0.62)))  # rope wound round it
    if rope:
        r = pal.add("paper.rope", "#D8C08A")
        s.add(tube([(0.05, 0, 0.62), (0.3, 0, 0.5), (0.55, 0, 0.44), (0.8, 0, 0.5), (1.02, 0, 0.6)], 0.016, 6), r)
        s.add(tube([(0.05, 0, 0.62), (0.15, -0.02, 0.45), (0.2, -0.03, 0.3)], 0.016, 6), r)  # a frayed end hanging
    return s, pal, {"height": 0.9}


def palm_pal(pal):
    return {
        "trunk": pal.add("wood.palm", "#A07A52"),
        "trunk_d": pal.add("wood.palmdark", "#7E5E3E"),
        "leaf": pal.add("paper.frond", "#4FA35A"),
        "leaf_d": pal.add("paper.fronddark", "#3C8A4F"),
        "leaf_l": pal.add("paper.frondlight", "#7CC067"),
        "nut": pal.add("wood.coconut", "#6B4A30"),
    }


def beach_palm(tall):
    """A palm of the beach (the trees' slots): a curved trunk in rings, a crown of serrated fronds arching and drooping,
    and coconuts under them."""
    pal = f.Palette()
    c = palm_pal(pal)
    s = Shape()
    height = 2.25 if tall else 1.7
    lean = 0.5 if tall else 0.3
    rings = 9 if tall else 7
    prev = (0.0, 0.0, 0.0)
    for i in range(rings):
        t0, t1 = i / rings, (i + 1) / rings
        p0 = (lean * t0 * t0, 0.04 * t0, height * t0)
        p1 = (lean * t1 * t1, 0.04 * t1, height * t1)
        tilt = math.degrees(math.atan2(p1[0] - p0[0], p1[2] - p0[2]))
        seg = height / rings
        r0 = 0.11 - 0.035 * t0
        s.add(lathe([(r0 * 0.9, 0.0), (r0 * 1.08, seg * 0.2), (r0 * 0.92, seg * 0.98)], 8),
              c["trunk"] if i % 2 == 0 else c["trunk_d"], xform(pos=p0, rot=(0, tilt, 0)))
        prev = p1
    top = prev
    s.add(blob(0.12, 300 + int(tall), 0.15, 1), c["leaf_d"], xform(pos=top))
    for (dx, dy, dz) in ((0.06, -0.08, -0.1), (-0.07, -0.05, -0.12), (0.0, 0.08, -0.1)):
        s.add(sphere(0.075, 8, 5), c["nut"], xform(pos=g.vadd(top, (dx, dy, dz))))
    fronds = 7 if tall else 6
    for i in range(fronds):
        a = math.radians(360 * i / fronds + 18 * int(tall))
        length = (0.95 if tall else 0.8) * (1.0 - 0.12 * (i % 2))
        pts = []
        widths = []
        n = 6
        for j in range(n):
            t = j / (n - 1)
            reach = length * t
            z = 0.22 * math.sin(math.pi * t * 0.75) - 0.42 * t * t
            pts.append((top[0] + reach * math.cos(a), top[1] + reach * math.sin(a), top[2] + z))
            w = 0.16 * math.sin(math.pi * min(1.0, t * 1.1 + 0.08))
            widths.append(max(0.008, w * (1.0 if j % 2 == 0 else 0.62)))
        s.add(blade(pts, widths, 0.008, 0.025), (c["leaf"], c["leaf_d"], c["leaf_l"])[i % 3])
    return s, pal, {"height": height + 0.35}


def beach_umbrella(variant):
    """A striped parasol on a pole with a towel under it (the bushes' slots): kept low, so it never hides a Bibopzi."""
    pal = f.Palette()
    a_c = pal.add("paper.parasol%d" % variant, ("#E8483F", "#3F7CC4")[variant])
    b_c = pal.add("paper.parasolstripe", "#F7F3EA")
    pole = pal.add("metal.pole", "#E8EEF2")
    towel = pal.add("paper.towel%d" % variant, ("#FFD45A", "#7FE0C4")[variant])
    towel_s = pal.add("paper.towelstripe%d" % variant, ("#F29A38", "#3F7CC4")[variant])
    s = Shape()
    pole_h = 0.78
    r = 0.44
    s.add(tube([(0.0, 0.0, -0.02), (0.0, 0.0, pole_h + 0.12)], 0.016, 6), pole)
    s.add(sphere(0.03, 6, 4), pole, xform(pos=(0, 0, pole_h + 0.14)))
    s.add(lathe([(r * 0.96, 0.0), (r * 0.58, 0.1), (0.03, 0.16)], 8), a_c, xform(pos=(0, 0, pole_h - 0.03)))
    # Eight gores in two colours, each a thin wedge from the top down to the hem.
    for i in range(8):
        mid = math.radians(45 * i + 22.5)
        rise = [(0.03, 0.172), (r * 0.45, 0.135), (r * 0.8, 0.068), (r * 1.0, 0.004)]
        pts = [(q * math.cos(mid), q * math.sin(mid), pole_h - 0.03 + z) for q, z in rise]
        half = math.tan(math.radians(22.5))
        s.add(sweep_var(pts, [[(-q * half, -0.012), (q * half, -0.012), (q * half, 0.0), (-q * half, 0.0)] for q, _ in rise]),
              a_c if i % 2 == 0 else b_c)
    s.add(rbox(0.36, 0.2, 0.008, r=0.004), towel, xform(pos=(0.12, -0.1, 0.008), rot=(0, 0, -12)))
    for x in (0.18,):  # one stripe: the bushes' slot is many on the beach, so the parasol stays light (IR.5b budget)
        s.add(rbox(0.04, 0.202, 0.009, r=0.003), towel_s, xform(pos=(0.12 + x * math.cos(math.radians(-12)), -0.1 + x * math.sin(math.radians(-12)), 0.009),
                                                              rot=(0, 0, -12)))
    return s, pal, {"height": pole_h + 0.2}


def beach_grass():
    """Dune grass (the tufts' slot; drawn without ink or shadow)."""
    pal = f.Palette()
    s = Shape()
    parts = (pal.add("paper.dunegrass", "#9DB46A"), pal.add("paper.dunegrassdark", "#7E9A55"))
    dune_tuft(s, parts, xform(), 1.15, 5)  # blades only: the tufts are the most repeated piece of the beach
    return s, pal, {"height": 0.3}


def beach_shells(variant):
    """A patch of shells and a starfish (the flowers' slot; drawn without ink or shadow), warm or cool."""
    pal = f.Palette()
    if variant == 0:
        star, dots = pal.add("paper.starwarm", "#F0845A"), pal.add("paper.stardotwarm", "#FFE3B0")
        shell, rib = pal.add("paper.shell", "#F7E6D2"), pal.add("paper.shellrib", "#E8A88E")
    else:
        star, dots = pal.add("paper.starcool", "#9C7BD0"), pal.add("paper.stardotcool", "#E6E0F0")
        shell, rib = pal.add("paper.shellcool", "#EEF2F6"), pal.add("paper.shellribcool", "#8FB7E0")
    s = Shape()
    starfish(s, star, dots, xform(pos=(0.0, 0.0, 0.0), rot=(0, 0, 15 + 30 * variant)), 1.1)
    scallop(s, shell, rib, xform(pos=(0.13, 0.07, 0.0), rot=(0, 0, -30)), 1.0)
    return s, pal, {"height": 0.08}


def beach_tidepool():
    """The tide pool where the boss stood (the pond's slot, the same footprint): a rim of wet rocks, sea-blue water with
    light on it, seaweed, a starfish and a little crab on the rim."""
    pal = f.Palette()
    rim = pal.add("paper.wetrock", "#8E8A80")
    rim_l = pal.add("paper.wetrocklight", "#AAA69B")
    water = pal.add("glow.sea", "#3FA3C0")
    water_l = pal.add("glow.sealight", "#8FD3E6")
    weed = (pal.add("paper.seaweed", "#3E8E5A"), pal.add("paper.seaweeddark", "#2D6E48"))
    star, dots = pal.add("paper.starwarm", "#F0845A"), pal.add("paper.stardotwarm", "#FFE3B0")
    crab = pal.add("plastic.crab", "#E8603F")
    crab_d = pal.add("plastic.crabdark", "#B8442E")
    s = Shape()
    sx, sy = 1.3, 0.85
    s.add(lathe([(1.3, 0.0), (1.35, 0.06), (1.3, 0.12), (1.15, 0.12), (1.12, 0.04)], 20, scale_xy=(sx, sy)), rim)
    s.add(lathe([(1.15, 0.0), (1.15, 0.07), (0.0, 0.07)], 20, scale_xy=(sx, sy)), water)
    for (px, py, r) in ((-0.35, 0.2, 0.22), (0.45, -0.25, 0.16), (0.1, 0.45, 0.12)):
        s.add(lathe([(r, 0.0), (0.0, 0.004)], 16, cap_bottom=False, scale_xy=(1.8, 0.5)), water_l, xform(pos=(px, py, 0.07)))
    for i in range(12):  # rocks round the rim
        a = 2 * math.pi * i / 12 + 0.1
        s.add(blob(0.17 + 0.06 * (i % 3), 600 + i, 0.22, 0, scale=(1.2, 1.0, 0.65)), rim_l if i % 4 == 0 else rim,
              xform(pos=(1.42 * sx * math.cos(a), 1.42 * sy * math.sin(a), 0.06)))
    for i, (px, py) in enumerate(((1.35, 0.55), (-1.5, 0.45), (0.9, 0.85), (-0.9, 0.85))):  # seaweed at the back
        for jj in range(2):
            x, y = px + 0.07 * jj, py + 0.03 * (jj % 2)
            pts = [(x, y, 0.05), (x + 0.03, y - 0.01, 0.2), (x - 0.01, y - 0.02, 0.35 + 0.04 * jj), (x + 0.03, y - 0.03, 0.48 + 0.05 * jj)]
            s.add(blade(pts, [0.035, 0.045, 0.035, 0.012], 0.007, 0.01), weed[(i + jj) % 2])
    starfish(s, star, dots, xform(pos=(-0.45, -0.25, 0.072), rot=(0, 0, 20)), 1.4)
    # The crab on the rim at the front right, claws up.
    cx, cy, cz = 1.05, -0.95, 0.14
    s.add(blob(0.09, 650, 0.1, 1, scale=(1.3, 1.0, 0.55)), crab, xform(pos=(cx, cy, cz + 0.04)))
    for side in (-1, 1):
        for leg in range(3):
            y0 = cy + 0.03 - leg * 0.035
            s.add(tube([(cx + side * 0.09, y0, cz + 0.04), (cx + side * 0.16, y0, cz + 0.07), (cx + side * 0.2, y0, cz)], 0.012, 5), crab_d)
        s.add(tube([(cx + side * 0.07, cy - 0.06, cz + 0.05), (cx + side * 0.12, cy - 0.12, cz + 0.14)], 0.016, 6), crab_d)
        s.add(blob(0.045, 660 + side, 0.15, 1, scale=(1.0, 0.7, 1.3)), crab, xform(pos=(cx + side * 0.13, cy - 0.13, cz + 0.19)))
        s.add(tube([(cx + side * 0.03, cy - 0.06, cz + 0.08), (cx + side * 0.035, cy - 0.07, cz + 0.15)], 0.007, 5), crab_d)
        s.add(sphere(0.02, 8, 5), pal.add("eye.white", f.EYE_WHITE), xform(pos=(cx + side * 0.035, cy - 0.075, cz + 0.16)))
        s.add(sphere(0.011, 6, 4), pal.add("eye.pupil", f.PUPIL), xform(pos=(cx + side * 0.035, cy - 0.092, cz + 0.163)))
    return s, pal, {"height": 0.7}


def beach_chair():
    """A striped deck chair facing the camera (the bench's slot): a wooden frame, a sling of canvas in stripes, armrests."""
    pal = f.Palette()
    wood = pal.add("wood.chair", "#B98A5A")
    red = pal.add("paper.canvasred", "#E8483F")
    cream = pal.add("paper.canvascream", "#F7F3EA")
    s = Shape()
    for x in (-0.3, 0.3):
        s.add(tube([(x, -0.32, 0.0), (x, -0.22, 0.32), (x, 0.22, 0.8)], 0.022, 6), wood)  # the long rails
        s.add(tube([(x, 0.18, 0.0), (x, 0.02, 0.4)], 0.02, 6), wood)  # the prop
        s.add(rbox(0.04, 0.16, 0.015, r=0.008), wood, xform(pos=(x * 1.1, -0.12, 0.42)))  # armrest
        s.add(tube([(x * 1.1, -0.25, 0.42), (x * 1.08, -0.3, 0.06)], 0.016, 6), wood)
    s.add(tube([(-0.32, 0.22, 0.8), (0.32, 0.22, 0.8)], 0.02, 6), wood)
    s.add(tube([(-0.32, -0.22, 0.32), (0.32, -0.22, 0.32)], 0.02, 6), wood)
    # The sling: strips across, sagging a little in the middle, from the seat's front up to the back.
    n = 5
    for i in range(n):
        t = (i + 0.5) / n
        y = -0.22 + 0.44 * t
        z = 0.3 + 0.5 * t - 0.09 * math.sin(math.pi * t)
        slope = math.degrees(math.atan2(0.5 - 0.09 * math.pi * math.cos(math.pi * t), 0.44))
        s.add(rbox(0.28, 0.046, 0.008, r=0.004), red if i % 2 == 0 else cream, xform(pos=(0, y, z), rot=(slope, 0, 0)))
    return s, pal, {"height": 0.85}


def beach_flag():
    """A lifeguard's flag pole (the lamp's slot): a white pole in a mound of sand, a red-over-yellow flag waving, a rope."""
    pal = f.Palette()
    pole = pal.add("metal.pole", "#E8EEF2")
    band = pal.add("metal.poleband", "#D25C4E")
    red = pal.add("paper.flagred", "#E8483F")
    yellow = pal.add("paper.flagyellow", "#FFD45A")
    sand = pal.add("paper.sand", "#E6CF98")
    rope = pal.add("paper.rope", "#D8C08A")
    s = Shape()
    s.add(blob(0.16, 71, 0.15, 1, scale=(1.3, 1.1, 0.4)), sand, xform(pos=(0, 0, 0.0)))
    s.add(cylinder(0.035, 1.75, 0.01, 10), pole)
    for z in (0.35, 0.75):
        s.add(cylinder(0.038, 0.1, 0.006, 10), band, xform(pos=(0, 0, z)))
    s.add(sphere(0.05, 10, 6), band, xform(pos=(0, 0, 1.78)))
    n = 6
    for part, z0, z1 in ((red, 1.47, 1.7), (yellow, 1.24, 1.47)):
        pts = []
        for i in range(n):
            t = i / (n - 1)
            pts.append((0.04 + 0.5 * t, 0.05 * math.sin(math.pi * 1.5 * t), (z0 + z1) / 2 - 0.04 * t))
        s.add(sweep_var(pts, [[(-0.008, -(z1 - z0) / 2), (0.008, -(z1 - z0) / 2), (0.008, (z1 - z0) / 2), (-0.008, (z1 - z0) / 2)]] * n),
              part)
    s.add(tube([(0.04, 0.0, 1.7), (0.08, -0.02, 1.0), (0.12, -0.01, 0.35), (0.06, 0.0, 0.3)], 0.008, 5), rope)
    return s, pal, {"height": 1.85}


def beach_fence():
    """A bay of the beach's rope railing (the painted fence's slot): a post with a round top, two ropes to the next post."""
    pal = f.Palette()
    wood = pal.add("wood.fencebeach", "#C9A574")
    dark = pal.add("wood.fencebeachdark", "#9E7E55")
    rope = pal.add("paper.rope", "#D8C08A")
    s = Shape()
    s.add(cylinder(0.055, 0.7, 0.015, 8), wood)  # nine bays, all with ink: kept light (IR.5b budget)
    s.add(sphere(0.065, 8, 4), wood, xform(pos=(0, 0, 0.72), scale=(1.0, 1.0, 0.7)))
    for z in (0.56, 0.34):
        s.add(cylinder(0.062, 0.03, 0.006, 8), dark, xform(pos=(0, 0, z - 0.015)))
        s.add(tube([(0.05, 0, z), (0.3, 0, z - 0.07), (0.52, 0, z - 0.09), (0.74, 0, z - 0.07), (1.0, 0, z)], 0.015, 5), rope)
    return s, pal, {"height": 0.8}


def beach_plank():
    """A board of the boardwalk lying flat (the path stones' slot)."""
    pal = f.Palette()
    wood = pal.add("wood.boardwalk", "#C9A574")
    s = Shape()
    s.add(rbox(0.26, 0.17, 0.012, r=0.008), wood, xform(pos=(0, 0, 0.012), rot=(0, 0, 3)))  # one board: the path repeats it
    return s, pal, {"height": 0.03}


def beach_gull(variant):
    """A gull's wing for an area's party (the butterflies' slot): white with a grey back and a dark tip, hinged at the body
    (the origin) and reaching out along +x; the game draws it twice, mirrored, flapping (no ink or shadow). It carries a
    small white body along y, its head and orange beak towards -y."""
    pal = f.Palette()
    wing = pal.add("paper.gullwing", ("#F4F6F8", "#E8ECF0")[variant])
    grey = pal.add("paper.gullgrey", ("#B8C2CC", "#9EAAB6")[variant])
    tip = pal.add("paper.gulltip", "#3A3F4A")
    beak = pal.add("paper.gullbeak", "#F29A38")
    s = Shape()
    s.add(sphere(1.0, 10, 4), wing, xform(pos=(0.1, 0.0, 0.0), scale=(0.11, 0.05, 0.006)))
    s.add(sphere(1.0, 10, 4), grey, xform(pos=(0.08, 0.012, 0.004), scale=(0.08, 0.035, 0.005)))
    for i, (x, y) in enumerate(((0.2, -0.005), (0.215, 0.012), (0.205, 0.03))):
        s.add(sphere(1.0, 6, 3), tip, xform(pos=(x, y, 0.001), scale=(0.05, 0.012, 0.004), rot=(0, 0, -8 + 10 * i)))
    s.add(sphere(1.0, 10, 5), wing, xform(pos=(0.0, 0.0, 0.0), scale=(0.022, 0.07, 0.022)))
    s.add(sphere(0.02, 8, 5), wing, xform(pos=(0.0, -0.075, 0.008)))
    s.add(tube([(0.0, -0.09, 0.006), (0.0, -0.115, 0.003)], 0.007, 6, radius_end=0.002), beak)
    return s, pal, {"height": 0.02}


# --- the tantrum: the wave and the soaked machine -----------------------------------------------------------------------

WAVE_WIDTH = 3.2
WAVE_HEIGHT = 1.1


def wave_crest():
    """The boss's tantrum (D18): one curling wave about WAVE_WIDTH wide along x and WAVE_HEIGHT tall, rolling towards -y:
    a teal body lower at both ends, a lighter band under its lip, a white foam lip with bubbles, spray at its foot and a
    few pieces of junk riding it. Its origin is at its foot's middle."""
    pal = f.Palette()
    body = pal.add("plastic.wave", "#3FA3B5")
    light = pal.add("plastic.wavelight", "#8FDAE0")
    deep = pal.add("plastic.wavedeep", "#2F8296")
    foam = pal.add("plastic.foam", FOAM)
    j = f.junk_pal(pal)
    b = beach_pal(pal)
    s = Shape()
    n = 15
    geo, pts, env = curl(-WAVE_WIDTH / 2, WAVE_WIDTH / 2, n, 1.0, WAVE_HEIGHT, lean=0.1)
    s.add(geo, body)
    rng = random.Random(55)
    for i in range(1, n - 1):
        x, lean = pts[i][0], pts[i][1]
        wy, wz = env[i][0], env[i][1] / WAVE_HEIGHT
        # The light water in the hollow under the lip and a deeper band at the foot of its face.
        s.add(blob(0.09, 120 + i, 0.2, 1, scale=(1.9, 0.5, 0.8)), light, xform(pos=(x, lean - 0.3 * wy, 0.62 * wz)))
        s.add(blob(0.08, 160 + i, 0.2, 1, scale=(2.0, 0.5, 0.6)), deep, xform(pos=(x, lean - 0.3 * wy, 0.16 * wz)))
        # Foam along the lip, in clumps of different sizes, and drops flying off its tip.
        r = (0.06 + 0.035 * rng.random()) * (0.6 + 0.4 * wz)
        s.add(blob(r, 100 + i, 0.3, 1), foam, xform(pos=(x + rng.uniform(-0.05, 0.05), lean - 0.5 * wy, 1.03 * wz)))
        s.add(blob(r * 0.8, 200 + i, 0.3, 1), foam, xform(pos=(x + 0.1, lean - 0.62 * wy, 0.9 * wz)))
        if i % 2:
            s.add(sphere(0.03, 6, 3), foam, xform(pos=(x + rng.uniform(-0.08, 0.08), lean - 0.78 * wy, (0.82 + 0.2 * rng.random()) * wz)))
        # Foam streaks down the face and spray at the foot.
        if i % 3 == 1:
            s.add(sphere(1.0, 8, 3), foam, xform(pos=(x, lean - 0.29 * wy - 0.012, 0.42 * wz), rot=(0, 75, 0), scale=(0.12 * wz, 0.02, 0.025)))
        s.add(blob(0.07, 140 + i, 0.3, 1, scale=(1.6, 1.0, 0.5)), foam,
              xform(pos=(x + rng.uniform(-0.1, 0.1), lean - 0.36 * wy + rng.uniform(-0.05, 0.05), 0.03)))
    # Junk riding the wave's face.
    f.bottle(s, j["bottle"], j["cap"], xform(pos=(-0.7, -0.36, 0.42), rot=(60, 20, 0)), 1.2)
    flipflop(s, b, xform(pos=(0.35, -0.37, 0.48), rot=(70, 0, 30)), 1.3)
    f.can(s, j["can"], j["rim"], xform(pos=(1.0, -0.34, 0.28), rot=(50, -30, 0)), 1.3, crushed=0.2)
    buoy(s, b, xform(pos=(-1.15, -0.3, 0.3), rot=(70, 10, 0)), 0.75)
    return s, pal, {"height": WAVE_HEIGHT}


def soak_puddle():
    """The water a wave leaves under the machine it soaked: a flat puddle about 1.4 x 1.0 with a foam rim, light on it, a
    strand of seaweed and a shell (drawn without ink)."""
    pal = f.Palette()
    water = pal.add("glow.water", WATER)
    water_l = pal.add("glow.waterlight", WATER_LIGHT)
    foam = pal.add("plastic.foam", FOAM)
    weed = pal.add("paper.seaweed", "#3E8E5A")
    shell, rib = pal.add("paper.shell", "#F7E6D2"), pal.add("paper.shellrib", "#E8A88E")
    s = Shape()
    rng = random.Random(61)
    ring = []
    for i in range(24):  # an irregular outline
        a = 2 * math.pi * i / 24
        r = 1.0 + 0.12 * math.sin(3 * a + 0.5) + 0.06 * math.sin(7 * a)
        ring.append((0.7 * r * math.cos(a), 0.5 * r * math.sin(a)))
    verts = [(0.0, 0.0, 0.012)] + [(x, y, 0.012) for x, y in ring] + [(x * 1.03, y * 1.03, 0.0) for x, y in ring]
    faces = [(0, 1 + i, 1 + (i + 1) % 24) for i in range(24)]
    faces += [(1 + i, 25 + i, 25 + (i + 1) % 24, 1 + (i + 1) % 24) for i in range(24)]
    s.add((verts, g._orient(verts, faces, lambda c: (0.0, 0.0, -1.0))), water)
    for i in range(0, 24, 2):  # foam along the rim
        x, y = ring[i]
        s.add(sphere(0.045 + 0.015 * (i % 3), 6, 3), foam, xform(pos=(x * 0.97, y * 0.97, 0.014), scale=(1.4, 1.0, 0.35)))
    for (px, py, r) in ((-0.2, 0.1, 0.16), (0.25, -0.12, 0.1)):
        s.add(lathe([(r, 0.0), (0.0, 0.003)], 14, cap_bottom=False, scale_xy=(1.9, 0.5)), water_l, xform(pos=(px, py, 0.013)))
    s.add(blade([(0.2, 0.25, 0.018), (0.32, 0.18, 0.02), (0.42, 0.22, 0.018), (0.5, 0.15, 0.016)], [0.03, 0.04, 0.03, 0.012], 0.005, 0.006), weed)
    scallop(s, shell, rib, xform(pos=(-0.42, -0.2, 0.012), rot=(0, 0, rng.uniform(0, 90))), 1.0)
    return s, pal, {"height": 0.03}


def soak_seaweed():
    """A clump of seaweed the wave left on top of a machine, its strands drooping over the front edge (-y) and dripping,
    a starfish caught in it. Its origin is where it sits on the machine's top."""
    pal = f.Palette()
    weed = (pal.add("paper.seaweed", "#3E8E5A"), pal.add("paper.seaweeddark", "#2D6E48"), pal.add("paper.seaweedlight", "#6FB06A"))
    water_l = pal.add("glow.waterlight", WATER_LIGHT)
    star, dots = pal.add("paper.starwarm", "#F0845A"), pal.add("paper.stardotwarm", "#FFE3B0")
    s = Shape()
    s.add(blob(0.13, 77, 0.3, 2, scale=(1.3, 1.0, 0.55)), weed[1], xform(pos=(0, 0, 0.04)))
    s.add(blob(0.07, 78, 0.3, 1), weed[2], xform(pos=(-0.08, 0.04, 0.1)))
    for i in range(7):
        x = -0.15 + 0.05 * i
        pts = [(x, 0.02, 0.06), (x + 0.02, -0.1, 0.07), (x - 0.01, -0.17, 0.0), (x + 0.015, -0.19, -0.12), (x, -0.2, -0.22 - 0.03 * (i % 3))]
        s.add(blade(pts, [0.02, 0.026, 0.022, 0.016, 0.006], 0.006, 0.008), weed[i % 3])
        if i % 2 == 0:
            drop(s, water_l, (x, -0.205, -0.27 - 0.03 * (i % 3)), 0.014, 1.8)
    starfish(s, star, dots, xform(pos=(0.06, -0.02, 0.09), rot=(-15, 10, 30)), 0.9)
    return s, pal, {"height": 0.15}


MODELS = {
    "washer_brush": washer_brush,
    "marolao_angry": lambda: marolao("angry"),
    "marolao_worried": lambda: marolao("worried"),
    "marolao_defeated": lambda: marolao("defeated"),
    "marolao_bed": marolao_bed,
    "ground_lot2": lot2_slab,
    "backdrop_lot2": backdrop2,
    "lot2_driftwood": lot2_driftwood,
    "lot2_post": lambda: lot2_post(False),
    "lot2_post_rope": lambda: lot2_post(True),
    "beach_palm_round": lambda: beach_palm(False),
    "beach_palm_tall": lambda: beach_palm(True),
    "beach_umbrella_red": lambda: beach_umbrella(0),
    "beach_umbrella_blue": lambda: beach_umbrella(1),
    "beach_grass": beach_grass,
    "beach_shells_warm": lambda: beach_shells(0),
    "beach_shells_cool": lambda: beach_shells(1),
    "beach_tidepool": beach_tidepool,
    "beach_chair": beach_chair,
    "beach_flag": beach_flag,
    "beach_fence": beach_fence,
    "beach_plank": beach_plank,
    "beach_gull_a": lambda: beach_gull(0),
    "beach_gull_b": lambda: beach_gull(1),
    "wave_crest": wave_crest,
    "soak_puddle": soak_puddle,
    "soak_seaweed": soak_seaweed,
}
for _tier in range(4):
    MODELS[f"washer_{_tier + 1}"] = (lambda t=_tier: washer(t))
for _kind in ("flipflop", "buoy", "pail"):
    MODELS[f"item_{_kind}"] = (lambda k=_kind: beach_item(k))
    MODELS[f"item_{_kind}_gold"] = (lambda k=_kind: gold_of(beach_item(k), BEACH_GOLD_TOP[k]))
