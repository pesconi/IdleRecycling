"""Shape builders for the game's model scripts (IR.2): plain Python geometry, no modifiers, so two runs give the same
bytes (the kit's model factory, Tools~/blender/run.sh, checks it).

Frame: Blender, meters, z up, the model looks at -Y (the kit's convention). Every primitive returns local vertices and
faces; `Shape.add` places them with a transform and tags every face with an integer part (the palette index).
Nothing here knows a model: the game's scripts compose these.
"""

import math
import random


# --- small vector helpers -------------------------------------------------------------------------------------------

def vadd(a, b):
    return (a[0] + b[0], a[1] + b[1], a[2] + b[2])


def vsub(a, b):
    return (a[0] - b[0], a[1] - b[1], a[2] - b[2])


def vmul(a, s):
    return (a[0] * s, a[1] * s, a[2] * s)


def vdot(a, b):
    return a[0] * b[0] + a[1] * b[1] + a[2] * b[2]


def vcross(a, b):
    return (a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0])


def vlen(a):
    return math.sqrt(vdot(a, a))


def vnorm(a):
    length = vlen(a) or 1.0
    return (a[0] / length, a[1] / length, a[2] / length)


def xform(pos=(0.0, 0.0, 0.0), rot=(0.0, 0.0, 0.0), scale=(1.0, 1.0, 1.0)):
    """Scale, then rotate x, y, z (degrees), then move."""
    rx, ry, rz = (math.radians(a) for a in rot)
    cx, sx, cy, sy, cz, sz = math.cos(rx), math.sin(rx), math.cos(ry), math.sin(ry), math.cos(rz), math.sin(rz)
    if isinstance(scale, (int, float)):
        scale = (scale, scale, scale)

    def apply(v):
        x, y, z = v[0] * scale[0], v[1] * scale[1], v[2] * scale[2]
        y, z = y * cx - z * sx, y * sx + z * cx
        x, z = x * cy + z * sy, -x * sy + z * cy
        x, y = x * cz - y * sz, x * sz + y * cz
        return (x + pos[0], y + pos[1], z + pos[2])

    return apply


def chain(*transforms):
    """Applies the transforms left to right."""
    def apply(v):
        for t in transforms:
            v = t(v)
        return v
    return apply


# --- the shape being built ------------------------------------------------------------------------------------------

class Shape:
    """Vertices, quad/triangle faces and one part per face."""

    def __init__(self):
        self.verts = []
        self.faces = []
        self.parts = []

    def add(self, geometry, part, transform=None):
        verts, faces = geometry
        base = len(self.verts)
        self.verts.extend(transform(v) if transform else v for v in verts)
        for face in faces:
            self.faces.append(tuple(base + i for i in face))
            self.parts.append(part)
        return self

    def merge(self, other, transform=None, part_map=None):
        base = len(self.verts)
        self.verts.extend(transform(v) if transform else v for v in other.verts)
        for face, part in zip(other.faces, other.parts):
            self.faces.append(tuple(base + i for i in face))
            self.parts.append(part_map.get(part, part) if part_map else part)
        return self


def _orient(verts, faces, center_of):
    """Turns every face so that its normal points away from center_of(face centroid)."""
    out = []
    for face in faces:
        pts = [verts[i] for i in face]
        n = (0.0, 0.0, 0.0)
        for i in range(len(pts)):
            n = vadd(n, vcross(pts[i], pts[(i + 1) % len(pts)]))
        c = vmul(pts[0], 0.0)
        for p in pts:
            c = vadd(c, p)
        c = vmul(c, 1.0 / len(pts))
        out.append(face if vdot(n, vsub(c, center_of(c))) >= 0.0 else tuple(reversed(face)))
    return out


# --- primitives -----------------------------------------------------------------------------------------------------

def _axis_params(half, r, inner):
    a = max(half - r, 1e-4)
    mids = [-a + 2.0 * a * i / inner for i in range(inner + 1)]
    return [-(a + r)] + mids + [a + r], a


