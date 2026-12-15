"""The Play graphics of the game (IR.7, IR.8), only from frames the game drew (StageShots' capture), through the kit's
store_art (studiokit Tools~/store): the phone screenshots and the feature graphic in each language, and the icon. Needs
Pillow.

    py -3.13 -I Tools/store/store_graphics.py <shots folder> <output folder>

<shots folder> is StageShots' output (-idleRecyclingShots, default C:\\temp\\idlerecycling\\shots): one folder per
language (en, pt: decision D3), each with the HUD's words in its language. The output gets a folder per language with its screenshots and feature graphic (for the store's en-US and pt-BR
pages) and icon-512.png (the project's LauncherIcon.png, C1, reduced) at its top; it stays outside the repository.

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
from PIL import Image  # noqa: E402

# The languages of the game and of its store pages (D3).
LANGUAGES = ("en", "pt")

# The store's order (D2: the Bibopzis first): the crew in straw hats at work on the dump's line, a tantrum, the beach and the scrapyard, a park revealed, the worlds
# menu and the hats. Frames are StageShots' poses at the store's 16:9 shape.
SCREENSHOTS = [
    ("01-equipe", "chapeus-16x9"),
    ("02-birra", "birra-16x9"),
    ("03-praia", "praia-meio-16x9"),
    ("04-ferro-velho", "ferro-sucata-16x9"),
    ("05-parque", "praia-loja-16x9"),
    ("06-mundos", "mundos-16x9"),
    ("07-chapeus", "loja-chapeus-16x9"),
    ("08-album", "album-pintura-16x9"),
]

# The feature graphic: the beach's revealed park, the lot with its villain (a double-size crop, so it stays sharp).
FEATURE = "praia-loja-crop-lot"

# The icon is the applied launcher icon (C1, IR.8e: Tools/store/icon_c.py writes it and its adaptive layers into the project);
# the store's 512 px icon is that same picture, so app and store never differ.
LAUNCHER_ICON = HERE.parent.parent / "Assets" / "IdleRecycling" / "Store" / "LauncherIcon.png"


def main(argv):
    if len(argv) != 3:
        raise SystemExit(__doc__)
    shots, out = Path(argv[1]), Path(argv[2])
    if not shots.is_dir():
        raise SystemExit(f"no shots folder {shots}")
    for language in LANGUAGES:
        if not (shots / language).is_dir():
            raise SystemExit(f"no {language} shots in {shots}")
        store_art.screenshots(shots / language, out / language / "screenshots", SCREENSHOTS)
        store_art.feature(shots / language, FEATURE, out / language / "feature-1024x500.png")
    if not LAUNCHER_ICON.is_file():
        raise SystemExit(f"no launcher icon {LAUNCHER_ICON}")
    icon = Image.open(LAUNCHER_ICON).convert("RGB")
    out.mkdir(parents=True, exist_ok=True)
    icon.resize((512, 512), Image.LANCZOS).save(out / "icon-512.png", optimize=True)
    store_art.report(out, out)


if __name__ == "__main__":
    main(sys.argv)
