"""The game's type: Baloo 2 ExtraBold (decision D1; licence register in docs/licencas.md).

github.com/google/fonts (folder ofl/baloo2, the fixed commit below) ships only the variable font Baloo2[wght].ttf
(weight 400-800). This script refuses any download whose SHA-256 is not the registered one, pins the weight axis at 800
with fontTools' instancer and writes the static font and the licence side by side. The output carries the source's own
timestamps, so the same input gives the same bytes on every run (a modified version, which the SIL OFL 1.1 allows; the
font has no Reserved Font Name).

Usage (PowerShell, from the repository root; Python 3 with fontTools 4.59):
  py -3 -I Tools/fonts/baloo2_extrabold.py <download folder> Assets/IdleRecycling/Fonts
Download (fixed commit):
  https://raw.githubusercontent.com/google/fonts/<COMMIT>/ofl/baloo2/Baloo2%5Bwght%5D.ttf
  https://raw.githubusercontent.com/google/fonts/<COMMIT>/ofl/baloo2/OFL.txt
"""

import hashlib
import shutil
import sys
from pathlib import Path

COMMIT = "c13390277dfb1fcc7415d84ef7ef9cfc1e52f8c1"
VARIABLE = "Baloo2[wght].ttf"
LICENCE = "OFL.txt"
EXPECTED = {
    VARIABLE: "d47a6852548059b1db49a1319d06d499d546c3fa2237cf9eee9c43c8abb025c2",
    LICENCE: "ad09b05dc8bc678c9daf7c4c5f7ef1f55e5726127f4330b2e98e40b9dffcb860",
}
FONTTOOLS = "4.59"
WEIGHT = 800
FONT_OUT = "Baloo2-ExtraBold.ttf"
LICENCE_OUT = "Baloo2-OFL.txt"


def sha256(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main(args):
    if len(args) != 2:
        print(__doc__)
        return 2
    source, target = Path(args[0]), Path(args[1])
    if not source.is_dir() or not target.is_dir():
        print("both folders must exist")
        return 2
    for name, expected in EXPECTED.items():
        path = source / name
        if not path.is_file() or sha256(path) != expected:
            print(f"{name}: missing, or not the file of google/fonts {COMMIT}")
            return 1

    import fontTools
    from fontTools.ttLib import TTFont
    from fontTools.varLib import instancer

    if not fontTools.version.startswith(FONTTOOLS):
        print(f"fontTools {FONTTOOLS} is pinned; this is {fontTools.version}")
        return 1
    variable = TTFont(str(source / VARIABLE))
    static = instancer.instantiateVariableFont(variable, {"wght": WEIGHT}, updateFontNames=True)
    static["head"].created = variable["head"].created
    static["head"].modified = variable["head"].created
    static.recalcTimestamp = False
    static.save(str(target / FONT_OUT))
    shutil.copyfile(source / LICENCE, target / LICENCE_OUT)
    for name in (FONT_OUT, LICENCE_OUT):
        print(f"{name} sha256 {sha256(target / name)}")
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
