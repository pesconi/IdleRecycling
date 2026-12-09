"""The Ferro-velho's models (IR.5c, world 3): a scrapyard cleaned area by area until it is a garden. The Magnet separator of
the line in its four models with its spinning drum, the boss Ferrugao (the Montao's skeleton with a new silhouette and
colours, D14: a grumpy heap of rusty scrap, not an evil one) and his bed in the finished garden, the yard's lot in the same
slots as the Lixao's (LotRevival.Looks: what goes away and what comes back), the scrap junk with its gold, and the
tantrum's rolling debris. Built in plain Python on ficha_models.py, ir_geometry.py and the Praia's shared shapes
(beach_models.py) and registered in stage_models.py (MODELS.update), which writes them with every other model of the game
and hashes this script with them.

Frames as in stage_models.py: x is the screen's right of the model, -y faces the camera, z up, the origin at the model's
foot (the rolling debris: at its axle, see RUBBLE_RADIUS); the backdrop is laid out in Unity metres through beach_models.U(). Seeded
randomness only: two runs give the same bytes.
"""

import math
import random

import ficha_models as f
import ir_geometry as g
import beach_models as b
from ir_geometry import Shape, xform, rbox, blob, sphere, tube, cylinder, lathe, torus

# The Magnet straddles the straight belt in the Washer's envelope (beach_models: WASHER_K, WASHER_INNER, WASHER_CLEAR):
# its frames stand from MAGNET_INNER outwards and nothing over the belt comes below the items' ~0.98.
MAGNET_K = b.WASHER_K
MAGNET_INNER = b.WASHER_INNER
# The drum turns across the belt (its axle along y) just over the items, at the same place in every model; its axle's
# ends sit in the bearings of the side frames (DRUM_AXLE from the middle).
DRUM_AT = (0.0, 0.0, 1.16)
DRUM_LENGTH = 1.0
DRUM_RADIUS = 0.15
DRUM_AXLE = MAGNET_INNER + 0.03

# The tantrum's debris rolls on the field towards the camera: each is modelled round its axle (along x) and the game lifts
# it by its radius (the outermost point of its tread) and turns it about x as it rolls.
RUBBLE_RADIUS = {"rubble_tire": 0.4, "rubble_barrel": 0.31, "rubble_wheel": 0.34}

MAGNET_RED = "#D9473B"
COPPER = "#C8783A"
CREAM = "#F2EBDA"


# --- shapes these models share ----------------------------------------------------------------------------------------

def facing(direction, *, pos=(0.0, 0.0, 0.0), spin=0.0):
    """A transform that turns a shape's +z towards `direction` (spun first by `spin` degrees about its own z)."""
    d = g.vnorm(direction)
    tilt = math.degrees(math.acos(max(-1.0, min(1.0, d[2]))))
    turn = math.degrees(math.atan2(d[0], -d[1])) if abs(d[2]) < 0.9999 else 0.0
    return g.chain(xform(rot=(0.0, 0.0, spin)), xform(rot=(tilt, 0.0, turn), pos=pos))


def along(a, b_):
    """Where a shape modelled along x goes to run from a to b: its middle, its length and its rotation."""
    d = g.vsub(b_, a)
    length = g.vlen(d)
    pitch = math.degrees(math.asin(max(-1.0, min(1.0, -d[2] / length))))
    yaw = math.degrees(math.atan2(d[1], d[0]))
    return g.vmul(g.vadd(a, b_), 0.5), length, (0.0, pitch, yaw)


def bar(s, part, a, b_, half_w, half_t, r=0.01):
    """A chamfered bar from a to b (half_w wide across, half_t thick up)."""
    mid, length, rot = along(a, b_)
    s.add(rbox(length / 2, half_w, half_t, r=r), part, xform(pos=mid, rot=rot))


def chamfer_box(hx, hy, hz, c):
    """A box with every edge cut by one 45-degree chamfer of c: the lightest box with an edge (44 triangles), for the
    pieces repeated many times (bricks, lugs, crushed cars)."""
    verts, index = [], {}
    signs = (-1, 1)
    half = (hx, hy, hz)
    for sx in signs:
        for sy in signs:
            for sz in signs:
                for axis in range(3):
                    p = [sx * (hx - c), sy * (hy - c), sz * (hz - c)]
                    p[axis] = (sx, sy, sz)[axis] * half[axis]
                    index[(sx, sy, sz, axis)] = len(verts)
                    verts.append(tuple(p))
    faces = []
    for axis in range(3):
        u, v = [a for a in range(3) if a != axis]
        for sa in signs:
            quad = []
            for su, sv in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
                key = [0, 0, 0]
                key[axis], key[u], key[v] = sa, su, sv
                quad.append(index[(*key, axis)])
            faces.append(tuple(quad))
    for a, bb in ((0, 1), (0, 2), (1, 2)):
        third = 3 - a - bb
        for sa in signs:
            for sb in signs:
                quad = []
                for st, ax in ((-1, a), (-1, bb), (1, bb), (1, a)):
                    key = [0, 0, 0]
                    key[a], key[bb], key[third] = sa, sb, st
                    quad.append(index[(*key, ax)])
                faces.append(tuple(quad))
    for sx in signs:
        for sy in signs:
            for sz in signs:
                faces.append(tuple(index[(sx, sy, sz, axis)] for axis in range(3)))
    return verts, g._orient(verts, faces, lambda c_: (0.0, 0.0, 0.0))


def prism(outline, rings):
    """A flat outline (counter-clockwise (x, y) points, star-shaped about the origin) stood up through rings of
    (inset, z): the inset pulls the outline towards the origin, so a ring of inset makes a chamfer. Capped both ends."""
    verts, faces, loops = [], [], []
    for inset, z in rings:
        loop = []
        for x, y in outline:
            r = math.hypot(x, y)
            k = max(r - inset, 0.0) / r
            loop.append(len(verts))
            verts.append((x * k, y * k, z))
        loops.append(loop)
    n = len(outline)
    for i in range(len(loops) - 1):
        for j in range(n):
            k = (j + 1) % n
            faces.append((loops[i][j], loops[i][k], loops[i + 1][k], loops[i + 1][j]))
    for loop, z, up in ((loops[0], rings[0][1], False), (loops[-1], rings[-1][1], True)):
        c = len(verts)
        verts.append((0.0, 0.0, z))
        for j in range(n):
            k = (j + 1) % n
            faces.append((c, loop[j], loop[k]) if up else (c, loop[k], loop[j]))
    return verts, faces


def star_disc(points, r_out, r_in, thick, cup=0.0):
    """A flat star lying on z = 0..thick (petals of a flower, a sheet-metal spinner): `points` tips at r_out, lifted by
    cup, notches at r_in."""
    n = 2 * points
    ring = []
    for i in range(n):
        a = math.pi * i / points
        tip = i % 2 == 0
        r = r_out if tip else r_in
        ring.append((r * math.cos(a), r * math.sin(a), cup if tip else 0.0))
    verts = [(0.0, 0.0, thick)] + [(x, y, z + thick) for x, y, z in ring] + [(0.0, 0.0, 0.0)] + ring
    faces = []
    for i in range(n):
        k = (i + 1) % n
        faces.append((0, 1 + i, 1 + k))
        faces.append((n + 1, n + 2 + k, n + 2 + i))
        faces.append((n + 2 + i, n + 2 + k, 1 + k, 1 + i))
    return verts, faces


def ring_section(profile, segments):
    """A ring revolved about z from a closed section (counter-clockwise (radius, z) points): a tyre's casing."""
    verts, faces = lathe(list(profile) + [profile[0]], segments, cap_bottom=False, cap_top=False)
    return verts, faces


def sheet(grid, thickness, part_of=None):
    """A thin sheet from a grid of points (rows along u, columns along v) given with its face up, `thickness` down along
    -z: the top, the underside and the four edges. part_of(i, j) -> part index for each top cell (None: one part, 0).
    Returns (verts, faces, parts)."""
    nu, nv = len(grid), len(grid[0])
    top = [[None] * nv for _ in range(nu)]
    bottom = [[None] * nv for _ in range(nu)]
    verts = []
    for i in range(nu):
        for j in range(nv):
            top[i][j] = len(verts)
            verts.append(grid[i][j])
            bottom[i][j] = len(verts)
            p = grid[i][j]
            verts.append((p[0], p[1], p[2] - thickness))
    faces, parts = [], []

    def facing_(face, want):
        pts = [verts[k] for k in face]
        n = (0.0, 0.0, 0.0)
        for k in range(len(pts)):
            n = g.vadd(n, g.vcross(pts[k], pts[(k + 1) % len(pts)]))
        return face if g.vdot(n, want) >= 0.0 else tuple(reversed(face))

    for i in range(nu - 1):
        for j in range(nv - 1):
            faces.append(facing_((top[i][j], top[i + 1][j], top[i + 1][j + 1], top[i][j + 1]), (0.0, 0.0, 1.0)))
            parts.append(part_of(i, j) if part_of else 0)
            faces.append(facing_((bottom[i][j], bottom[i + 1][j], bottom[i + 1][j + 1], bottom[i][j + 1]), (0.0, 0.0, -1.0)))
            parts.append(0)
    edges = [((0, j), (0, j + 1), (1, j)) for j in range(nv - 1)] + [((nu - 1, j), (nu - 1, j + 1), (nu - 2, j)) for j in range(nv - 1)]
    edges += [((i, 0), (i + 1, 0), (i, 1)) for i in range(nu - 1)] + [((i, nv - 1), (i + 1, nv - 1), (i, nv - 2)) for i in range(nu - 1)]
    for (a, b_, inside) in edges:
        want = g.vsub(grid[a[0]][a[1]], grid[inside[0]][inside[1]])
        faces.append(facing_((top[a[0]][a[1]], top[b_[0]][b_[1]], bottom[b_[0]][b_[1]], bottom[a[0]][a[1]]), want))
        parts.append(0)
    return verts, faces, parts


def add_sheet(s, built, parts_map, transform=None):
    """Adds a sheet() with its own parts mapped to the palette."""
    verts, faces, parts = built
    base = len(s.verts)
    s.verts.extend(transform(v) if transform else v for v in verts)
    for face, part in zip(faces, parts):
        s.faces.append(tuple(base + i for i in face))
        s.parts.append(parts_map[part])


def corrugated(width, height, waves, amp, thick):
    """A panel of corrugated sheet standing in the x-z plane from x = 0 to width (its ribs upright), waving in y."""
    steps = waves * 4
    grid = []
    for i in range(steps + 1):
        x = width * i / steps
        y = amp * math.sin(2 * math.pi * waves * i / steps)
        grid.append([(x, y - thick / 2, 0.0), (x, y - thick / 2, height)])
    # Built as a sheet lying down (its face up), then stood up: +z of the sheet becomes -y (the face to the camera).
    flat = [[(p[0], p[2], -p[1] + thick / 2) for p in row] for row in grid]
    verts, faces, parts = sheet(flat, thick)
    stand = lambda v: (v[0], -v[2], v[1])  # noqa: E731
    return [stand(v) for v in verts], faces, parts


def spring(s, part, transform, radius=0.06, wire=0.013, turns=4.0, height=0.3, per_turn=7, segments=5):
    """A coil spring standing on its foot along +z."""
    n = int(turns * per_turn) + 1
    pts = [(radius * math.cos(2 * math.pi * i / per_turn), radius * math.sin(2 * math.pi * i / per_turn), height * i / (n - 1))
           for i in range(n)]
    s.add(tube(pts, wire, segments), part, transform)


def hex_bolt(s, part, transform, size=0.05):
    """A big hex bolt head standing on +z, with a chamfered top."""
    s.add(lathe([(size, 0.0), (size, size * 0.6), (size * 0.8, size * 0.85), (0.0, size * 0.85)], 6), part, transform)


# --- scrap junk (the lot, the line, the boss, the bins) ----------------------------------------------------------------

def scrap_pal(pal):
    return {
        "steel": pal.add("metal.scrap", "#8D9BA8"),
        "steel_d": pal.add("metal.scrapdark", "#55606D"),
        "chrome": pal.add("metal.chrome", "#C9D3DA"),
        "rust": pal.add("paper.rust", "#B05A2C"),
        "rust_l": pal.add("paper.rustlight", "#D27C3E"),
        "pipe": pal.add("metal.pipe", "#6F8A80"),
        "sheet": pal.add("metal.sheet", "#97A3AD"),
        "paint": pal.add("metal.sheetpaint", "#3F82B8"),
        "logo": pal.add("metal.hubcaplogo", "#B8423A"),
        "inner": pal.add("ink.inner", f.INK_INNER),
    }


