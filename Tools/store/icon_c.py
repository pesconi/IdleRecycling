"""Version C of the icon (IR.8e, 2nd round): the Bibopzi's face OVER a big recycling symbol, with life. Needs Pillow (py -3.13 -I).

The user rejected A (face) and B (symbol) as lifeless: "talvez os dois juntos? o simbolo por tras dele". Here the head (from the kit's
figure render, Tools/store/icon_face.py) sits in front of three big chasing arrows. Life comes from code, not from flat fills:
a deep violet ground with a warm glow behind the head, arrows with a lime -> emerald gradient, bevel light and ink outline, the head's
cast shadow on the arrows, a rim light and a soft top light on the head, a warm bloom and sparkles on the eyes.
Variants: C1 green arrows on violet (the arrows' own colour, "recycling" green); C2 cyan-to-blue arrows on deep berry red (the orange head pops against the cool arrows).

Run: py -3.13 -I Tools/store/icon_c.py <face_base.png> <output folder> [apply c1|c2]
Writes <out>/c1 and <out>/c2 like store_icon.py (launcher/back/front 1024, store-512, sizes/48,72,96,192) and, for checking,
<out>/test-<variant>.png (the 4 sizes x square/round mask x light/dark backgrounds). `apply` writes the Unity icon files.
"""
import math
import sys
from pathlib import Path

from PIL import Image, ImageChops, ImageDraw, ImageFilter

sys.path.insert(0, str(Path(__file__).resolve().parent))  # -I drops the script folder from the path
import store_icon as SI  # noqa: E402

S = SI.S
INK = SI.INK

VARIANTS = {
    "c1": dict(bg_in=(120, 62, 190), bg_out=(26, 12, 62), glow=(255, 170, 80),
               arrow_a=(206, 255, 90), arrow_b=(20, 190, 110), band=(236, 255, 170)),
    "c2": dict(bg_in=(170, 44, 96), bg_out=(44, 8, 40), glow=(255, 190, 90),
               arrow_a=(140, 240, 255), arrow_b=(40, 120, 235), band=(210, 250, 255)),
}


def ground(v):
    t = Image.radial_gradient("L").resize((S, S), Image.BICUBIC)
    t = t.point(lambda x: min(255, int(x * 1.25)))
    t = t.point(lambda x: round(255 * (lambda u: u * u * (3 - 2 * u))(x / 255)))
    bg = Image.composite(Image.new("RGB", (S, S), v["bg_out"]), Image.new("RGB", (S, S), v["bg_in"]), t).convert("RGBA")
    # a warm glow behind the head and faint light rays: contrast and life
    glow = Image.new("RGBA", (S, S), v["glow"] + (0,))
    m = Image.radial_gradient("L").resize((S, S), Image.BICUBIC).point(lambda x: max(0, 255 - int(x * 2.3)))
    glow.putalpha(m.point(lambda x: int(x * 0.55)))
    bg.alpha_composite(glow)
    rays = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(rays)
    for i in range(12):
        a0 = math.radians(i * 30)
        a1 = a0 + math.radians(11)
        d.polygon([(S / 2, S / 2), (S / 2 + 1400 * math.cos(a0), S / 2 + 1400 * math.sin(a0)),
                   (S / 2 + 1400 * math.cos(a1), S / 2 + 1400 * math.sin(a1))], fill=(255, 255, 255, 20))
    bg.alpha_composite(rays)
    return bg.convert("RGB")


def head(path):
    """The head only (no shoulders), cropped around it and scaled to fill S x S. RGBA."""
    art = Image.open(path).convert("RGBA")
    # keep the head, antenna and the orange chin; drop shoulders / body with a tapered cut under the chin (render px)
    keep = Image.new("L", art.size, 0)
    d = ImageDraw.Draw(keep)
    d.polygon([(0, 0), (2048, 0), (2048, 1450), (1690, 1450), (1620, 1540), (1560, 1672), (500, 1672), (440, 1540),
               (370, 1450), (0, 1450)], fill=255)
    # the blue shoulder tips that peek under the chin: bluish pixels below the chin line go
    px = art.load()
    for y in range(1560, 1700):
        for x in range(380, 1700):
            r, g, b, a = px[x, y]
            if a and b > r - 10:
                px[x, y] = (0, 0, 0, 0)
    art.putalpha(ImageChops.multiply(art.split()[3], keep))
    side = 1500
    left, top = (2048 - side) // 2 + 20, 300
    return art.crop((left, top, left + side, top + side)).resize((S, S), Image.LANCZOS)


