"""The privacy page of the game (IR.9), made from docs/loja/privacidade.md by the kit's privacy_page, so the published page
and the reviewed text never drift apart: docs/loja/site/junk-to-park/privacy/index.html, one self-contained file. The user
copies the junk-to-park folder to the root of the studio's site (the address is GameIdentity.PrivacyPolicyUrl).

    py -3.13 Tools/store/privacy.py [--check]    (--check fails while a field is left to fill)
"""
import os
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent.parent
sys.path.insert(0, os.environ.get("STUDIOKIT_STORE") or str(
    ROOT.parent / "studiokit" / "com.jungledegree.studiokit" / "Tools~" / "store"))
import privacy_page  # noqa: E402

LOJA = ROOT / "docs" / "loja"
# anchor, language, section title in the Markdown, link text, heading on the page (the first is the page's language)
SECTIONS = (("en", "en", "English", "English", "English"),
            ("pt", "pt", "Português", "Português", "Português — Política de privacidade"))

if __name__ == "__main__":
    sys.exit(privacy_page.build(LOJA / "privacidade.md", LOJA / "site" / "junk-to-park" / "privacy" / "index.html",
                                "Junk to Park — Privacy Policy", "Jungle Degree · Junk to Park", SECTIONS,
                                bare_links=("www.cnpd.pt",), check="--check" in sys.argv, shown_from=ROOT))