def gear_outline(teeth, r_root, r_tip):
    w = 2 * math.pi / teeth
    pts = []
    for i in range(teeth):
        for da, r in ((-0.3, r_root), (-0.15, r_tip), (0.15, r_tip), (0.3, r_root)):
            a = (i + da) * w
            pts.append((r * math.cos(a), r * math.sin(a)))
    return pts


def gear(s, c, transform, size=1.0, teeth=10, detail=True):
    """A cog lying flat: a toothed plate with chamfered faces, a raised hub with its axle hole, holes through its web."""
    k = size
    s.add(prism(gear_outline(teeth, 0.13 * k, 0.165 * k), [(0.008 * k, 0.0), (0.0, 0.008 * k), (0.0, 0.042 * k), (0.008 * k, 0.05 * k)]),
          c["steel"], transform)
    s.add(cylinder(0.05 * k, 0.072 * k, 0.01 * k, 12), c["steel_d"], transform)
    s.add(lathe([(0.022 * k, 0.0), (0.0, -0.004)], 10, cap_bottom=False), c["inner"], g.chain(xform(pos=(0, 0, 0.0725 * k)), transform))
    if detail:
        for i in range(4):
            a = math.pi / 4 + i * math.pi / 2
            s.add(lathe([(0.024 * k, 0.0), (0.0, -0.003)], 8, cap_bottom=False), c["inner"],
                  g.chain(xform(pos=(0.09 * k * math.cos(a), 0.09 * k * math.sin(a), 0.0505 * k)), transform))
        s.add(blob(0.05 * k, 301, 0.3, 1, scale=(1.4, 1.0, 0.16)), c["rust"], g.chain(xform(pos=(-0.11 * k, 0.03 * k, 0.05 * k), rot=(0, 0, 30)), transform))


def hubcap(s, c, transform, size=1.0, detail=True):
    """A car's hubcap lying face up: a domed disc with a rolled lip, raised spokes, vents between them and a logo."""
    k = size
    prof = [(0.165 * k, 0.0), (0.172 * k, 0.012 * k), (0.162 * k, 0.026 * k), (0.13 * k, 0.045 * k), (0.085 * k, 0.062 * k),
            (0.04 * k, 0.072 * k), (0.0, 0.075 * k)]
    s.add(lathe(prof, 18), c["chrome"], transform)
    s.add(lathe([(0.04 * k, 0.0), (0.035 * k, 0.012 * k), (0.0, 0.016 * k)], 10), c["logo"], g.chain(xform(pos=(0, 0, 0.07 * k)), transform))
    if not detail:
        return
    for i in range(5):
        a = 2 * math.pi * i / 5
        mid = (0.1 * k * math.cos(a), 0.1 * k * math.sin(a), 0.058 * k)
        s.add(chamfer_box(0.05 * k, 0.012 * k, 0.008 * k, 0.004 * k), c["steel"],
              g.chain(xform(rot=(0, 18, math.degrees(a)), pos=mid), transform))
        b_ = a + math.pi / 5
        s.add(sphere(1.0, 6, 2), c["inner"], g.chain(xform(scale=(0.03 * k, 0.012 * k, 0.006 * k), rot=(0, 18, math.degrees(b_)),
                                                           pos=(0.105 * k * math.cos(b_), 0.105 * k * math.sin(b_), 0.056 * k)), transform))
    s.add(blob(0.04 * k, 311, 0.3, 1, scale=(1.5, 1.0, 0.2)), c["rust"], g.chain(xform(pos=(0.1 * k, -0.09 * k, 0.04 * k), rot=(-12, 0, -40)), transform))


def elbow_path(k):
    """The centre line of a bent pipe lying flat: a leg, a quarter bend and a shorter leg, round the origin."""
    pts = [(-0.2 * k, -0.1 * k, 0.0)]
    for i in range(6):  # the bend: a quarter circle of 0.1 about (-0.06, 0)
        a = -math.pi / 2 + (math.pi / 2) * i / 5
        pts.append((-0.06 * k + 0.1 * k * math.cos(a), 0.1 * k * math.sin(a), 0.0))
    pts.append((0.04 * k, 0.14 * k, 0.0))
    return [(x + 0.08 * k, y - 0.02 * k, z) for x, y, z in pts]


def pipe(s, c, transform, size=1.0, detail=True):
    """A section of bent iron pipe lying flat with a bolted flange at each end, blotched with rust."""
    k = size
    pts = elbow_path(k)
    r = 0.045 * k
    s.add(tube(pts, r, 10), c["pipe"], transform)
    ends = ((pts[0], (-1.0, 0.0, 0.0)), (pts[-1], (0.0, 1.0, 0.0)))
    for p, d in ends:
        base = g.vsub(p, g.vmul(d, 0.012 * k))
        s.add(cylinder(0.07 * k, 0.032 * k, 0.008 * k, 12), c["steel_d"], g.chain(facing(d, pos=base), transform))
        if detail:
            for i in range(4):
                a = math.pi / 4 + i * math.pi / 2
                s.add(sphere(0.012 * k, 6, 3), c["chrome"],
                      g.chain(xform(pos=(0.052 * k * math.cos(a), 0.052 * k * math.sin(a), 0.034 * k)), facing(d, pos=base), transform))
    if detail:
        for (i, seed) in ((3, 321), (7, 322)):
            p = pts[i]
            s.add(blob(0.04 * k, seed, 0.3, 1, scale=(1.6, 1.1, 0.5)), c["rust"], g.chain(xform(pos=(p[0], p[1], p[2] + 0.03 * k)), transform))


def scrap_sheet_shape(seed, k=1.0, nu=9, nv=7):
    """A crumpled sheet of painted metal (a car's panel): a bent grid with seeded creases, the paint peeling off its
    corner."""
    rng = random.Random(seed)
    hx, hy = 0.19 * k, 0.14 * k
    lumps = [(rng.uniform(-hx, hx), rng.uniform(-hy, hy), rng.uniform(-0.03, 0.03) * k, rng.uniform(0.05, 0.1) * k) for _ in range(4)]
    grid = []
    for i in range(nu):
        row = []
        for j in range(nv):
            x = -hx + 2 * hx * i / (nu - 1)
            y = -hy + 2 * hy * j / (nv - 1)
            z = 0.045 * k * math.sin(math.pi * (x / hx + 1.0) * 0.5) ** 2  # a fold along y, the middle raised
            z += 0.035 * k * max(0.0, x / hx) ** 2 * (1.0 if y > 0 else 0.4)  # an end curling up
            for lx, ly, h, r in lumps:
                z += h * math.exp(-((x - lx) ** 2 + (y - ly) ** 2) / (r * r))
            row.append((x, y + 0.012 * k * math.sin(3.0 * x / hx), z + 0.01 * k))
        grid.append(row)
    peel = lambda i, j: 1 if (i / (nu - 1) + 0.8 * j / (nv - 1)) > 0.9 or (i < nu * 0.2 and j > nv * 0.6) else 2  # noqa: E731 - painted: 2
    return sheet(grid, 0.008 * k, peel)


def scrap_item(kind):
    """A piece of scrap on its own, lying as it lies on the lot or the belt."""
    pal = f.Palette()
    c = scrap_pal(pal)
    s = Shape()
    if kind == "gear":
        gear(s, c, xform(), 1.0)
    elif kind == "hubcap":
        hubcap(s, c, xform(), 1.0)
    elif kind == "pipe":
        pipe(s, c, xform(pos=(0, 0, 0.07)), 1.0)
    elif kind == "sheet":
        add_sheet(s, scrap_sheet_shape(5), {0: c["sheet"], 1: c["sheet"], 2: c["paint"]})
        for (x, y) in ((-0.15, -0.1), (-0.15, 0.1), (0.0, -0.11)):  # rivets left along its edge
            s.add(sphere(0.01, 6, 3), c["chrome"], xform(pos=(x, y, 0.016 + (0.003 if x == 0.0 else 0.0))))
    else:
        raise ValueError(kind)
    return s, pal, {"height": 0.35}


SCRAP_GOLD_TOP = {"gear": 0.1, "hubcap": 0.11, "pipe": 0.16}


def scrap_scatter(s, c, j, seed, mounds, count, size=1.0, avoid=None):
    """Scrap half-buried in a heap's surface, sticking outwards (as ficha_models.junk_scatter)."""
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
        k = size * rng.uniform(1.2, 1.6)
        kind = placed % 5
        if kind == 0:
            gear(s, c, g.chain(xform(rot=(rng.uniform(55, 80), 0, 0)), out), k, teeth=8, detail=False)
        elif kind == 1:
            f.can(s, j["can"], j["rim"], g.chain(xform(pos=(-0.1 * k, 0, 0.02), rot=(0, 78, 0)), out), k, crushed=rng.uniform(0.1, 0.4))
        elif kind == 2:
            pipe(s, c, g.chain(xform(rot=(0, rng.uniform(50, 75), 0)), out), k * 0.9, detail=False)
        elif kind == 3:
            hubcap(s, c, g.chain(xform(rot=(rng.uniform(50, 75), 0, 0)), out), k, detail=False)
        else:
            add_sheet(s, scrap_sheet_shape(seed + placed, k * 1.2, 5, 4), {0: c["sheet"], 1: c["sheet"], 2: c["paint"]},
                      g.chain(xform(rot=(rng.uniform(50, 80), 0, 0)), out))
        placed += 1


# --- the Magnet separator (world 3: the cans are pulled out of the junk) -----------------------------------------------

def horseshoe(s, red, steel, transform, k=1.0, radius=0.2, leg=0.12, thick=0.06, segments=10, arc_points=10):
    """The magnet's sign: a red horseshoe standing in the x-z plane, its arc up, its legs down to steel poles that end at
    z = 0."""
    r, t = radius * k, thick * k
    pole = 0.07 * k
    top = leg * k + pole
    arc = [(-r * math.cos(math.pi * i / arc_points), 0.0, top + r * math.sin(math.pi * i / arc_points)) for i in range(arc_points + 1)]
    pts = [(-r, 0.0, pole)] + arc + [(r, 0.0, pole)]
    s.add(tube(pts, t, segments), red, transform)
    for x in (-r, r):
        s.add(tube([(x, 0.0, 0.0), (x, 0.0, pole + 0.004)], t * 1.02, segments), steel, transform)
    return top + r + t


def bin_of_cans(s, c, j, pos, k=1.0, wooden=False, seed=0):
    """The bin the magnet drops the cans in: a steel tub (a wooden crate on the first model), three cans showing over
    its rim."""
    x, y, z = pos
    if wooden:
        h = 0.32 * k
        s.add(rbox(0.19 * k, 0.17 * k, h / 2, r=0.02, inner=1), c["body"], xform(pos=(x, y, z + h / 2)))
        s.add(chamfer_box(0.16 * k, 0.14 * k, 0.01, 0.004), c["inner"], xform(pos=(x, y, z + h - 0.004)))
        for zz in (0.08, 0.24):
            s.add(chamfer_box(0.195 * k, 0.175 * k, 0.018, 0.007), c["band"], xform(pos=(x, y, z + zz * k)))
        rim = h
    else:
        h = 0.36 * k
        s.add(lathe([(0.15 * k, 0.0), (0.16 * k, 0.02 * k), (0.19 * k, h - 0.02 * k), (0.195 * k, h)], 16), c["band"], xform(pos=(x, y, z)))
        s.add(cylinder(0.178 * k, 0.006, 0.002, 16), c["inner"], xform(pos=(x, y, z + h - 0.012 * k)))
        s.add(torus(0.19 * k, 0.016 * k, 16, 5), c["steel"], xform(pos=(x, y, z + h)))
        rim = h
    rng = random.Random(seed)
    for i, (dx, dy, tilt) in enumerate(((-0.07, 0.03, 25), (0.06, 0.05, -20), (0.0, -0.06, 10))):
        f.can(s, j["can"], j["rim"], xform(pos=(x + dx * k, y + dy * k, z + rim - 0.15 * k), rot=(tilt, rng.uniform(-15, 15), 40 * i)), 0.8 * k,
              crushed=0.15 * i)