def rbox(hx, hy, hz, r=0.04, inner=1, taper=None, bend=None):
    """Box with half extents (hx, hy, hz) and every edge chamfered by r (two 45-degree steps).

    taper(z_fraction) -> (sx, sy) scales the cross-section along the height (0 = bottom, 1 = top);
    bend(v) -> v deforms the finished points. `inner` subdivides the flat faces (needed by taper and bend)."""
    r = min(r, hx * 0.95, hy * 0.95, hz * 0.95)
    lx, ax = _axis_params(hx, r, inner)
    ly, ay = _axis_params(hy, r, inner)
    lz, az = _axis_params(hz, r, inner)
    lim = (ax, ay, az)
    verts, faces = [], []

    def project(p):
        c = tuple(max(-lim[i], min(lim[i], p[i])) for i in range(3))
        d = vsub(p, c)
        return vadd(c, vmul(vnorm(d), r)) if vlen(d) > 1e-9 else c

    for axis in range(3):
        u_axis, v_axis = [(1, 2), (0, 2), (0, 1)][axis]
        lu = [lx, ly, lz][u_axis]
        lv = [lx, ly, lz][v_axis]
        for sign in (-1.0, 1.0):
            base = len(verts)
            for u in lu:
                for v in lv:
                    p = [0.0, 0.0, 0.0]
                    p[axis] = sign * (lim[axis] + r)
                    p[u_axis] = u
                    p[v_axis] = v
                    verts.append(project(tuple(p)))
            nv = len(lv)
            for i in range(len(lu) - 1):
                for j in range(nv - 1):
                    faces.append((base + i * nv + j, base + (i + 1) * nv + j, base + (i + 1) * nv + j + 1,
                                  base + i * nv + j + 1))
    faces = _orient(verts, faces, lambda c: (0.0, 0.0, 0.0))
    if taper:
        out = []
        for x, y, z in verts:
            sx, sy = taper((z + hz) / (2.0 * hz))
            out.append((x * sx, y * sy, z))
        verts = out
    if bend:
        verts = [bend(v) for v in verts]
    return verts, faces


def lathe(profile, segments=24, cap_bottom=True, cap_top=True, scale_xy=(1.0, 1.0)):
    """Surface of revolution around z; profile = [(radius, z), ...] bottom to top. A chamfer is a short slanted step."""
    verts, faces, rings = [], [], []
    for radius, z in profile:
        ring = []
        for j in range(segments):
            a = 2.0 * math.pi * j / segments
            ring.append(len(verts))
            verts.append((radius * math.cos(a) * scale_xy[0], radius * math.sin(a) * scale_xy[1], z))
        rings.append(ring)
    for i in range(len(rings) - 1):
        for j in range(segments):
            k = (j + 1) % segments
            faces.append((rings[i][j], rings[i][k], rings[i + 1][k], rings[i + 1][j]))
    if cap_bottom and profile[0][0] > 1e-6:
        c = len(verts)
        verts.append((0.0, 0.0, profile[0][1]))
        for j in range(segments):
            faces.append((c, rings[0][(j + 1) % segments], rings[0][j]))
    if cap_top and profile[-1][0] > 1e-6:
        c = len(verts)
        verts.append((0.0, 0.0, profile[-1][1]))
        for j in range(segments):
            faces.append((c, rings[-1][j], rings[-1][(j + 1) % segments]))
    return verts, faces


def cylinder(radius, height, chamfer=0.02, segments=20):
    """Chamfered cylinder standing on z = 0."""
    c = min(chamfer, radius * 0.4, height * 0.3)
    return lathe([(radius - c, 0.0), (radius, c), (radius, height - c), (radius - c, height)], segments)


def sphere(radius, segments=18, rings=10):
    profile = [(radius * math.sin(math.pi * i / rings), -radius * math.cos(math.pi * i / rings)) for i in range(rings + 1)]
    verts, faces = lathe(profile, segments, cap_bottom=False, cap_top=False)
    return _weld_poles(verts, faces)


def _weld_poles(verts, faces):
    """A lathe with radius 0 at both ends leaves a ring of points per pole; drop the degenerate faces."""
    out = []
    for f in faces:
        pts = {tuple(round(c, 7) for c in verts[i]) for i in f}
        if len(pts) >= 3:
            out.append(f)
    return verts, out


def torus(major, minor, seg_u=24, seg_v=10):
    verts, faces = [], []
    for i in range(seg_u):
        a = 2.0 * math.pi * i / seg_u
        for j in range(seg_v):
            b = 2.0 * math.pi * j / seg_v
            rr = major + minor * math.cos(b)
            verts.append((rr * math.cos(a), rr * math.sin(a), minor * math.sin(b)))
    for i in range(seg_u):
        for j in range(seg_v):
            i2, j2 = (i + 1) % seg_u, (j + 1) % seg_v
            faces.append((i * seg_v + j, i2 * seg_v + j, i2 * seg_v + j2, i * seg_v + j2))
    return verts, faces


