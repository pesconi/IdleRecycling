"""The app and store icon (IR.8e): two versions, drawn by code, repeatable. Needs Pillow (py -3.13 -I).

  A  the Bibopzi's face, close (the 3D head rendered by Tools/store/icon_face.py with the kit's figure code) over the ground.
  B  a recycling symbol (three chasing arrows, ink outline, two tones), no character, drawn here.
Both stand on the same ground: a deep teal with a soft light behind the subject, the studio's ink (#261E33) for the line.

Run: py -3.13 -I Tools/store/store_icon.py <face_base.png from icon_face.py> <output folder> [apply a|b]
Writes, per version (<out>/a, <out>/b): launcher-1024.png (full bleed, the Unity icon source), back-1024.png and
front-1024.png (Android adaptive layers: the art fills the middle 60% of the front, as the phone's mask shows ~61%),
store-512.png (32-bit opaque, Play's icon), and sizes/<n>.png for 48, 72, 96 and 192 (the launcher picture at that size,
to check it is legible). With `apply a|b` it also writes the Unity files (Assets/IdleRecycling/Store/LauncherIcon.png,
LauncherIconBack.png, LauncherIconFront.png) from that version: the one switch between the two; ProjectSetup reads them.
"""
import math
import sys
from pathlib import Path

from PIL import Image, ImageChops, ImageDraw, ImageFilter

S = 1024
INK = (38, 30, 51)
TEAL_IN, TEAL_OUT = (47, 158, 143), (18, 84, 96)
STORE = Path(__file__).resolve().parents[2] / "Assets" / "IdleRecycling" / "Store"


def ground(size=S):
    """Radial teal: lighter at the middle-top, darker at the edges."""
    t = Image.radial_gradient("L").resize((size, size), Image.BICUBIC)  # 0 at the centre, 255 at the corners' reach
    t = t.point(lambda v: min(255, int(v * 1.35)))
    t = t.point(lambda v: round(255 * (lambda u: u * u * (3 - 2 * u))(v / 255)))
    return Image.composite(Image.new("RGB", (size, size), TEAL_OUT), Image.new("RGB", (size, size), TEAL_IN), t)


def outline(art, width):
    """The art with an ink line `width` px around it (art is RGBA)."""
    alpha = art.split()[3]
    grown = alpha.filter(ImageFilter.GaussianBlur(width * 0.6)).point(lambda v: 255 if v > 12 else 0)
    grown = grown.filter(ImageFilter.GaussianBlur(1.2))
    ink = Image.new("RGBA", art.size, INK + (0,))
    ink.putalpha(grown)
    ink.alpha_composite(art)
    return ink


def face(path):
    art = Image.open(path).convert("RGBA")
    box = art.getbbox()
    # the figure's head and antenna sit in the upper two thirds of the render: keep a square around them
    side = 1560
    left = (art.width - side) // 2
    top = 150
    return art.crop((left, top, left + side, top + side)).resize((S, S), Image.LANCZOS)


def arrows():
    k = 4  # supersampling
    n = S * k
    layer = Image.new("RGBA", (n, n), (0, 0, 0, 0))
    cx = cy = n / 2
    ring, width = n * 0.30, n * 0.17

    def pt(angle, radius):
        a = math.radians(angle)
        return (cx + radius * math.cos(a), cy + radius * math.sin(a))

    def arrow(start, end, head):
        outer, inner = ring + width / 2, ring - width / 2
        pts = [pt(start + (end - start) * i / 40, outer) for i in range(41)]
        pts += [pt(end, ring + width * 0.9), pt(end + head, ring), pt(end, ring - width * 0.9)]
        pts += [pt(end - (end - start) * i / 40, inner) for i in range(41)]
        return pts

    body = Image.new("RGBA", (n, n), (0, 0, 0, 0))
    draw = ImageDraw.Draw(body)
    for i in range(3):
        base = -90 + i * 120
        draw.polygon(arrow(base + 8, base + 120 - 44, 34), fill=(112, 206, 64, 255))
    # a lighter band along each arrow's outer edge (light from the top left), same on all three
    for i in range(3):
        base = -90 + i * 120
        band = [pt(base + 14 + (120 - 44 - 20) * j / 40, ring + width * 0.42) for j in range(41)]
        band += [pt(base + 14 + (120 - 44 - 20) * (40 - j) / 40, ring + width * 0.18) for j in range(41)]
        draw.polygon(band, fill=(166, 232, 96, 255))
    ring_art = outline(body, int(n * 0.016))
    layer.alpha_composite(ring_art)
    return layer.resize((S, S), Image.LANCZOS)


def with_shadow(art, dx=0, dy=14):
    """A soft contact shadow under the subject."""
    shadow = Image.new("RGBA", art.size, (0, 0, 0, 0))
    a = art.split()[3].filter(ImageFilter.GaussianBlur(18))
    shadow.putalpha(a.point(lambda v: int(v * 0.35)))
    shadow = ImageChops.offset(shadow, dx, dy)
    out = Image.new("RGBA", art.size, (0, 0, 0, 0))
    out.alpha_composite(shadow)
    out.alpha_composite(art)
    return out


def save_version(folder, art):
    folder.mkdir(parents=True, exist_ok=True)
    (folder / "sizes").mkdir(exist_ok=True)
    art = with_shadow(art)
    bg = ground()
    full = bg.convert("RGBA")
    full.alpha_composite(art)
    full = full.convert("RGB")
    full.save(folder / "launcher-1024.png", optimize=True)
    bg.save(folder / "back-1024.png", optimize=True)
    front = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    side = round(S * 0.62)
    small = art.resize((side, side), Image.LANCZOS)
    front.paste(small, ((S - side) // 2,) * 2, small)
    front.save(folder / "front-1024.png", optimize=True)
    full.resize((512, 512), Image.LANCZOS).save(folder / "store-512.png", optimize=True)
    for n in (48, 72, 96, 192):
        full.resize((n, n), Image.LANCZOS).save(folder / "sizes" / f"{n}.png", optimize=True)


def main(argv):
    if len(argv) not in (3, 5) or (len(argv) == 5 and (argv[3] != "apply" or argv[4] not in ("a", "b"))):
        raise SystemExit(__doc__)
    out = Path(argv[2])
    save_version(out / "a", face(argv[1]))
    save_version(out / "b", arrows())
    if len(argv) == 5:
        src = out / argv[4]
        for name, dest in (("launcher-1024.png", "LauncherIcon.png"), ("back-1024.png", "LauncherIconBack.png"),
                           ("front-1024.png", "LauncherIconFront.png")):
            (STORE / dest).write_bytes((src / name).read_bytes())
        print("applied", argv[4])
    print("ok", out)


if __name__ == "__main__":
    main(sys.argv)