def chute(s, c, j, top, bottom, width, can=True):
    """A sloped trough from the drum down to the bin, its two lips, a can sliding down it."""
    mid, length, rot = along(top, bottom)
    s.add(rbox(length / 2, width, 0.012, r=0.006), c["steel"], xform(pos=mid, rot=rot))
    for side in (-1, 1):
        s.add(chamfer_box(length / 2, 0.01, 0.035, 0.005), c["frame"],
              g.chain(xform(pos=(0, side * width, 0.03)), xform(pos=mid, rot=rot)))
    if can:
        f.can(s, j["can"], j["rim"], g.chain(xform(pos=(0.0, 0.0, 0.08), rot=(0, 90, 0)), xform(pos=(length * 0.1, 0, 0.012)), xform(pos=mid, rot=rot)),
              0.8, crushed=0.2)


def magnet(tier):
    """The Magnet separator in the line's four models: a frame over the straight belt (origin at the belt's middle on the
    ground) holding the drum (magnet_drum) at DRUM_AT, a chute down to a bin of caught cans at the front right. Wood with
    a red horseshoe on top and a crank; steel with the electromagnet's housing, its copper coil and the horseshoe sign;
    safety bands, a beacon, a ladder and a warning sign; bigger and doubled with two coils, the horseshoe on the roof, a
    control cabinet and a second bin."""
    pal = f.Palette()
    c = f.machine_pal(pal, tier)
    red = pal.add("metal.magnet", MAGNET_RED)
    copper = pal.add("metal.copper", COPPER)
    j = f.junk_pal(pal)
    s = Shape()
    k = MAGNET_K[tier]
    hl = 0.29 + 0.035 * tier  # half its length along the belt
    Y = MAGNET_INNER
    t = 0.06  # half a side frame's thickness
    wy = Y + t
    front = -(Y + 2 * t)
    axle_z = DRUM_AT[2]
    if tier == 0:
        return magnet_wooden(s, pal, c, j, red, hl)
    skirt = 0.56
    under = axle_z + DRUM_RADIUS + 0.07 + 0.03 * tier  # the housing's underside
    hh = 0.13 + 0.03 * tier  # half the housing's height
    hz = under + hh
    for side in (-1, 1):
        y = side * wy
        s.add(rbox(hl + 0.045, t + 0.035, 0.045, r=0.015), c["frame"], xform(pos=(0, y, 0.045)))  # foot rail
        s.add(rbox(hl - 0.03, t * 0.8, skirt / 2, r=0.03, inner=2), c["body"], xform(pos=(0, y, skirt / 2)))  # skirt wall
        for x in (-hl, hl):  # corner posts
            s.add(rbox(0.04, t + 0.015, under / 2, r=0.014), c["frame"], xform(pos=(x, y, under / 2)))
        s.add(rbox(hl + 0.05, t + 0.02, 0.035, r=0.014), c["frame"], xform(pos=(0, y, under - 0.035)))  # top rail
        # The bearing strut up from the skirt and the bearing the drum's axle turns in.
        s.add(rbox(0.05, t * 0.7, (axle_z - skirt) / 2 + 0.02, r=0.015), c["frame"], xform(pos=(0, y, (axle_z + skirt) / 2)))
        s.add(cylinder(0.085, 2 * t + 0.04, 0.012, 14), c["steel"], xform(pos=(0, y + t + 0.02, axle_z), rot=(90, 0, 0)))
        s.add(sphere(0.035, 8, 4), c["rivet"], xform(pos=(0, y + side * (t + 0.025), axle_z), scale=(1.0, 0.6, 1.0)))
    f.rivets_line(s, c["rivet"], (-hl * 0.75, front - 0.002, skirt * 0.8), (hl * 0.75, front - 0.002, skirt * 0.8), 4 + tier, 0.018)
    # The electromagnet's housing over the drum, on two beams across the belt, shorter than the drum so the drum's ends
    # show in front of it: a dark pole face under it, the copper coil round its lower half, rivets along its front.
    for x in (-hl, hl):
        s.add(rbox(0.045, wy + t, 0.035, r=0.014), c["frame"], xform(pos=(x, 0, under - 0.035)))
    hx = hl * 0.92 if tier < 3 else hl + 0.05
    hy = 0.42
    s.add(rbox(hx, hy, hh, r=0.04, inner=2), c["body"], xform(pos=(0, 0, hz)))
    s.add(rbox(hx * 0.8, hy - 0.04, 0.02, r=0.008), c["stripe"], xform(pos=(0, 0, under - 0.012)))
    coils = ((hz - hh * 0.45,),) if tier < 3 else ((hz - hh * 0.55,), (hz + hh * 0.05,))
    for (cz,) in coils:
        s.add(rbox(hx + 0.022, hy + 0.022, hh * 0.24, r=0.02), copper, xform(pos=(0, 0, cz)))
        for dz in (-hh * 0.1, hh * 0.1):  # the windings' lines
            s.add(rbox(hx + 0.026, hy + 0.026, 0.006, r=0.003), c["frame"], xform(pos=(0, 0, cz + dz)))
    f.rivets_line(s, c["rivet"], (-hx * 0.85, -hy - 0.005, hz + hh * 0.55), (hx * 0.85, -hy - 0.005, hz + hh * 0.55), 4 + tier, 0.016)
    roof = hz + hh
    for y in (-hy * 0.55, hy * 0.55):  # cooling fins along the roof's front and back
        for i in range(3):
            s.add(chamfer_box(hx * 0.8, 0.012, 0.03, 0.005), c["frame"], xform(pos=(0, y + (i - 1) * 0.06, roof + 0.025)))
    # The red horseshoe on its saddle on the roof: what the machine is, read from afar (two on the last model).
    shoes = ((0.0, 0.8 + 0.1 * tier),) if tier < 3 else ((-0.25, 0.85), (0.25, 0.85))
    for (x, size) in shoes:
        s.add(rbox(0.25 * size, 0.08, 0.03, r=0.012), c["frame"], xform(pos=(x, 0, roof + 0.03)))
        shoe_top = horseshoe(s, red, c["steel"], xform(pos=(x, 0, roof + 0.06)), k=size)
    # The junction box on the right and its cable up into the housing.
    s.add(rbox(0.07, 0.04, 0.09, r=0.015), c["frame"], xform(pos=(hl + 0.05, front + 0.02, skirt + 0.25)))
    s.add(tube([(hl + 0.05, front + 0.02, skirt + 0.34), (hl + 0.05, front + 0.02, roof - 0.02), (hx * 0.7, front + 0.02, roof + 0.02),
                (hx * 0.6, 0.0, roof + 0.02)], 0.016, 6), c["rubber"])
    # The chute from the drum's front down to the bin at the front right, cans in the bin and one on the way.
    bx, by = hl + 0.2, front - 0.24
    chute(s, c, j, (hl * 0.25, front - 0.02, axle_z - 0.12), (bx - 0.08, by + 0.06, 0.42 * k), 0.09)
    bin_of_cans(s, c, j, (bx, by, 0.0), 1.0, seed=tier)
    height = roof + 0.06 + shoe_top
    if tier >= 2:
        f.hazard_band(s, c, (0, 0, 0.28), hl * 0.85, wy + t * 0.8, 0.11 * k, 9)
        f.beacon(s, c, (hx * 0.8, -hy * 0.6, roof), k)
        for yy in (-0.07, 0.07):  # the ladder up the left end
            s.add(rbox(0.014, 0.014, roof / 2, r=0.005), c["steel"], xform(pos=(-hl - 0.1, yy - 0.25, roof / 2)))
        for zi in range(6):
            s.add(rbox(0.012, 0.08, 0.012, r=0.005), c["steel"], xform(pos=(-hl - 0.1, -0.25, 0.18 + zi * roof / 6.4)))
        # The warning sign on the front left post: a yellow diamond with a dark horseshoe.
        sx, sz = -hl, skirt + 0.22
        s.add(rbox(0.075, 0.008, 0.075, r=0.01), c["accent"], xform(pos=(sx, front - 0.025, sz), rot=(0, 45, 0)))
        s.add(rbox(0.082, 0.006, 0.082, r=0.01), c["stripe"], xform(pos=(sx, front - 0.018, sz), rot=(0, 45, 0)))
        horseshoe(s, c["stripe"], c["stripe"], xform(pos=(sx, front - 0.036, sz - 0.045)), k=0.2, radius=0.2, leg=0.08, thick=0.06,
                  segments=5, arc_points=5)
    if tier >= 3:
        # The control cabinet at the left end with its cable, a second bin and beacon.
        cx = -hl - 0.33
        s.add(rbox(0.13, 0.2, 0.36, r=0.03, inner=1), c["frame"], xform(pos=(cx, 0.15, 0.36)))
        s.add(rbox(0.09, 0.012, 0.12, r=0.01), c["steel"], xform(pos=(cx, -0.055, 0.5)))
        for i, lamp in enumerate((c["lamp"], c["accent"], pal.add("glow.go", "#7FE08A"))):
            s.add(sphere(0.02, 8, 4), lamp, xform(pos=(cx - 0.05 + 0.05 * i, -0.06, 0.32)))
        s.add(tube([(cx, 0.15, 0.72), (cx, 0.15, roof - 0.1), (-hx * 0.9, 0.15, roof - 0.1)], 0.02, 6), c["rubber"])
        bin_of_cans(s, c, j, (-hl - 0.25, front - 0.28, 0.0), 0.9, seed=7)
        chute(s, c, j, (-hl * 0.25, front - 0.02, axle_z - 0.12), (-hl - 0.18, front - 0.2, 0.4), 0.08, can=False)
        f.beacon(s, c, (-hx * 0.8, -hy * 0.6, roof), k)
    return s, pal, {"height": height}


def magnet_wooden(s, pal, c, j, red, hl):
    """The Magnet's first model: a wooden frame on four legs over the belt, the drum's axle in strapped wooden struts with
    a crank, a red horseshoe magnet bolted on the top beam, a wooden chute to a crate of cans."""
    Y = MAGNET_INNER
    axle_z = DRUM_AT[2]
    wy = Y + 0.06
    front = -(wy + 0.045)
    top = 1.5
    for x in (-hl, hl):
        for y in (-wy, wy):
            s.add(rbox(0.045, 0.045, top / 2, r=0.014), c["frame"], xform(pos=(x, y, top / 2)))
    for y in (-wy, wy):
        s.add(rbox(hl + 0.06, 0.045, 0.04, r=0.012), c["frame"], xform(pos=(0, y, top + 0.02)))  # top rails along the belt
        s.add(rbox(hl * 0.95, 0.03, 0.035, r=0.01), c["frame"], xform(pos=(0, y, 0.2)))  # low rails
        s.add(rbox(hl * 1.05, 0.018, 0.022, r=0.008), c["frame"], xform(pos=(0, y + math.copysign(0.03, y), 0.62), rot=(0, 48, 0)))  # brace
        # The strut that carries the axle, strapped to the low rail, and the strap round the axle.
        s.add(rbox(0.05, 0.035, (axle_z - 0.2) / 2 + 0.03, r=0.012), c["body"], xform(pos=(0, y, (axle_z + 0.2) / 2)))
        s.add(cylinder(0.075, 0.12, 0.012, 14), c["band"], xform(pos=(0, y + 0.06, axle_z), rot=(90, 0, 0)))
        f.rivets_line(s, c["rivet"], (0, y - math.copysign(0.065, -y), axle_z + 0.05), (0, y - math.copysign(0.065, -y), axle_z - 0.05), 2, 0.014)
    for x in (-hl, hl):  # beams across the belt at the top, and the middle beam the horseshoe stands on
        s.add(rbox(0.045, wy + 0.06, 0.04, r=0.012), c["frame"], xform(pos=(x, 0, top + 0.08)))
    s.add(rbox(hl + 0.07, 0.05, 0.045, r=0.014), c["body"], xform(pos=(0, 0, top + 0.165)))
    for x in (-hl * 0.55, hl * 0.55):  # rope lashings
        s.add(torus(0.06, 0.012, 10, 4), c["canvas"], xform(pos=(x, 0, top + 0.165), rot=(0, 90, 0), scale=(1.0, 1.0, 1.0)))
    shoe_top = horseshoe(s, red, c["steel"], xform(pos=(0, 0, top + 0.21)))
    for x in (-0.6, -0.2, 0.2, 0.6):  # plank seams on the middle beam
        s.add(chamfer_box(0.006, 0.052, 0.04, 0.002), c["frame"], xform(pos=(x * hl, 0, top + 0.165)))
    # The crank on the front bearing.
    cy = -wy - 0.13
    s.add(tube([(0, cy + 0.06, axle_z), (0, cy - 0.02, axle_z)], 0.02, 8), c["steel"])
    s.add(chamfer_box(0.11, 0.015, 0.025, 0.007), c["band"], xform(pos=(0.08, cy - 0.02, axle_z + 0.04), rot=(0, -30, 0)))
    s.add(tube([(0.17, cy - 0.03, axle_z + 0.09), (0.17, cy - 0.12, axle_z + 0.09)], 0.022, 8), c["body"])
    # The wooden chute and the crate of cans.
    bx, by = hl + 0.2, front - 0.22
    chute(s, c, j, (hl * 0.25, front - 0.02, axle_z - 0.14), (bx - 0.08, by + 0.05, 0.36), 0.09)
    bin_of_cans(s, c, j, (bx, by, 0.0), 1.0, wooden=True, seed=0)
    return s, pal, {"height": top + 0.21 + shoe_top}


