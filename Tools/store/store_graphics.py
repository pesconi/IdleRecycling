"""The Play graphics of the game (IR.7, IR.8), only from frames the game drew (StageShots' capture), through the kit's
store_art (studiokit Tools~/store): the phone screenshots and the feature graphic in each language, and the icon. Needs
Pillow.

    py -3.13 -I Tools/store/store_graphics.py <shots folder> <output folder> [<launcher icon png>]

<shots folder> is StageShots' output (-idleRecyclingShots, default C:\\temp\\idlerecycling\\shots): one folder per
language (en, pt: decision D3), each with the HUD's words in its language, and the icon's frame (IconAndQuit, no words) at
its top. The output gets a folder per language with its screenshots and feature graphic (for the store's en-US and pt-BR
pages) and the icon at its top; it stays outside the repository. The launcher icon source (1024x1024) is written where the
third argument says (the project's is Assets/IdleRecycling/Store/LauncherIcon.png, read by ProjectSetup), with the two
layers of Android's adaptive icon beside it (LauncherIconBack.png, LauncherIconFront.png).

The studiokit folder sits beside this repository (or STUDIOKIT_STORE names its Tools~/store folder).
"""
import os
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
KIT_STORE = os.environ.get("STUDIOKIT_STORE") or str(
    HERE.parent.parent.parent / "studiokit" / "com.jungledegree.studiokit" / "Tools~" / "store")
sys.path.insert(0, KIT_STORE)
import store_art  # noqa: E402
from PIL import Image, ImageFilter  # noqa: E402

# The languages of the game and of its store pages (D3).
LANGUAGES = ("en", "pt")

# The store's order (D2: the Bibopzis first): the crew in straw hats at work on the dump's line, a tantrum, the beach and the scrapyard, a park revealed, the worlds
# menu and the hats. Frames are StageShots' poses at the store's 16:9 shape.
SCREENSHOTS = [
    ("01-equipe", "chapeus-16x9"),
    ("02-birra", "birra-16x9"),
    ("03-praia", "praia-meio-16x9"),
    ("04-ferro-velho", "ferro-sucata-16x9"),
    ("05-parque", "praia-revelada-16x9"),
    ("06-mundos", "mundos-16x9"),
    ("07-chapeus", "loja-chapeus-16x9"),
]

# The feature graphic: the beach's revealed park, the lot with its villain (a double-size crop, so it stays sharp).
FEATURE = "praia-revelada-crop-lot"

# The icon (D2: the Bibopzis on it): StageShots' own square frame, a Bibopzi in a straw hat carrying a box toward the
# camera with the villain behind (the whole 2048x2048 frame).
ICON_FRAME = "icone"
ICON_CROP = (0, 0, 2048, 2048)


# Android's adaptive icon (108 dp layers, about the middle 66 dp shown through the phone's mask): the icon a little
# bigger than what shows, over a blurred, enlarged copy of itself, so any mask shape shows the whole picture.
ADAPTIVE_FRONT = 0.70
ADAPTIVE_BLUR = 24


def adaptive(launcher):
    """Writes <launcher>Back.png and <launcher>Front.png (1024x1024) beside the launcher icon."""
    icon = Image.open(launcher).convert("RGB")
    size = icon.size[0]
    back = icon.resize((size * 3 // 2,) * 2, Image.LANCZOS).crop((size // 4, size // 4, size // 4 + size, size // 4 + size))
    back.filter(ImageFilter.GaussianBlur(ADAPTIVE_BLUR)).save(launcher.with_name(launcher.stem + "Back.png"), optimize=True)
    side = round(size * ADAPTIVE_FRONT)
    front = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    front.paste(icon.resize((side, side), Image.LANCZOS), ((size - side) // 2,) * 2)
    front.save(launcher.with_name(launcher.stem + "Front.png"), optimize=True)


def main(argv):
    if len(argv) not in (3, 4):
        raise SystemExit(__doc__)
    shots, out = Path(argv[1]), Path(argv[2])
    if not shots.is_dir():
        raise SystemExit(f"no shots folder {shots}")
    for language in LANGUAGES:
        if not (shots / language).is_dir():
            raise SystemExit(f"no {language} shots in {shots}")
        store_art.screenshots(shots / language, out / language / "screenshots", SCREENSHOTS)
        store_art.feature(shots / language, FEATURE, out / language / "feature-1024x500.png")
    launcher = Path(argv[3]) if len(argv) == 4 else out / "launcher-icon-1024.png"
    store_art.icon(shots, ICON_FRAME, ICON_CROP, launcher, out / "icon-512.png")
    adaptive(launcher)
    store_art.report(out, out)
    if len(argv) == 4:
        store_art.report(launcher.parent, launcher.parent)


if __name__ == "__main__":
    main(sys.argv)