def tube(points, radius, segments=12, radius_end=None):
    """Round tube along a polyline, capped at both ends; radius may narrow to radius_end."""
    verts, faces, rings = [], [], []
    n = len(points)
    up_ref = (0.0, 0.0, 1.0)
    for i, p in enumerate(points):
        d = vsub(points[min(i + 1, n - 1)], points[max(i - 1, 0)])
        t = vnorm(d)
        ref = up_ref if abs(vdot(t, up_ref)) < 0.95 else (1.0, 0.0, 0.0)
        u = vnorm(vcross(t, ref))
        w = vcross(t, u)
        rad = radius if radius_end is None else radius + (radius_end - radius) * i / (n - 1)
        ring = []
        for j in range(segments):
            a = 2.0 * math.pi * j / segments
            ring.append(len(verts))
            verts.append(vadd(p, vadd(vmul(u, rad * math.cos(a)), vmul(w, rad * math.sin(a)))))
        rings.append(ring)
    for i in range(n - 1):
        for j in range(segments):
            k = (j + 1) % segments
            faces.append((rings[i][j], rings[i][k], rings[i + 1][k], rings[i + 1][j]))
    for ring, p in ((rings[0], points[0]), (rings[-1], points[-1])):
        c = len(verts)
        verts.append(p)
        for j in range(segments):
            faces.append((c, ring[j], ring[(j + 1) % segments]))
    # Orient each face away from the closest axis point.
    def center(c):
        best, best_d = points[0], 1e9
        for p in points:
            dd = vlen(vsub(c, p))
            if dd < best_d:
                best, best_d = p, dd
        return best
    faces = _orient(verts, faces, center)
    return verts, faces


def sweep(points, profile, caps=True):
    """A closed cross-section swept along a polyline (a belt that bends and climbs). profile = [(side, up), ...] around
    the path point, side to the left of the travel and up square to it (z stays up while the path turns). Capped at both
    ends; faces turned away from the section's own middle."""
    n = len(points)
    m = len(profile)
    mid = (sum(p[0] for p in profile) / m, sum(p[1] for p in profile) / m)
    verts, faces, centers = [], [], []
    for i, p in enumerate(points):
        t = vnorm(vsub(points[min(i + 1, n - 1)], points[max(i - 1, 0)]))
        side = vnorm(vcross((0.0, 0.0, 1.0), t))
        up = vcross(t, side)
        centers.append(vadd(p, vadd(vmul(side, mid[0]), vmul(up, mid[1]))))
        for a, b in profile:
            verts.append(vadd(p, vadd(vmul(side, a), vmul(up, b))))
    for i in range(n - 1):
        for j in range(m):
            k = (j + 1) % m
            faces.append((i * m + j, i * m + k, (i + 1) * m + k, (i + 1) * m + j))

    def nearest(c):
        best, best_d = centers[0], 1e9
        for q in centers:
            d = vlen(vsub(c, q))
            if d < best_d:
                best, best_d = q, d
        return best

    faces = _orient(verts, faces, nearest)
    if caps:
        for ring, ahead in ((0, -1.0), (n - 1, 1.0)):
            t = vnorm(vsub(points[min(ring + 1, n - 1)], points[max(ring - 1, 0)]))
            c = len(verts)
            verts.append(centers[ring])
            for j in range(m):
                face = (c, ring * m + j, ring * m + (j + 1) % m)
                pts = [verts[i] for i in face]
                normal = vcross(vsub(pts[1], pts[0]), vsub(pts[2], pts[0]))
                faces.append(face if vdot(normal, t) * ahead >= 0.0 else tuple(reversed(face)))
    return verts, faces