def magnet_drum():
    """The Magnet's drum: a red core across the belt (along y) ringed by raised steel pole bars along its length, steel
    flanges with bolts at both ends and its axle; the game puts its middle at DRUM_AT in every model and spins it about y."""
    pal = f.Palette()
    red = pal.add("metal.magnet", MAGNET_RED)
    steel = pal.add("metal.steel", "#A9B6C0")
    dark = pal.add("metal.frame", "#34475A")
    bolt = pal.add("metal.rivet", "#C9D3DA")
    s = Shape()
    half = DRUM_LENGTH / 2
    r = DRUM_RADIUS
    s.add(cylinder(r - 0.012, DRUM_LENGTH - 0.04, 0.01, 20), red, xform(pos=(0, half - 0.02, 0), rot=(90, 0, 0)))
    bars = 6
    for i in range(bars):
        a = 2 * math.pi * i / bars
        s.add(rbox(0.018, half - 0.03, 0.03, r=0.008), steel, xform(pos=((r - 0.016) * math.cos(a), 0.0, (r - 0.016) * math.sin(a)),
                                                                    rot=(0, -math.degrees(a), 0)))
    for side in (-1, 1):
        y = side * (half - 0.01)
        s.add(cylinder(r + 0.015, 0.04, 0.012, 20), dark, xform(pos=(0, y + 0.02, 0), rot=(90, 0, 0)))
        s.add(cylinder(r * 0.45, 0.05, 0.01, 14), red, xform(pos=(0, y + side * 0.03 + 0.025, 0), rot=(90, 0, 0)))
        for i in range(4):
            a = math.pi / 4 + i * math.pi / 2
            s.add(sphere(0.016, 6, 3), bolt, xform(pos=(0.11 * math.cos(a), y + side * 0.022, 0.11 * math.sin(a)), scale=(1.0, 0.6, 1.0)))
    s.add(cylinder(0.03, 2 * DRUM_AXLE, 0.006, 10), steel, xform(pos=(0, DRUM_AXLE, 0), rot=(90, 0, 0)))  # the axle, end to end
    return s, pal, {"height": r + 0.015}


# --- the boss: Ferrugao (D14: rabugento, not evil) ---------------------------------------------------------------------

FERRUGAO_FACE = (0.05, -0.98, 1.22)


def exhaust_hat(s, pipe_part, clamp, soot, transform, k=1.0, puffs=0, smoke=None):
    """The boss's hat: a muffler worn as a crown with a crooked exhaust pipe rising out of it like a chimney, its mouth
    black with soot; it puffs when the boss fumes."""
    s.add(lathe([(0.17 * k, 0.0), (0.205 * k, 0.04 * k), (0.21 * k, 0.21 * k), (0.175 * k, 0.26 * k), (0.07 * k, 0.28 * k), (0.0, 0.28 * k)], 14),
          pipe_part, transform)
    for z in (0.07, 0.19):
        s.add(torus(0.212 * k, 0.017 * k, 12, 4), clamp, g.chain(xform(pos=(0, 0, z * k)), transform))
    pts = [(0.02 * k, 0.0, 0.2 * k), (0.02 * k, 0.0, 0.5 * k), (0.05 * k, 0.0, 0.62 * k), (0.13 * k, -0.02 * k, 0.7 * k), (0.23 * k, -0.03 * k, 0.72 * k)]
    s.add(tube(pts, 0.065 * k, 12), pipe_part, transform)
    s.add(torus(0.068 * k, 0.014 * k, 12, 4), clamp, g.chain(xform(pos=(0.02 * k, 0, 0.42 * k)), transform))
    mouth = g.chain(facing((1.0, -0.1, 0.15), pos=pts[-1]), transform)
    s.add(lathe([(0.06 * k, -0.02 * k), (0.085 * k, 0.04 * k), (0.075 * k, 0.05 * k), (0.052 * k, 0.025 * k)], 12, cap_bottom=False, cap_top=False),
          pipe_part, mouth)
    s.add(lathe([(0.056 * k, 0.026 * k), (0.0, 0.012 * k)], 12, cap_bottom=False), soot, mouth)
    for i in range(puffs):
        s.add(blob((0.08 + 0.03 * i) * k, 330 + i, 0.25, 1), smoke,
              g.chain(xform(pos=(0.3 * k + 0.1 * i * k, -0.04 * k, 0.8 * k + 0.15 * i * k)), transform))


def ferrugao(mood):
    """The Ferro-velho's boss from the Montao's skeleton (same body, arms and face rig, same three moods): a heap of rusty
    scrap with a bent car door sticking out of its back like a fin, hubcaps on its shoulders, springs boinging out of its
    head, a heavy iron brow, scrap stuck all over it, and a muffler with a crooked exhaust pipe as its hat, smoking when it
    fumes and fallen off when it is beaten."""
    pal = f.Palette()
    body = pal.add("paper.ferrugao", "#67504A")
    dark = pal.add("paper.ferrugaodark", "#45332F")
    c = scrap_pal(pal)
    flakes = pal.add("paper.rustdark", "#7A3B22")
    door = pal.add("metal.cardoor", "#5E8296")
    hat_c = pal.add("metal.exhaust", "#E0682E")
    hat_d = pal.add("metal.exhaustdark", "#8E4226")
    smoke = pal.add("paper.smoke", "#8F8C99")
    j = f.junk_pal(pal)
    s = Shape()
    low = ((0, 0, 0.57), (1.4, 1.0, 0.95))
    head = ((0.05, 0.05, 1.25), (0.62, 0.59, 0.56))
    s.add(blob(1.0, 71, 0.13, 3, waves=9, scale=low[1], flat_bottom=-0.6), body, xform(pos=low[0]))
    s.add(blob(0.62, 72, 0.14, 3, waves=9, scale=(1.0, 0.95, 0.9)), body, xform(pos=head[0]))
    # Rust flakes spilt round its foot, rust patches and big bolts on its sides.
    s.add(blob(1.0, 73, 0.1, 2, scale=(1.7, 1.2, 0.1)), flakes, xform(pos=(0, 0, 0.03)))

    def on_body(d, lift=0.98):
        d = g.vnorm(d)
        return (low[0][0] + d[0] * low[1][0] * lift, low[0][1] + d[1] * low[1][1] * lift, low[0][2] + d[2] * low[1][2] * lift), d

    for i, d in enumerate(((-0.8, -0.5, 0.1), (0.85, -0.45, 0.2), (0.3, 0.9, 0.4), (-0.55, 0.4, 0.75), (0.95, 0.2, -0.05),
                           (-0.35, -0.85, -0.1), (0.45, -0.8, -0.15), (-0.95, 0.1, 0.3))):
        p, n = on_body(d, 0.97)
        s.add(blob(0.2 + 0.03 * (i % 3), 340 + i, 0.25, 1, scale=(1.3, 1.0, 0.18)), c["rust_l"] if i % 2 == 0 else c["rust"], facing(n, pos=p, spin=37 * i))
    for i, d in enumerate(((-0.95, -0.25, 0.05), (0.7, -0.6, -0.1), (-0.3, -0.7, -0.35), (1.0, -0.05, 0.35))):
        p, n = on_body(d, 0.99)
        hex_bolt(s, c["steel_d"], facing(n, pos=p, spin=15 * i), 0.06)
    scrap_scatter(s, c, j, 11, [low, head], 11, size=1.1,
                  avoid=lambda d: (d[1] < -0.3 and abs(d[0]) < 0.7 and d[2] > 0.15) or d[2] > 0.9 or (d[0] < -0.4 and d[1] > 0.0 and d[2] > 0.45))
    # The bent car door stuck in its back on the left, leaning out like a fin: its paint, the window's dark hole, a handle.
    bend = lambda v: (v[0], v[1] + 0.09 * (v[0] / 0.34) ** 2, v[2])  # noqa: E731
    door_at = xform(pos=(-0.98, 0.3, 1.42), rot=(0, -30, -28), scale=1.3)
    s.add(rbox(0.34, 0.028, 0.3, r=0.02, inner=2, bend=bend), door, door_at)
    s.add(rbox(0.25, 0.034, 0.1, r=0.015, inner=2, bend=bend), c["inner"], g.chain(xform(pos=(0.02, 0, 0.15)), door_at))
    s.add(chamfer_box(0.06, 0.014, 0.014, 0.005), c["chrome"], g.chain(xform(pos=(0.2, -0.04, -0.02)), door_at))
    s.add(blob(0.09, 350, 0.25, 1, scale=(1.4, 0.3, 1.0)), c["rust"], g.chain(xform(pos=(-0.2, -0.022, -0.18)), door_at))
    # Hubcaps on its shoulders.
    dull = dict(c, chrome=c["steel"], logo=c["rust"])
    for side in (-1.0, 1.0):
        p, n = on_body((side * 0.8, -0.35, 0.5), 0.95)
        hubcap(s, dull, facing(n, pos=p, spin=20 * side), 1.9, detail=False)
    # Springs boinging out of its head.
    for (pos, d, h) in (((0.45, -0.1, 1.55), (0.7, -0.2, 0.7), 0.42), ((0.25, 0.3, 1.68), (0.35, 0.3, 0.9), 0.36),
                        ((-0.5, 0.05, 1.52), (-0.75, -0.1, 0.65), 0.36)):
        spring(s, c["chrome"], facing(d, pos=pos), radius=0.075, wire=0.016, height=h, turns=3.5, per_turn=6)
    # Arms: rusty pipes with hose clamps, ending in lumpy fists with nuts for knuckles.
    hands = {"angry": [(-1.55, -0.45, 1.55), (1.6, -0.5, 1.45)],
             "worried": [(-0.72, -0.35, 1.85), (0.78, -0.3, 1.8)],
             "defeated": [(-1.7, -0.5, 0.12), (1.75, -0.45, 0.12)]}[mood]
    for side, hand in zip((-1.0, 1.0), hands):
        shoulder = (side * 1.15, -0.15, 0.85)
        elbow = (side * 1.55, -0.35, (shoulder[2] + hand[2]) / 2 + (0.2 if mood == "angry" else 0.0))
        s.add(tube([shoulder, elbow, hand], 0.17, 10, radius_end=0.14), dark)
        arm = g.vnorm(g.vsub(elbow, hand))
        wrist = g.vadd(hand, g.vmul(arm, 0.24))
        s.add(torus(0.155, 0.03, 12, 4), c["steel"], facing(arm, pos=wrist))
        s.add(torus(0.17, 0.03, 12, 4), c["steel"], facing(g.vnorm(g.vsub(elbow, shoulder)), pos=g.vadd(shoulder, g.vmul(g.vnorm(g.vsub(elbow, shoulder)), 0.25))))
        s.add(blob(0.27, 40 + int(side), 0.1, 2, scale=(1.1, 0.85, 1.0)), body, xform(pos=hand))
        s.add(blob(0.11, 50 + int(side), 0.1, 2), body, xform(pos=(hand[0] - side * 0.22, hand[1] - 0.12, hand[2] + 0.12)))
        for i in range(3):  # nuts for knuckles, on the front of the fist
            kx = hand[0] - side * 0.06 + side * (i - 1) * 0.1
            hex_bolt(s, c["steel_d"], facing((0.0, -1.0, 0.25), pos=(kx, hand[1] - 0.22, hand[2] + 0.06 - 0.02 * abs(i - 1)), spin=10 * i), 0.045)
    f.add_face(s, pal, center=FERRUGAO_FACE, spacing=0.3, eye=0.24, mood=mood, brow_part=dark,
               mouth=(-0.5, 0.46, 0.22), look={"angry": (0, -0.3), "worried": (0.2, 0.4), "defeated": (0, -0.6)}[mood],
               lid_part=body)
    # The heavy iron brow over add_face's: a thick bar over each eye with a rivet, tilted with the mood.
    eye = 0.24
    tilt = {"angry": -24.0, "worried": 22.0, "defeated": 10.0}[mood]
    lift = {"angry": 0.88, "worried": 1.32, "defeated": 1.1}[mood]
    cx, cy, cz = FERRUGAO_FACE
    for side in (-1.0, 1.0):
        brow = xform(pos=(cx + side * 0.3, cy - eye * 0.42, cz + eye * lift + 0.015), rot=(0, tilt * side, 0))
        s.add(rbox(eye * 1.1, eye * 0.3, eye * 0.3, r=eye * 0.1), c["steel_d"], brow)
        s.add(sphere(0.02, 8, 4), c["chrome"], g.chain(xform(pos=(side * eye * 0.55, -eye * 0.3, eye * 0.05), scale=(1.0, 0.6, 1.0)), brow))
    hat = {"angry": xform(pos=(-0.06, 0.04, 1.72), rot=(0, -8, 0)),
           "worried": xform(pos=(0.05, 0.06, 1.68), rot=(-10, 18, 0)),
           "defeated": xform(pos=(1.55, -0.75, 0.2), rot=(0, 95, 25))}[mood]
    exhaust_hat(s, hat_c, hat_d, c["inner"], hat, 1.0, puffs={"angry": 3, "worried": 1, "defeated": 0}[mood], smoke=smoke)
    return s, pal, {"height": {"angry": 2.75, "worried": 2.55, "defeated": 1.95}[mood]}


