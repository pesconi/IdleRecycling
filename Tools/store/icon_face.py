"""Version A of the icon (IR.8e): the Bibopzi's face, close, rendered by the kit's own figure code (no stand-in shapes).

Run (Git Bash, from the repository root):
  "/c/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup -P Tools/store/icon_face.py -- <out folder> [hat]
Writes <out>/face_<hat>.png, 2048 x 2048 with a clear ground: the head of the figure in the crew's paints (body orange
#FF8A2B, accent #2E4A7A, the game's), the same toon materials, ink outline and sun as the shop portraits. Default hat: none
(base). store_icon.py puts the ground behind it and writes every size.
"""
import os
import sys

STUDIO = os.environ.get("STUDIOKIT_CAST_BLENDER", os.path.abspath(
    os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "..", "studiokit",
                 "com.jungledegree.studiocast", "Tools~", "blender")))
sys.path.insert(0, STUDIO)
import bibopzi_figurinhas as F  # noqa: E402  (its main block only runs as a script)
from mathutils import Vector  # noqa: E402

K = F.K
K.PAINTS["rosa"] = K.hexc("ff8a2b")
K.ACCENT = K.hexc("2e4a7a")

ARGS = sys.argv[sys.argv.index("--") + 1:]
OUT = ARGS[0]
HAT = ARGS[1] if len(ARGS) > 1 else "base"
# (camera position, sun from, ortho scale): a little off the front, the head filling the frame.
F.VIEWS["face"] = ((-1.1, -7.0, 2.0), (-3, -4, 6), 1.5 if HAT == "base" else 1.85)
F.AIM = Vector((0, 0, 1.86 if HAT == "base" else 1.95))
os.makedirs(OUT, exist_ok=True)
F.render(os.path.join(OUT, f"face_{HAT}.png"), "face", "stand", "rosa", HAT, size=(2048, 2048))
