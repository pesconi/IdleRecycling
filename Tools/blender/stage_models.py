"""The game's models of the stage scene (IR.3): the approved models of the art sheet (D1, ficha_models.py), written as game
data in the kit's simple-mesh format (kit Tools~/blender/simple_mesh.py) into Tools/blender/out/. The shapes are the sheet's
own builders, unchanged: what the user approved is what the game draws. The Editor reads the data with the kit's
SimpleMeshData, checks its hash against these scripts and the triangle budget of every model (StageModels.cs).

Run (Git Bash, from the repository root):
  ../studiokit/com.jungledegree.studiokit/Tools~/blender/run.sh Tools/blender/stage_models.py Tools/blender/out "[stage]"
Commit this script, the scripts it imports and the JSON together: the validator refuses one without the other.
"""

import os
import sys

import bpy

HERE = os.path.dirname(os.path.abspath(__file__))
KIT = os.path.normpath(os.path.join(HERE, "..", "..", "..", "studiokit", "com.jungledegree.studiokit", "Tools~", "blender"))
sys.path.insert(0, KIT)
sys.path.insert(0, HERE)
import simple_mesh  # noqa: E402
import ficha_models as f  # noqa: E402
import ir_geometry as g  # noqa: E402
from ir_geometry import Shape, xform, rbox, blob, sphere  # noqa: E402

BLENDER = "5.3"
OUT = os.path.join(HERE, "out")
LEVEL = "stage"


def item(kind):
    """One item of the line on its own (the sheet shows them in a row): it lies on the belt or falls into the funnel."""
    pal = f.Palette()
    j = f.junk_pal(pal)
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
    else:
        raise ValueError(kind)
    return s, pal, {"height": 0.35}


def bale():
    """The bale the press makes, on its own (it waits beside the press to be sold)."""
    pal = f.Palette()
    c = f.machine_pal(pal, 0)
    s = Shape()
    f.bale(s, c, (0, 0, 0), 1.0)
    return s, pal, {"height": 0.46}


# The stage of the first lot: the line in its level-1 models (wood with metal straps), the villain full and angry, the
# lot's ground and props, the items and the bale.
MODELS = {
    "montao_angry": lambda: f.villain_heap("angry"),
    "funnel_1": lambda: f.funnel(0),
    "belt_1": lambda: f.belt(0),
    "crusher_1": lambda: f.crusher(0),
    "press_1": lambda: f.press(0),
    "bale": bale,
    "ground_lot1": lambda: f.ground("before"),
    "scenery_lot1": lambda: f.scenery("before"),
}
for _kind in ("bottle", "can", "box", "bag", "tire"):
    MODELS[f"item_{_kind}"] = (lambda k=_kind: item(k))


def main():
    if not bpy.app.version_string.startswith(BLENDER):
        raise SystemExit(f"Blender {BLENDER} is pinned; this is {bpy.app.version_string}")
    os.makedirs(OUT, exist_ok=True)
    scripts = [os.path.join(HERE, name) for name in ("stage_models.py", "ficha_models.py", "ir_geometry.py")]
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