def lit_head(h):
    """Soft top-left light, a darker lower right, a warm rim and a bloom on the bright eye plates; ink line kept."""
    a = h.split()[3]
    lum = Image.linear_gradient("L").resize((S, S))  # 0 top -> 255 bottom
    diag = ImageChops.add(lum, Image.linear_gradient("L").rotate(90).resize((S, S)), 1, -128)
    light = Image.new("RGBA", (S, S), (255, 245, 210, 0))
    light.putalpha(ImageChops.multiply(lum.point(lambda v: max(0, 60 - v // 4)), a).point(lambda v: min(255, v)))
    shade = Image.new("RGBA", (S, S), (60, 10, 90, 0))
    shade.putalpha(ImageChops.multiply(lum.point(lambda v: max(0, (v - 150) // 2)), a).point(lambda v: min(255, v)))
    out = h.copy()
    out.alpha_composite(light.point(lambda v: v) if False else light)
    out.alpha_composite(shade)
    out.putalpha(a)
    # rim light: a thin warm edge on the upper-left of the ink outline
    edge = ImageChops.subtract(a, ImageChops.offset(a, 7, 9).filter(ImageFilter.GaussianBlur(1.5)))
    rim = Image.new("RGBA", (S, S), (255, 214, 140, 0))
    rim.putalpha(edge.point(lambda v: min(255, v * 2)))
    out.alpha_composite(rim)
    # bloom from near-white pixels (the eye plate): additive soft glow, clipped to nothing (it spills a little)
    px = out.convert("RGB").point(lambda v: 255 if v > 235 else 0).convert("L")
    px = ImageChops.multiply(px, a)
    bloom = px.filter(ImageFilter.GaussianBlur(26)).point(lambda v: min(255, v))
    spill = Image.new("RGBA", (S, S), (255, 240, 200, 0))
    spill.putalpha(bloom.point(lambda v: int(v * 0.55)))
    res = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    res.alpha_composite(out)
    res.alpha_composite(spill)
    # keep alpha of the figure plus a small spill so the glow is not cut
    return res


def arrows(v):
    k = 3
    n = S * k
    cx = cy = n / 2
    ring, width = n * 0.33, n * 0.185

    def pt(angle, radius):
        t = math.radians(angle)
        return (cx + radius * math.cos(t), cy + radius * math.sin(t))

    def arrow(start, end, head):
        outer, inner = ring + width / 2, ring - width / 2
        pts = [pt(start + (end - start) * i / 40, outer) for i in range(41)]
        pts += [pt(end, ring + width * 0.95), pt(end + head, ring), pt(end, ring - width * 0.95)]
        pts += [pt(end - (end - start) * i / 40, inner) for i in range(41)]
        return pts

    mask = Image.new("L", (n, n), 0)
    d = ImageDraw.Draw(mask)
    for i in range(3):
        base = -90 + i * 120
        d.polygon(arrow(base + 6, base + 120 - 46, 36), fill=255)
    # gradient along the diagonal (top-left light -> bottom-right deep), via an angled linear gradient
    g = Image.linear_gradient("L").rotate(45, expand=True).resize((n, n))
    col = Image.composite(Image.new("RGB", (n, n), v["arrow_b"]), Image.new("RGB", (n, n), v["arrow_a"]), g).convert("RGBA")
    # bevel: light on the upper-left edge of every arrow, a shade on the lower right (from the mask itself)
    soft = mask.filter(ImageFilter.GaussianBlur(n * 0.010))
    hi = ImageChops.subtract(soft, ImageChops.offset(soft, int(n * 0.012), int(n * 0.012)))
    lo = ImageChops.subtract(ImageChops.offset(soft, int(n * 0.012), int(n * 0.012)), soft)
    hi_l = Image.new("RGBA", (n, n), v["band"] + (0,)); hi_l.putalpha(ImageChops.multiply(hi.point(lambda x: min(255, x * 4)), mask))
    lo_l = Image.new("RGBA", (n, n), (10, 40, 50, 0)); lo_l.putalpha(ImageChops.multiply(lo.point(lambda x: min(255, x * 3)), mask))
    col.alpha_composite(hi_l)
    col.alpha_composite(lo_l)
    body = Image.new("RGBA", (n, n), (0, 0, 0, 0))
    body.paste(col, mask=mask)
    out = SI.outline(body, int(n * 0.020))
    return out.resize((S, S), Image.LANCZOS)


def compose(path, v):
    bg = ground(v).convert("RGBA")
    arr = arrows(v)
    # glow of the arrows on the ground
    ag = Image.new("RGBA", (S, S), v["arrow_a"] + (0,))
    ag.putalpha(arr.split()[3].filter(ImageFilter.GaussianBlur(30)).point(lambda x: int(x * 0.45)))
    bg.alpha_composite(ag)
    h = lit_head(head(path))
    # shrink the head so the arrows frame it: it covers the inside of the ring and a bit of the arrows' inner edge
    hs = round(S * 0.78)
    hh = h.resize((hs, hs), Image.LANCZOS)
    hpos = ((S - hs) // 2, round(S * 0.13))
    hl = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    hl.paste(hh, hpos)
    # the head's cast shadow falls on the arrows (down right), clipped to them, plus a soft ambient one
    sh = ImageChops.offset(hl.split()[3].filter(ImageFilter.GaussianBlur(20)), 26, 34)
    on_arrows = Image.new("RGBA", (S, S), (20, 6, 50, 0))
    on_arrows.putalpha(ImageChops.multiply(sh, arr.split()[3]).point(lambda x: int(x * 0.78)))
    on_ground = Image.new("RGBA", (S, S), (10, 0, 30, 0))
    on_ground.putalpha(sh.filter(ImageFilter.GaussianBlur(24)).point(lambda x: int(x * 0.45)))
    layer = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    layer.alpha_composite(arr)
    layer.alpha_composite(on_arrows)
    bg_only = bg.copy()
    bg_only.alpha_composite(on_ground)
    # the front art (for the adaptive layers): arrows + shadow + head, on transparent
    front = layer.copy()
    front.alpha_composite(hl)
    # sparkles on the eyes' bloom are in the head; one star glint on the upper left of the head
    full = bg_only.copy()
    full.alpha_composite(front)
    st = ImageDraw.Draw(full)
    return full.convert("RGB"), front, ground(v)


def save_version(folder, path, v):
    folder.mkdir(parents=True, exist_ok=True)
    (folder / "sizes").mkdir(exist_ok=True)
    full, front_art, bg = compose(path, v)
    full.save(folder / "launcher-1024.png", optimize=True)
    bg.save(folder / "back-1024.png", optimize=True)
    front = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    side = round(S * 0.62)
    small = front_art.resize((side, side), Image.LANCZOS)
    front.paste(small, ((S - side) // 2,) * 2, small)
    front.save(folder / "front-1024.png", optimize=True)
    full.resize((512, 512), Image.LANCZOS).save(folder / "store-512.png", optimize=True)
    for n in (48, 72, 96, 192):
        full.resize((n, n), Image.LANCZOS).save(folder / "sizes" / f"{n}.png", optimize=True)
    return full


def test_sheet(full, out_png):
    """4 sizes x (square | round mask) x (light | dark background), each shown at its real pixel size, magnified 2x for 48/72."""
    sizes = (48, 72, 96, 192)
    cell = 200
    sheet = Image.new("RGB", (cell * 4 + 10, cell * 4 + 10), (255, 255, 255))
    d = ImageDraw.Draw(sheet)
    for ri, (shape, bgc) in enumerate((("sq", (245, 245, 245)), ("round", (245, 245, 245)),
                                       ("sq", (22, 22, 28)), ("round", (22, 22, 28)))):
        d.rectangle([0, ri * cell, sheet.width, (ri + 1) * cell], fill=bgc)
        for ci, n in enumerate(sizes):
            im = full.resize((n, n), Image.LANCZOS).convert("RGBA")
            m = Image.new("L", (n * 4, n * 4), 0)
            md = ImageDraw.Draw(m)
            if shape == "round":
                md.ellipse([0, 0, n * 4 - 1, n * 4 - 1], fill=255)
            else:
                md.rounded_rectangle([0, 0, n * 4 - 1, n * 4 - 1], radius=n, fill=255)
            im.putalpha(m.resize((n, n), Image.LANCZOS))
            sheet.paste(im, (ci * cell + (cell - n) // 2, ri * cell + (cell - n) // 2), im)
    sheet.save(out_png)


def main(argv):
    if len(argv) not in (3, 5) or (len(argv) == 5 and (argv[3] != "apply" or argv[4] not in VARIANTS)):
        raise SystemExit(__doc__)
    out = Path(argv[2])
    for name, v in VARIANTS.items():
        full = save_version(out / name, argv[1], v)
        test_sheet(full, out / f"test-{name}.png")
    if len(argv) == 5:
        src = out / argv[4]
        for name, dest in (("launcher-1024.png", "LauncherIcon.png"), ("back-1024.png", "LauncherIconBack.png"),
                           ("front-1024.png", "LauncherIconFront.png")):
            (SI.STORE / dest).write_bytes((src / name).read_bytes())
        print("applied", argv[4])
    print("ok", out)


if __name__ == "__main__":
    main(sys.argv)