def icosphere(radius, subdivisions=2):
    t = (1.0 + math.sqrt(5.0)) / 2.0
    verts = [vnorm(v) for v in [(-1, t, 0), (1, t, 0), (-1, -t, 0), (1, -t, 0), (0, -1, t), (0, 1, t), (0, -1, -t),
                                 (0, 1, -t), (t, 0, -1), (t, 0, 1), (-t, 0, -1), (-t, 0, 1)]]
    faces = [(0, 11, 5), (0, 5, 1), (0, 1, 7), (0, 7, 10), (0, 10, 11), (1, 5, 9), (5, 11, 4), (11, 10, 2), (10, 7, 6),
             (7, 1, 8), (3, 9, 4), (3, 4, 2), (3, 2, 6), (3, 6, 8), (3, 8, 9), (4, 9, 5), (2, 4, 11), (6, 2, 10),
             (8, 6, 7), (9, 8, 1)]
    for _ in range(subdivisions):
        cache = {}

        def mid(a, b):
            key = (min(a, b), max(a, b))
            if key not in cache:
                cache[key] = len(verts)
                verts.append(vnorm(vmul(vadd(verts[a], verts[b]), 0.5)))
            return cache[key]

        new = []
        for a, b, c in faces:
            ab, bc, ca = mid(a, b), mid(b, c), mid(c, a)
            new += [(a, ab, ca), (b, bc, ab), (c, ca, bc), (ab, bc, ca)]
        faces = new
    verts = [vmul(v, radius) for v in verts]
    return verts, _orient(verts, faces, lambda c: (0.0, 0.0, 0.0))


def blob(radius, seed, amp=0.12, subdivisions=3, waves=6, flat_bottom=None, scale=(1.0, 1.0, 1.0)):
    """Lumpy sphere: a few seeded smooth waves push the surface in and out (deterministic for a seed).
    flat_bottom = z below which the points are pressed flat (a heap that sits on the ground)."""
    rng = random.Random(seed)
    terms = [(vnorm((rng.uniform(-1, 1), rng.uniform(-1, 1), rng.uniform(-1, 1))), rng.uniform(2.0, 4.5),
              rng.uniform(0, 2 * math.pi), rng.uniform(0.4, 1.0)) for _ in range(waves)]
    norm = sum(t[3] for t in terms)
    verts, faces = icosphere(1.0, subdivisions)
    out = []
    for v in verts:
        d = sum(w * math.sin(k * vdot(v, axis) + ph) for axis, k, ph, w in terms) / norm
        p = vmul(v, radius * (1.0 + amp * d))
        p = (p[0] * scale[0], p[1] * scale[1], p[2] * scale[2])
        if flat_bottom is not None and p[2] < flat_bottom:
            p = (p[0], p[1], flat_bottom + (p[2] - flat_bottom) * 0.08)
        out.append(p)
    return out, faces


def wedge_teeth(count, width, height, depth, spacing):
    """A row of chamfered teeth along x, centred, tips toward -z (hang them from a rim)."""
    verts, faces = [], []
    start = -spacing * (count - 1) / 2.0
    for i in range(count):
        tv, tf = rbox(width / 2, depth / 2, height / 2, r=min(width, depth) * 0.2, inner=2,
                      taper=lambda f: (0.45 + 0.55 * f, 0.6 + 0.4 * f))
        base = len(verts)
        verts += [(x + start + i * spacing, y, z - height / 2) for x, y, z in tv]
        faces += [tuple(base + k for k in f) for f in tf]
    return verts, faces


def ring_of(geometry, count, radius, z=0.0, phase=0.0, face_out=True):
    """Copies a geometry around z: each copy turned to face outwards."""
    verts, faces = [], []
    gv, gf = geometry
    for i in range(count):
        a = phase + 360.0 * i / count
        t = xform(pos=(radius * math.cos(math.radians(a)), radius * math.sin(math.radians(a)), z),
                  rot=(0.0, 0.0, a if face_out else 0.0))
        base = len(verts)
        verts += [t(v) for v in gv]
        faces += [tuple(base + k for k in f) for f in gf]
    return verts, faces


def rounded_rect(hw, hh, r, segments=8):
    """Flat rounded rectangle in the x-y plane (a pill when r = hh), one triangle fan facing +z."""
    r = min(r, hw, hh)
    verts = [(0.0, 0.0, 0.0)]
    for cx, cy, a0 in ((hw - r, hh - r, 0), (-hw + r, hh - r, 90), (-hw + r, -hh + r, 180), (hw - r, -hh + r, 270)):
        for i in range(segments + 1):
            a = math.radians(a0 + 90.0 * i / segments)
            verts.append((cx + r * math.cos(a), cy + r * math.sin(a), 0.0))
    n = len(verts) - 1
    faces = [(0, 1 + i, 1 + (i + 1) % n) for i in range(n)]
    return verts, faces