def garden_pal(pal):
    return {
        "leaf": pal.add("paper.leaf", "#4FA35A"),
        "leaf_d": pal.add("paper.leafdark", "#3C8A4F"),
        "leaf_l": pal.add("paper.leaflight", "#7CC067"),
        "clover": pal.add("paper.clover", "#5DB25E"),
        "petal": pal.add("paper.sunpetal", "#FFC83A"),
        "petal_d": pal.add("paper.sunpetaldark", "#F2A12E"),
        "seed": pal.add("paper.sunseed", "#5E3B22"),
        "earth": pal.add("paper.earth", "#5A4234"),
    }


def sunflower(s, c, base, top, face_dir, size=1.0, leaves=1, double=False):
    """A sunflower: a stem from base to top with leaves, its head turned to face_dir: a ring of yellow petals (two when
    double) round a dark dome of seeds."""
    k = size
    mid = ((base[0] + top[0]) / 2 + 0.02 * k, (base[1] + top[1]) / 2, (base[2] + top[2]) / 2)
    s.add(tube([base, mid, top], 0.014 * k, 5, radius_end=0.011 * k), c["leaf_d"])
    for i in range(leaves):
        t = 0.4 + 0.2 * i
        p = (base[0] + (top[0] - base[0]) * t, base[1] + (top[1] - base[1]) * t, base[2] + (top[2] - base[2]) * t)
        side = 1.0 if i % 2 == 0 else -1.0
        pts = [p, (p[0] + side * 0.06 * k, p[1] - 0.02 * k, p[2] + 0.02 * k), (p[0] + side * 0.12 * k, p[1] - 0.03 * k, p[2] + 0.0)]
        s.add(b.blade(pts, [0.012 * k, 0.035 * k, 0.008 * k], 0.005 * k, 0.008 * k), c["leaf"])
    head = facing(face_dir, pos=top)
    s.add(star_disc(12, 0.085 * k, 0.045 * k, 0.008 * k, cup=0.012 * k), c["petal"], head)
    if double:
        s.add(star_disc(12, 0.07 * k, 0.04 * k, 0.008 * k, cup=0.01 * k), c["petal_d"], g.chain(xform(rot=(0, 0, 15), pos=(0, 0, -0.006 * k)), head))
    s.add(lathe([(0.042 * k, 0.0), (0.038 * k, 0.014 * k), (0.0, 0.022 * k)], 10), c["seed"], g.chain(xform(pos=(0, 0, 0.006 * k)), head))


def clover(s, c, transform, size=1.0, seed=0):
    """A sprig of clover: three heart-shaped leaflets on a short stem."""
    k = size
    h = (0.05 + 0.02 * (seed % 3)) * k
    s.add(tube([(0.0, 0.0, 0.0), (0.005 * k, 0.0, h)], 0.006 * k, 3), c["leaf_d"], transform)
    for i in range(3):
        a = math.radians(90 + 120 * i + 17 * seed)
        s.add(sphere(1.0, 5, 2), c["clover"], g.chain(xform(scale=(0.026 * k, 0.02 * k, 0.005 * k), rot=(0, 0, math.degrees(a)),
                                                            pos=(0.005 * k + 0.022 * k * math.cos(a), 0.022 * k * math.sin(a), h)), transform))


def ferrugao_bed():
    """The boss in the finished garden (D14): a third of its size, a little rusty heap turned into a planter, soil on its
    back with sunflowers growing out of it, clover over it, a gear and a hubcap still showing, painted sheets round its
    back, the exhaust hat worn crooked with a sunflower in its pipe and a face content against its will; it faces the
    camera (-y)."""
    pal = f.Palette()
    body = pal.add("paper.ferrugao", "#7A5E54")
    dark = pal.add("paper.ferrugaodark", "#45332F")
    c = scrap_pal(pal)
    gc = garden_pal(pal)
    hat_c = pal.add("metal.exhaust", "#E0682E")
    hat_d = pal.add("metal.exhaustdark", "#8E4226")
    paints = (pal.add("metal.paintteal", "#3FB3A8"), pal.add("metal.paintyellow", "#F2C23D"), pal.add("metal.paintred", "#E0574A"))
    s = Shape()
    k = 0.45
    s.add(blob(1.0 * k, 81, 0.12, 2, scale=(1.4, 1.05, 0.8), flat_bottom=-0.55), body, xform(pos=(0, 0, 0.46 * k)))
    s.add(blob(0.62 * k, 82, 0.13, 2, scale=(1.0, 0.95, 0.85)), body, xform(pos=(0.05 * k, 0.1 * k, 1.05 * k)))
    s.add(lathe([(1.5 * k, 0.0), (1.45 * k, 0.05), (1.2 * k, 0.07), (0.0, 0.07)], 20, scale_xy=(1.0, 0.8)), gc["earth"])
    # Painted sheets of corrugated metal stood round its back, like a planter's wall.
    for i, (x, y, rz, part) in enumerate(((-0.5, 0.22, -55, paints[0]), (-0.16, 0.42, -10, paints[1]), (0.24, 0.42, 12, paints[2]))):
        verts, faces, parts = corrugated(0.36, 0.36 - 0.04 * (i % 2), 3, 0.012, 0.01)
        s.add((verts, faces), part, xform(pos=(x, y, 0.0), rot=(-6, 0, rz)))
    # Soil on its back and the sunflowers growing out of it, turned to the sun (and the camera).
    for (x, y, z, seed) in ((-0.22, 0.16, 0.5, 1), (0.26, 0.2, 0.46, 2)):
        s.add(blob(0.13, 380 + seed, 0.15, 1, scale=(1.3, 1.0, 0.3)), gc["earth"], xform(pos=(x, y, z)))
    sunflower(s, gc, (-0.22, 0.16, 0.5), (-0.3, 0.12, 0.98), (-0.2, -1.0, 0.45), 1.0, leaves=2, double=True)
    sunflower(s, gc, (-0.18, 0.18, 0.5), (-0.05, 0.22, 0.86), (0.1, -1.0, 0.5), 0.85, leaves=1, double=True)
    sunflower(s, gc, (0.26, 0.2, 0.46), (0.36, 0.17, 0.8), (0.3, -1.0, 0.4), 0.9, leaves=2, double=True)
    for i, (x, y, z, sx, sy) in enumerate(((-0.34, -0.05, 0.42, 0.2, 0.16), (0.36, -0.02, 0.4, 0.18, 0.15), (0.0, 0.22, 0.58, 0.24, 0.16))):
        s.add(blob(1.0, 384 + i, 0.2, 1, scale=(sx, sy, 0.05)), gc["clover"], xform(pos=(x, y, z), rot=(0, (-20, 20, 0)[i], 0)))  # moss of clover
    rng = random.Random(83)
    for i in range(16):  # clover over the mound, none on the face
        a = rng.uniform(0, 2 * math.pi)
        up = rng.uniform(0.1, 0.8)
        x, y = 1.3 * k * math.cos(a) * (1.0 - 0.45 * up), 0.95 * k * math.sin(a) * (1.0 - 0.45 * up)
        if y < -0.2 * k and abs(x) < 0.6 * k:
            continue
        z = 0.46 * k + 0.68 * k * up
        clover(s, gc, xform(pos=(x, y, z), rot=(rng.uniform(-20, 20), rng.uniform(-20, 20), rng.uniform(0, 360))), 1.8, i)
    gear(s, c, xform(pos=(0.5, -0.12, 0.2), rot=(70, 0, 40)), 0.9, teeth=8, detail=False)
    hubcap(s, c, xform(pos=(-0.52, -0.1, 0.2), rot=(68, 0, -50)), 0.9, detail=False)
    for side in (-1.0, 1.0):  # two little pipe arms folded in front, a clamp on each
        a = (side * 0.42, -0.3, 0.3)
        b_ = (side * 0.2, -0.42, 0.22)
        s.add(tube([a, b_], 0.05, 8, radius_end=0.045), dark)
        s.add(blob(0.07, 90 + int(side), 0.1, 1), body, xform(pos=b_))
        s.add(torus(0.05, 0.012, 10, 4), c["steel"], facing(g.vsub(b_, a), pos=g.vadd(a, g.vmul(g.vsub(b_, a), 0.35))))
    f.add_face(s, pal, center=(0.02, -0.44, 0.58), spacing=0.14, eye=0.11, mood="defeated", brow_part=dark,
               look=(0.15, -0.2), lid_part=body)
    inner = pal.add("ink.mouth", f.INK_INNER)
    s.add(tube([(-0.09, -0.47, 0.43), (-0.02, -0.485, 0.405), (0.06, -0.48, 0.42), (0.1, -0.465, 0.45)], 0.014, 6), inner)
    hat = xform(pos=(0.1, 0.05, 0.86), rot=(-8, 18, 0))
    exhaust_hat(s, hat_c, hat_d, c["inner"], hat, 0.42)
    # A sunflower growing out of the exhaust pipe.
    mouth = hat((0.23 * 0.42, -0.03 * 0.42, 0.72 * 0.42))
    sunflower(s, gc, mouth, g.vadd(mouth, (0.05, -0.04, 0.2)), (0.3, -1.0, 0.6), 0.6, leaves=1)
    return s, pal, {"height": 1.3}


# --- the yard's lot (the slots of LotRevival.Looks) ---------------------------------------------------------------------

def lot3_slab():
    """The lot's slab without its top, its sides in oily dark earth (the game lays the top as a grid it paints)."""
    pal = f.Palette()
    side = pal.add("paper.oilearth", "#54483D")
    s = Shape()
    s.add(rbox(6.2, 7.4 + b.FIELD_BACK / 2, 0.3, r=0.12, inner=1), side, xform(pos=(0, b.FIELD_BACK / 2, -0.3)))
    return s, pal, {"height": 0.0}


