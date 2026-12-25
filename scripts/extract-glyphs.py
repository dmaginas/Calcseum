"""Writes the letters on the HP-35 as paths for the web version, so that the site needs no font file.

Usage: uv run --no-project --with fonttools scripts/extract-glyphs.py
It reads the two fonts of the desktop app and writes *.glyphs.ts with their licences into web/models/hp-35.
Run it again after a change of the labels: a letter that is missing there is an error in the browser tests.
"""
import shutil
from pathlib import Path

from fontTools.misc.transform import Transform
from fontTools.pens.svgPathPen import SVGPathPen
from fontTools.pens.transformPen import TransformPen
from fontTools.ttLib import TTFont

ROOT = Path(__file__).resolve().parent.parent
FONTS = ROOT / "src" / "Calcseum.Hp35.Plugin" / "Assets" / "Fonts"
TARGET = ROOT / "web" / "models" / "hp-35"

LABELS = "CALCSEUM 35 OFF ON log ln CLR arc sin cos tan 1/ R STO RCL ENTER CH S E EX CL 0123456789"
FORMULAS = "xyeπ"


def extract(name, font_file, licence_file, characters):
    font = TTFont(FONTS / font_file)  # A variable font gives its default: the normal weight.
    names = font.getBestCmap()
    glyphs = font.getGlyphSet()
    lines = []
    for character in sorted(set(characters)):
        glyph = glyphs[names[ord(character)]]
        pen = SVGPathPen(glyphs)
        glyph.draw(TransformPen(pen, Transform(1, 0, 0, -1, 0, 0)))  # In SVG, y goes down.
        lines.append(f"    '{character}': {{ width: {glyph.width}, path: '{pen.getCommands()}' }},")

    text = "\n".join([
        f"/** Letters of the font {name}, written by scripts/extract-glyphs.py. Do not edit. */",
        f"export const {name.lower()} = {{",
        f"  unitsPerEm: {font['head'].unitsPerEm},",
        "  glyphs: {",
        *lines,
        "  },",
        "};",
        "",
    ])
    (TARGET / f"{name.lower()}.glyphs.ts").write_text(text, encoding="utf-8", newline="\n")
    shutil.copyfile(FONTS / licence_file, TARGET / f"{name.lower()}.glyphs.licence.txt")


extract("Arimo", "Arimo-Variable.ttf", "Arimo-OFL.txt", LABELS)
extract("Tinos", "Tinos-Italic.ttf", "Tinos-OFL.txt", FORMULAS)
