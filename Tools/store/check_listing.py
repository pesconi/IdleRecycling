"""Checks the store listings in docs/loja/ficha against Google Play's limits and the studio's word lists, with the kit's
listing_check. Exit 1 on any problem.

    py -3.13 -X utf8 Tools/store/check_listing.py
"""
import os
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent.parent
sys.path.insert(0, os.environ.get("STUDIOKIT_STORE") or str(
    ROOT.parent / "studiokit" / "com.jungledegree.studiokit" / "Tools~" / "store"))
import listing_check  # noqa: E402

if __name__ == "__main__":
    sys.exit(1 if listing_check.check(ROOT / "docs" / "loja" / "ficha") else 0)