def backdrop3():
    """The yard's far view (as the beach's): low rounded hills at the field's back that hide the far ground's edge, a
    range of pale hills behind, two distant stacks of crushed cars, an old gantry crane's silhouette and a shed of
    corrugated sheet with a pitched roof. Modelled clean (the game shows it murky before the cleaning), paler than the lot."""
    rng = random.Random(53)
    pal = f.Palette()
    hill = pal.add("paper.yardhill", "#8FA079")
    hill_l = pal.add("paper.yardhilllight", "#A4B48C")
    ridge = pal.add("paper.yardridge", "#8E97A8")
    ridge_l = pal.add("paper.yardridgelight", "#A6AEBC")
    cars = (pal.add("paper.carred", "#B86E5E"), pal.add("paper.carblue", "#6F8DAA"), pal.add("paper.caryellow", "#CDAE66"),
            pal.add("paper.cargreen", "#7FA28C"), pal.add("paper.carcream", "#D8CFBC"))
    glass = pal.add("paper.carglass", "#59636F")
    crane = pal.add("paper.crane", "#D3A646")
    crane_d = pal.add("paper.cranedark", "#69707A")
    shed = pal.add("paper.shed", "#93AEB9")
    roof = pal.add("paper.shedroof", "#B4675D")
    door = pal.add("paper.sheddoor", "#5F6873")
    s = Shape()
    # The far range: low rounded ridges with a paler cap.
    x = -24.0
    while x <= 24.0:
        height = rng.uniform(1.2, 2.2)
        radius = rng.uniform(3.0, 4.2)
        z = -20.0 - rng.uniform(0.0, 1.5)
        prof = [(radius, -2.5), (radius * 0.85, 0.0), (radius * 0.55, height * 0.55), (radius * 0.25, height * 0.9), (0.0, height)]
        squash = (1.0, rng.uniform(0.55, 0.75))
        spin = rng.uniform(0, 30)
        s.add(lathe(prof, 12, cap_bottom=False, scale_xy=squash), ridge, xform(pos=b.U(x, 0.0, z), rot=(0, 0, spin)))
        s.add(lathe([(radius * 0.38, height * 0.68), (radius * 0.24, height * 0.88), (0.0, height + 0.03)], 12, cap_bottom=False,
                    scale_xy=(1.03, squash[1] * 1.03)), ridge_l, xform(pos=b.U(x, 0.0, z + 0.02), rot=(0, 0, spin)))
        x += radius * rng.uniform(1.1, 1.4)

    # A stack of crushed cars: flattened blocks of faded paint, each with its dark band of windows, a little askew.
    def stack(x0, z0, n, seed):
        r = random.Random(seed)
        y = -0.2
        for i in range(n):
            h = r.uniform(0.42, 0.55)
            w = r.uniform(1.0, 1.25)
            spin = r.uniform(-8, 8)
            dx = r.uniform(-0.18, 0.18)
            at = xform(pos=b.U(x0 + dx, y + h / 2, z0), rot=(0, r.uniform(-3, 3), spin))
            s.add(chamfer_box(w, 0.55, h / 2, 0.08), cars[(i + seed) % len(cars)], at)
            s.add(chamfer_box(w * 0.55, 0.57, h * 0.22, 0.03), glass, g.chain(xform(pos=(r.uniform(-0.15, 0.15), 0, h * 0.15)), at))
            y += h * 0.96
        return y

    stack(-6.5, -16.5, 5, 1)
    stack(-4.2, -17.4, 3, 4)
    stack(5.2, -17.0, 4, 2)
    # The old gantry crane: two legs on each side, the girder, the trolley with its cab, the cable and the hook.
    cx, cz = 1.6, -21.5
    span, tall = 4.2, 5.2
    for side in (-1, 1):
        for dz in (-0.6, 0.6):
            s.add(chamfer_box(0.14, 0.14, tall / 2, 0.04), crane, xform(pos=b.U(cx + side * span / 2, tall / 2 - 0.3, cz + dz), rot=(-6 * dz, 0, 0)))
        s.add(chamfer_box(0.12, 0.7, 0.1, 0.03), crane, xform(pos=b.U(cx + side * span / 2, 1.4, cz)))
    s.add(chamfer_box(span / 2 + 0.6, 0.3, 0.22, 0.06), crane, xform(pos=b.U(cx, tall - 0.3, cz)))
    s.add(chamfer_box(0.4, 0.4, 0.32, 0.06), crane_d, xform(pos=b.U(cx - 0.8, tall - 0.75, cz - 0.2)))
    s.add(tube([b.U(cx + 0.6, tall - 0.5, cz), b.U(cx + 0.6, tall - 2.2, cz)], 0.04, 4), crane_d)
    s.add(torus(0.18, 0.05, 10, 4), crane_d, xform(pos=b.U(cx + 0.6, tall - 2.4, cz), rot=(90, 0, 0)))
    # The shed: corrugated walls, a red pitched roof, a dark door.
    sx, sz = 9.8, -15.8
    s.add(chamfer_box(1.6, 1.1, 0.75, 0.08), shed, xform(pos=b.U(sx, 0.55, sz)))
    for side in (-1, 1):
        s.add(chamfer_box(1.75, 0.66, 0.07, 0.04), roof, xform(pos=b.U(sx, 1.58, sz + side * 0.5), rot=(-side * 28, 0, 0)))
    s.add(chamfer_box(0.4, 0.04, 0.5, 0.04), door, xform(pos=b.U(sx - 0.5, 0.45, sz + 1.1)))
    # Hills in front at the field's back, a lighter one here and there.
    x = -20.0
    i = 0
    while x <= 20.0:
        r = rng.uniform(1.6, 2.3)
        part = hill_l if i % 3 == 1 else hill
        s.add(blob(r, 560 + i, 0.08, 2, flat_bottom=-0.2, scale=(1.4, 0.8, rng.uniform(0.3, 0.42))), part,
              xform(pos=b.U(x, -0.3, b.HILLS_Z - rng.uniform(-0.6, 0.6))))
        x += r * rng.uniform(1.6, 2.0)
        i += 1
    return s, pal, {"height": 5.2}


def lot3_drum():
    """A rusty oil drum standing on the yard (the stump's slot): rolling hoops, a dented lid with its bung, faded paint
    eaten by rust patches and a streak down its side."""
    pal = f.Palette()
    paint = pal.add("metal.drumpaint", "#4F7290")
    rim = pal.add("metal.drumrim", "#3E5A72")
    rust = pal.add("paper.rust", "#B05A2C")
    rust_d = pal.add("paper.rustdark", "#7A3B22")
    s = Shape()
    h = 0.66
    r = 0.24
    prof = [(r - 0.02, 0.0), (r, 0.015), (r, 0.2), (r + 0.012, 0.215), (r, 0.23), (r, 0.43), (r + 0.012, 0.445), (r, 0.46),
            (r, h - 0.01), (r - 0.012, h)]
    s.add(lathe(prof, 14), paint)
    s.add(lathe([(r - 0.012, h), (r - 0.03, h - 0.012), (0.0, h - 0.012)], 14, cap_bottom=False), rim)  # the dished lid
    s.add(cylinder(0.035, 0.02, 0.006, 8), rim, xform(pos=(0.11, 0.06, h - 0.014)))
    for i, (a, z, sc) in enumerate(((200, 0.12, 1.0), (300, 0.36, 0.8), (60, 0.55, 0.7), (250, 0.56, 0.6))):
        t = math.radians(a)
        patch = facing((math.cos(t), math.sin(t), 0.0), pos=(r * math.cos(t), r * math.sin(t), z), spin=30 * i)
        s.add(sphere(1.0, 10, 2), rust if i % 2 == 0 else rust_d, g.chain(xform(scale=(0.1 * sc, 0.075 * sc, 0.008)), patch))
    s.add(sphere(1.0, 6, 3), rust, xform(pos=(0.03, -r + 0.004, h - 0.17), scale=(0.028, 0.01, 0.14)))  # a streak from the lid
    return s, pal, {"height": h}


def lot3_post(chain_link):
    """A post of the yard's chain-link fence (the dump fence's slots): a galvanized pipe with a cap and a clamp, with a
    sagging panel of chain-link to the next post or without it."""
    pal = f.Palette()
    steel = pal.add("metal.post", "#9AA5AD")
    dark = pal.add("metal.postdark", "#6B757E")
    rust = pal.add("paper.rust", "#B05A2C")
    s = Shape()
    s.add(cylinder(0.04, 0.84, 0.008, 8), steel)
    s.add(lathe([(0.05, 0.0), (0.05, 0.03), (0.03, 0.06), (0.0, 0.065)], 8), dark, xform(pos=(0, 0, 0.83)))
    s.add(cylinder(0.046, 0.04, 0.006, 8), dark, xform(pos=(0, 0, 0.6)))
    s.add(sphere(1.0, 6, 3), rust, xform(pos=(0.0, -0.036, 0.22), scale=(0.024, 0.008, 0.07)))
    if chain_link:
        wire = pal.add("metal.wire", "#8C979F")
        span, h0, h1, sag = 1.0, 0.1, 0.78, 0.09

        def at(u, v):
            return (0.04 + span * u, 0.0, h0 + (h1 - h0) * v - sag * math.sin(math.pi * u) * (0.4 + 0.6 * v))

        s.add(tube([at(i / 6, 1.0) for i in range(7)], 0.01, 4), dark)  # the top wire, sagging
        for i in range(-2, 7):  # the diamonds: wires both ways across the panel, cut at its edges
            for sign in (1, -1):
                u0 = i / 6 + (0.0 if sign > 0 else 0.05)
                pts = []
                for t in range(3):
                    v = t / 2
                    u = u0 + sign * 0.28 * v
                    if 0.0 <= u <= 1.0:
                        pts.append(at(u, v))
                if len(pts) >= 2:
                    s.add(tube(pts, 0.006, 3), wire)
    return s, pal, {"height": 0.9}


def yard_tree(tall):
    """A tree of the garden (the trees' slots): the round one an ipe in purple-pink flower, the tall one a slim green
    poplar; a twisting trunk with a root and a branch, crowns in leafy lumps."""
    pal = f.Palette()
    trunk = pal.add("wood.trunkyard", "#7A5A44")
    s = Shape()
    top = 1.05 if tall else 0.85
    s.add(lathe([(0.12, 0.0), (0.09, 0.1), (0.075, top * 0.92), (0.0, top)], 8), trunk)
    s.add(tube([(0.0, 0.0, 0.07), (0.19, 0.06, 0.01)], 0.04, 6, radius_end=0.018), trunk)
    s.add(tube([(0.0, 0.0, top * 0.6), (-0.18, -0.04, top * 0.9), (-0.26, -0.05, top * 1.05)], 0.035, 6, radius_end=0.016), trunk)
    if tall:
        leaf = pal.add("paper.poplar", "#4E9E5A")
        leaf_d = pal.add("paper.poplardark", "#3A8350")
        leaf_l = pal.add("paper.poplarlight", "#86C46C")
        crowns = ((0.0, 0.0, 1.3, 0.38, (1.0, 1.0, 1.35), leaf, 2), (0.02, 0.03, 1.85, 0.3, (1.0, 1.0, 1.45), leaf_d, 2),
                  (-0.2, -0.05, 1.05, 0.22, (1.0, 1.0, 1.2), leaf_d, 1), (0.2, -0.08, 1.15, 0.2, (1.0, 1.0, 1.3), leaf_l, 1),
                  (0.0, -0.06, 2.28, 0.16, (1.0, 1.0, 1.4), leaf_l, 1))
        height = 2.55
    else:
        leaf = pal.add("paper.ipe", "#B566C6")
        leaf_d = pal.add("paper.ipedark", "#93489F")
        leaf_l = pal.add("paper.ipelight", "#D99AE0")
        crowns = ((0.0, 0.02, 1.25, 0.5, (1.15, 1.0, 0.85), leaf, 2), (-0.36, 0.08, 1.0, 0.38, (1.0, 1.0, 0.85), leaf_d, 2),
                  (0.38, -0.1, 1.02, 0.36, (1.0, 1.0, 0.85), leaf_d, 1), (0.05, 0.3, 1.0, 0.32, (1.0, 1.0, 0.9), leaf_d, 1),
                  (0.12, -0.1, 1.55, 0.27, (1.0, 1.0, 0.85), leaf_l, 1))
        height = 1.85
    for i, (dx, dy, dz, r, sc, part, sub) in enumerate(crowns):
        s.add(blob(r, (40 if tall else 20) + i, 0.18, sub, waves=8, scale=sc), part, xform(pos=(dx, dy, dz)))
    return s, pal, {"height": height}


def yard_sunflowers():
    """A clump of sunflowers (the bushes' slot): three of them of different heights turned to the camera, kept low enough
    never to hide a Bibopzi, a tuft of leaves at their foot."""
    pal = f.Palette()
    c = garden_pal(pal)
    s = Shape()
    s.add(b.blade([(-0.02, 0.0, 0.02), (-0.1, -0.06, 0.06), (-0.18, -0.08, 0.03)], [0.015, 0.045, 0.01], 0.005, 0.008), c["leaf"])
    sunflower(s, c, (-0.08, 0.04, 0.02), (-0.14, 0.0, 0.5), (-0.25, -1.0, 0.4), 1.15, leaves=1)
    sunflower(s, c, (0.04, 0.06, 0.02), (0.06, 0.08, 0.42), (0.1, -1.0, 0.45), 1.0, leaves=1)
    sunflower(s, c, (0.07, -0.02, 0.02), (0.17, -0.06, 0.3), (0.35, -1.0, 0.5), 0.9, leaves=1)
    return s, pal, {"height": 0.55}


def yard_tire_planter():
    """An old tyre painted bright, lying on the grass with soil and flowers in it (the bushes' slot)."""
    pal = f.Palette()
    paint = pal.add("plastic.tirepaint", "#3FB8B0")
    dots = pal.add("plastic.tirepaintdots", "#F7E36A")
    c = garden_pal(pal)
    flowers = (pal.add("paper.petal1", "#FF7A8A"), pal.add("paper.petal4", "#B58AE6"), pal.add("paper.petal3", "#F7F3EA"))
    heart = pal.add("paper.petalheart", "#F2A33D")
    s = Shape()
    s.add(torus(0.2, 0.085, 14, 6), paint, xform(pos=(0, 0, 0.075), scale=(1.0, 1.0, 0.88)))
    for i in range(4):  # painted dots round its top
        a = 2 * math.pi * i / 4 + 0.3
        s.add(sphere(1.0, 6, 2), dots, xform(pos=(0.2 * math.cos(a), 0.2 * math.sin(a), 0.148), scale=(0.022, 0.022, 0.006)))
    s.add(lathe([(0.17, 0.0), (0.0, 0.03)], 12, cap_bottom=False), c["earth"], xform(pos=(0, 0, 0.1)))
    for i, (x, y, h) in enumerate(((-0.06, 0.02, 0.24), (0.06, 0.05, 0.2), (0.0, -0.07, 0.18), (0.08, -0.04, 0.27))):
        s.add(tube([(x, y, 0.12), (x, y, h)], 0.009, 4), c["leaf_d"])
        s.add(star_disc(5, 0.045, 0.02, 0.008, cup=0.01), flowers[i % 3], xform(pos=(x, y, h), rot=(-25, 0, 20 * i)))
        s.add(sphere(0.016, 6, 2), heart, xform(pos=(x, y - 0.004, h + 0.012)))
    s.add(b.blade([(-0.02, 0.02, 0.12), (-0.08, 0.06, 0.17), (-0.14, 0.07, 0.15)], [0.012, 0.035, 0.01], 0.005, 0.008), c["leaf"])
    return s, pal, {"height": 0.3}


def yard_clover():
    """A tuft of clover (the tufts' slot; drawn without ink or shadow)."""
    pal = f.Palette()
    c = garden_pal(pal)
    s = Shape()
    clover(s, c, xform(), 1.6, 0)
    clover(s, c, xform(pos=(0.06, 0.03, 0.0), rot=(0, 0, 70)), 1.3, 1)
    return s, pal, {"height": 0.12}


def yard_flowers(variant):
    """A patch of zinnias on stems (the flowers' slot; drawn without ink or shadow), warm or cool."""
    pal = f.Palette()
    c = garden_pal(pal)
    if variant == 0:
        colours = (pal.add("paper.zinniared", "#F2594A"), pal.add("paper.zinniaorange", "#FF9A3C"))
    else:
        colours = (pal.add("paper.zinniablue", "#6E8EE8"), pal.add("paper.zinniaviolet", "#B07BE0"))
    heart = pal.add("paper.zinniaheart", "#FFD45A")
    s = Shape()
    spots = ((0.0, 0.0, 0.2), (0.1, 0.06, 0.15), (-0.09, 0.05, 0.17), (0.04, -0.09, 0.13))
    for i, (x, y, h) in enumerate(spots):
        s.add(tube([(x, y, 0.0), (x + 0.01, y, h)], 0.01, 4), c["leaf_d"])
        s.add(star_disc(7, 0.04, 0.026, 0.008, cup=0.008), colours[i % 2], xform(pos=(x + 0.01, y, h), rot=(-20, 0, 25 * i)))
        s.add(sphere(0.013, 6, 3), heart, xform(pos=(x + 0.01, y - 0.003, h + 0.012)))
    s.add(blob(0.08, 394 + variant, 0.15, 1, scale=(1.4, 1.0, 0.5)), c["leaf"], xform(pos=(0.0, 0.0, 0.02)))
    return s, pal, {"height": 0.22}


def yard_pond():
    """The pond where the boss stood (the pond's slot, the same footprint as park_pond): water rimmed with old bricks on
    a bed of mortar, light on it, lily pads (one in flower) and cattails at the back."""
    pal = f.Palette()
    c = garden_pal(pal)
    mortar = pal.add("paper.mortar", "#B9AE9C")
    bricks = (pal.add("paper.brick", "#B85E45"), pal.add("paper.brickdark", "#994A38"), pal.add("paper.bricklight", "#C9745A"))
    water = pal.add("glow.water", b.WATER)
    water_l = pal.add("glow.waterlight", b.WATER_LIGHT)
    lily = pal.add("paper.lilyflower", "#FF9AB0")
    cattail = pal.add("wood.cattail", "#7A5232")
    s = Shape()
    sx, sy = 1.3, 0.85
    s.add(lathe([(1.36, 0.0), (1.38, 0.05), (1.32, 0.09), (1.14, 0.09), (1.12, 0.03)], 24, cap_bottom=False, scale_xy=(sx, sy)), mortar)
    s.add(lathe([(1.15, 0.0), (1.15, 0.07), (0.0, 0.07)], 24, scale_xy=(sx, sy)), water)
    for (px, py, r) in ((-0.35, 0.2, 0.22), (0.45, -0.25, 0.16)):
        s.add(lathe([(r, 0.0), (0.0, 0.004)], 14, cap_bottom=False, scale_xy=(1.8, 0.5)), water_l, xform(pos=(px, py, 0.07)))
    rng = random.Random(95)
    n = 20
    for i in range(n):  # the bricks laid round the rim, each a little askew
        a = 2 * math.pi * (i + 0.5) / n
        x, y = 1.27 * sx * math.cos(a), 1.27 * sy * math.sin(a)
        tangent = math.degrees(math.atan2(sy * math.cos(a), -sx * math.sin(a)))
        s.add(chamfer_box(0.15, 0.075, 0.05, 0.015), bricks[rng.randrange(3)],
              xform(pos=(x, y, 0.1 + rng.uniform(-0.01, 0.015)), rot=(rng.uniform(-4, 4), rng.uniform(-4, 4), tangent + rng.uniform(-6, 6))))
    for (px, py, flower) in ((-0.5, -0.3, True), (0.6, 0.3, False)):
        s.add(cylinder(0.2, 0.02, 0.005, 12), c["leaf_d"], xform(pos=(px, py, 0.07)))
        s.add(chamfer_box(0.09, 0.012, 0.012, 0.004), water, xform(pos=(px + 0.1, py - 0.02, 0.08), rot=(0, 0, -20)))  # the pad's notch
        if flower:
            s.add(star_disc(6, 0.06, 0.03, 0.01, cup=0.03), lily, xform(pos=(px + 0.03, py + 0.04, 0.09)))
            s.add(sphere(0.018, 6, 3), c["petal"], xform(pos=(px + 0.03, py + 0.04, 0.11)))
    for (px, py) in ((1.45, 0.55), (-1.5, 0.5)):  # cattails at the back
        for jj in range(3):
            h = 0.45 + 0.1 * jj
            x, y = px + 0.06 * jj, py + 0.03 * (jj % 2)
            s.add(tube([(x, y, 0.05), (x + 0.03, y, h)], 0.012, 4), c["leaf"])
            s.add(tube([(x + 0.03, y, h - 0.04), (x + 0.03, y, h + 0.1)], 0.026, 6), cattail)
    return s, pal, {"height": 0.7}


def yard_bench():
    """A bench made of scrap (the bench's slot): two iron frames bent from pipe, wooden slats each painted a different
    bright colour, bolts at the ends; it faces the camera."""
    pal = f.Palette()
    iron = pal.add("metal.benchiron", "#3E4A5A")
    bolt = pal.add("metal.rivet", "#C9D3DA")
    paints = (pal.add("wood.slatred", "#E0574A"), pal.add("wood.slatyellow", "#F2C23D"), pal.add("wood.slatteal", "#3FB3A8"),
              pal.add("wood.slatblue", "#4F86C6"))
    s = Shape()
    for x in (-0.45, 0.45):
        s.add(tube([(x, -0.2, 0.0), (x, -0.18, 0.36), (x, 0.12, 0.36), (x, 0.16, 0.0)], 0.02, 6), iron)  # the legs and seat rail
        s.add(tube([(x, 0.1, 0.36), (x, 0.17, 0.72)], 0.02, 6), iron)  # the back's upright
        s.add(tube([(x, -0.17, 0.36), (x * 1.06, -0.17, 0.5), (x * 1.06, 0.06, 0.52)], 0.016, 6), iron)  # the armrest's loop
    for i, y in enumerate((-0.13, -0.01, 0.11)):
        s.add(rbox(0.54, 0.05, 0.018, r=0.01), paints[i], xform(pos=(0, y, 0.39)))
    for i, z in enumerate((0.55, 0.68)):
        s.add(rbox(0.54, 0.016, 0.05, r=0.01), paints[3 - i], xform(pos=(0, 0.13 + 0.04 * (z - 0.55) / 0.13, z), rot=(-14, 0, 0)))
    for x in (-0.45, 0.45):
        for y in (-0.13, 0.11):
            s.add(sphere(0.012, 6, 3), bolt, xform(pos=(x, y, 0.41)))
    return s, pal, {"height": 0.75}


def yard_windmill():
    """A little wind spinner of painted sheet metal on a pole (the lamp's slot): a star of bright blades on a hub facing
    the camera, a tail vane behind, a painted pole on a base plate."""
    pal = f.Palette()
    pole = pal.add("metal.polewhite", "#E8EEF2")
    band = pal.add("metal.poleband", "#E0574A")
    hub = pal.add("metal.hub", "#3E4A5A")
    blades = (pal.add("metal.bladered", "#E0574A"), pal.add("metal.bladeyellow", "#F2C23D"), pal.add("metal.bladeteal", "#3FB3A8"))
    s = Shape()
    s.add(cylinder(0.08, 0.03, 0.01, 10), hub)
    s.add(cylinder(0.025, 1.55, 0.008, 8), pole)
    s.add(cylinder(0.028, 0.08, 0.006, 8), band, xform(pos=(0, 0, 0.5)))
    z = 1.58
    s.add(chamfer_box(0.035, 0.09, 0.035, 0.01), hub, xform(pos=(0, 0.0, z)))
    face = xform(rot=(90, 0, 0), pos=(0, -0.1, z))  # the blades in the x-z plane, facing -y
    s.add(sphere(0.035, 8, 4), hub, g.chain(xform(pos=(0, 0, 0.03), scale=(1.0, 1.0, 0.8)), face))
    for i in range(6):
        a = 60.0 * i
        tip = (0.26 * math.cos(math.radians(a)), 0.26 * math.sin(math.radians(a)), 0.0)
        mid = (0.15 * math.cos(math.radians(a + 6)), 0.15 * math.sin(math.radians(a + 6)), 0.0)
        s.add(b.blade([(0.0, 0.0, 0.0), mid, tip], [0.02, 0.06, 0.035], 0.005, 0.008), blades[i % 3],
              g.chain(xform(pos=(0, 0, 0.012)), face))
    s.add(tube([(0, 0.05, z), (0, 0.3, z)], 0.01, 5), hub)
    # The tail vane: a blade along the tail stood on its edge (turned about y).
    s.add(b.blade([(0, 0.2, 0), (0, 0.27, 0), (0, 0.34, 0)], [0.02, 0.07, 0.05], 0.004, 0.006), blades[1], xform(rot=(0, 90, 0), pos=(0, 0, z)))
    return s, pal, {"height": 1.9}


def yard_fence():
    """A bay of the garden's fence of painted corrugated sheet (the painted fence's slot): a post with a cap and three
    panels of bright colours, of different heights, to the next post."""
    pal = f.Palette()
    post = pal.add("metal.fencepost", "#3E4A5A")
    paints = (pal.add("metal.paintred", "#E0574A"), pal.add("metal.paintyellow", "#F2C23D"), pal.add("metal.paintteal", "#3FB3A8"))
    s = Shape()
    s.add(chamfer_box(0.045, 0.045, 0.36, 0.012), post, xform(pos=(0, 0, 0.36)))
    s.add(sphere(0.055, 8, 3), post, xform(pos=(0, 0, 0.74)))
    x = 0.05
    for i, (w, h) in enumerate(((0.33, 0.62), (0.33, 0.7), (0.32, 0.58))):
        verts, faces, parts = corrugated(w, h, 3, 0.02, 0.008)
        s.add((verts, faces), paints[i], xform(pos=(x, 0.01 * (i % 2), 0.04)))
        x += w - 0.005
    return s, pal, {"height": 0.8}


def yard_plate():
    """A round manhole cover laid in the grass as a stepping stone (the path stones' slot; no ink)."""
    pal = f.Palette()
    iron = pal.add("metal.manhole", "#6F7A84")
    ring = pal.add("metal.manholering", "#56616B")
    s = Shape()
    s.add(lathe([(0.21, 0.0), (0.21, 0.012), (0.195, 0.022)], 14, cap_bottom=False), iron)
    s.add(lathe([(0.15, 0.024), (0.09, 0.024)], 14, cap_bottom=False, cap_top=False), ring)
    return s, pal, {"height": 0.03}


def yard_dragonfly(variant):
    """A dragonfly's wings for an area's party (the butterflies' slot): a long forewing and a broader hindwing, glassy with
    a dark rim and a spot near the tip, hinged at the body (the origin) and reaching out along +x; the game draws it twice,
    mirrored, flapping (no ink or shadow). It carries the slim body along y, its big eyes towards -y."""
    pal = f.Palette()
    glass = pal.add("paper.dragonwing", ("#D6EEF4", "#F2E6D2")[variant])
    rim = pal.add("paper.dragonrim", "#3A3F4A")
    body = pal.add("paper.dragonbody%d" % variant, ("#2F9C9A", "#D9473B")[variant])
    eyes = pal.add("paper.dragoneye%d" % variant, ("#3FB8E0", "#F2A12E")[variant])
    s = Shape()
    for (cx, cy, rx, ry, rz) in ((0.1, -0.012, 0.1, 0.02, 4), (0.09, 0.022, 0.09, 0.026, -6)):
        s.add(sphere(1.0, 10, 3), rim, xform(pos=(cx, cy, 0.0), rot=(0, 0, rz), scale=(rx + 0.006, ry + 0.005, 0.003)))
        s.add(sphere(1.0, 10, 3), glass, xform(pos=(cx, cy, 0.002), rot=(0, 0, rz), scale=(rx, ry, 0.004)))
        s.add(sphere(1.0, 4, 2), rim, xform(pos=(cx + rx * 0.78, cy + math.radians(rz) * rx * 0.78, 0.005), scale=(0.012, 0.005, 0.002)))
    s.add(sphere(1.0, 6, 4), body, xform(pos=(0.0, 0.0, 0.0), scale=(0.016, 0.03, 0.016)))
    for side in (-1, 1):
        s.add(sphere(0.016, 6, 4), eyes, xform(pos=(side * 0.012, -0.04, 0.004)))
    s.add(tube([(0.0, 0.02, 0.0), (0.0, 0.09, 0.002), (0.0, 0.16, 0.004), (0.0, 0.21, 0.008)], 0.008, 5, radius_end=0.005), body)
    return s, pal, {"height": 0.02}


# --- the tantrum: debris rolling towards the camera --------------------------------------------------------------------

def tyre_casing(ro, ri, w, c, grooves=()):
    """A tyre's casing section, counter-clockwise (radius, z): the tread flat at ro with optional grooves (z, depth), the
    shoulders rounded, the sidewalls down to the bead at ri."""
    pts = [(ri, -w * 0.8), (ro * 0.86, -w), (ro - c, -w * 0.96), (ro, -w + c)]
    for z, depth in grooves:
        pts += [(ro, z - 0.014), (ro - depth, z - 0.008), (ro - depth, z + 0.008), (ro, z + 0.014)]
    pts += [(ro, w - c), (ro - c, w * 0.96), (ro * 0.86, w), (ri, w * 0.8)]
    return pts


def rubble_tire():
    """A big tyre rolling on its tread: the casing with chunky staggered lugs, a dark bore; axle along x at the origin."""
    pal = f.Palette()
    rubber = pal.add("plastic.rubber", "#2C2A33")
    lug = pal.add("plastic.rubberlug", "#3A3842")
    letters = pal.add("plastic.sidewall", "#C9C2B5")
    s = Shape()
    ro, ri, w = 0.37, 0.2, 0.15
    axis = xform(rot=(0, 90, 0))
    s.add(ring_section(tyre_casing(ro, ri, w, 0.05), 24), rubber, axis)
    n = 14
    for i in range(n):
        a = 2 * math.pi * i / n
        for row in (-1, 1):
            if (i + (row > 0)) % 2:
                continue
            p = (ro * math.cos(a + row * 0.06), ro * math.sin(a + row * 0.06), row * w * 0.45)
            s.add(chamfer_box(0.03, 0.065, 0.05, 0.012), lug,
                  g.chain(xform(rot=(row * 22, 0, math.degrees(a))), xform(pos=p), axis))
    for side in (-1, 1):  # a pale band of lettering round each sidewall
        s.add(lathe([(0.3, 0.0), (0.26, 0.0)], 24, cap_bottom=False, cap_top=False), letters,
              g.chain(xform(pos=(0, 0, side * (w * 0.93 + 0.002)), rot=(0 if side > 0 else 180, 0, 0)), axis))
    return s, pal, {"height": RUBBLE_RADIUS["rubble_tire"]}


def rubble_barrel():
    """An oil drum rolling on its side: rolling hoops, chimes at both ends, a cream band, a bung on its end and rust
    patches; axle along x at the origin."""
    pal = f.Palette()
    paint = pal.add("metal.barrel", "#B5473A")
    band = pal.add("metal.barrelband", "#EADFC6")
    rim = pal.add("metal.barrelrim", "#7E3128")
    rust = pal.add("paper.rust", "#B05A2C")
    bung = pal.add("metal.steel", "#A9B6C0")
    s = Shape()
    r, h = 0.3, 0.44
    axis = xform(rot=(0, 90, 0))
    prof = [(r - 0.03, -h), (r - 0.005, -h + 0.01), (r, -h + 0.03), (r, -0.2), (r + 0.01, -0.19), (r + 0.01, -0.165), (r, -0.155), (r, 0.155),
            (r + 0.01, 0.165), (r + 0.01, 0.19), (r, 0.2), (r, h - 0.03), (r - 0.005, h - 0.01), (r - 0.03, h)]
    s.add(lathe(prof, 18), paint, axis)
    s.add(lathe([(r + 0.003, -0.1), (r + 0.003, 0.1)], 18, cap_bottom=False, cap_top=False), band, axis)
    for side in (-1, 1):
        s.add(torus(r - 0.015, 0.014, 18, 3), rim, g.chain(xform(pos=(0, 0, side * (h - 0.005))), axis))
    s.add(cylinder(0.04, 0.02, 0.006, 8), bung, g.chain(xform(pos=(0.15, 0.05, h - 0.005)), axis))
    for i, (a, z) in enumerate(((40, -0.3), (160, 0.28), (300, 0.05))):
        t = math.radians(a)
        s.add(blob(0.07, 400 + i, 0.3, 1, scale=(1.3, 1.0, 0.2)), rust,
              g.chain(facing((math.cos(t), math.sin(t), 0.0), pos=(r * math.cos(t), r * math.sin(t), z)), axis))
    return s, pal, {"height": RUBBLE_RADIUS["rubble_barrel"]}


def rubble_wheel():
    """A car's wheel rolling: the tyre with two grooves in its tread, the steel rim's lips and a hubcap with lug nuts on
    each face; axle along x at the origin."""
    pal = f.Palette()
    rubber = pal.add("plastic.rubber", "#2C2A33")
    rim_c = pal.add("metal.steel", "#A9B6C0")
    cap = pal.add("metal.chrome", "#C9D3DA")
    nut = pal.add("metal.scrapdark", "#55606D")
    logo = pal.add("metal.hubcaplogo", "#B8423A")
    s = Shape()
    ro, ri, w = 0.34, 0.21, 0.11
    axis = xform(rot=(0, 90, 0))
    s.add(ring_section(tyre_casing(ro, ri, w, 0.04, grooves=((0.0, 0.014),)), 18), rubber, axis)
    for side in (-1, 1):
        face = g.chain(xform(rot=(0 if side > 0 else 180, 0, 0), pos=(0, 0, side * w * 0.6)), axis)
        s.add(torus(ri, 0.013, 16, 3), rim_c, g.chain(xform(pos=(0, 0, 0.01)), face))
        s.add(lathe([(ri * 0.98, -0.01), (ri * 0.93, 0.012), (ri * 0.6, 0.035), (ri * 0.25, 0.05), (0.0, 0.052)], 16), cap, face)
        s.add(lathe([(0.04, 0.0), (0.034, 0.01), (0.0, 0.013)], 8), logo, g.chain(xform(pos=(0, 0, 0.049)), face))
        for i in range(4):
            a = 2 * math.pi * i / 4 + math.pi / 4
            s.add(sphere(0.014, 6, 2), nut, g.chain(xform(pos=(0.075 * math.cos(a), 0.075 * math.sin(a), 0.044)), face))
    return s, pal, {"height": RUBBLE_RADIUS["rubble_wheel"]}


MODELS = {
    "magnet_drum": magnet_drum,
    "ferrugao_angry": lambda: ferrugao("angry"),
    "ferrugao_worried": lambda: ferrugao("worried"),
    "ferrugao_defeated": lambda: ferrugao("defeated"),
    "ferrugao_bed": ferrugao_bed,
    "ground_lot3": lot3_slab,
    "backdrop_lot3": backdrop3,
    "lot3_drum": lot3_drum,
    "lot3_post": lambda: lot3_post(False),
    "lot3_post_chain": lambda: lot3_post(True),
    "yard_tree_round": lambda: yard_tree(False),
    "yard_tree_tall": lambda: yard_tree(True),
    "yard_sunflowers": yard_sunflowers,
    "yard_tire_planter": yard_tire_planter,
    "yard_clover": yard_clover,
    "yard_flowers_warm": lambda: yard_flowers(0),
    "yard_flowers_cool": lambda: yard_flowers(1),
    "yard_pond": yard_pond,
    "yard_bench": yard_bench,
    "yard_windmill": yard_windmill,
    "yard_fence": yard_fence,
    "yard_plate": yard_plate,
    "yard_dragonfly_a": lambda: yard_dragonfly(0),
    "yard_dragonfly_b": lambda: yard_dragonfly(1),
    "rubble_tire": rubble_tire,
    "rubble_barrel": rubble_barrel,
    "rubble_wheel": rubble_wheel,
}
for _tier in range(4):
    MODELS[f"magnet_{_tier + 1}"] = (lambda t=_tier: magnet(t))
for _kind in ("gear", "hubcap", "pipe"):
    MODELS[f"item_{_kind}"] = (lambda k=_kind: scrap_item(k))
    MODELS[f"item_{_kind}_gold"] = (lambda k=_kind: b.gold_of(scrap_item(k), SCRAP_GOLD_TOP[k]))
MODELS["scrap_sheet"] = lambda: scrap_item("sheet")
