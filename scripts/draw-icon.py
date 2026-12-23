"""Draws the icon of the app: a pocket calculator whose keys are the arches of an amphitheatre (calculator + museum).

Usage: uv run --no-project --with pillow scripts/draw-icon.py
It writes calcseum.png, calcseum.ico, and calcseum.icns into src/Calcseum.App/Assets. The drawing is our own work.
"""
import io
import struct
from pathlib import Path

from PIL import Image, ImageDraw

ASSETS = Path(__file__).resolve().parent.parent / "src" / "Calcseum.App" / "Assets"
ICO_SIZES = [16, 20, 24, 32, 40, 48, 64, 128, 256]
ICNS_TYPES = {"icp4": 16, "icp5": 32, "ic07": 128, "ic08": 256, "ic09": 512, "ic10": 1024, "ic11": 32, "ic12": 64,
              "ic13": 256, "ic14": 512}

# The dark outline shows on a light taskbar, the light case on a dark one.
OUTLINE = "#2A2430"
CASE = "#F3E4C8"
DISPLAY = "#3B0E14"
DIGIT = "#FF4B3A"
ARCH = "#C4532F"
SHADE = "#DCC59C"


def draw(size):
    """The picture in one size: drawn larger and scaled down, so that the edges are smooth."""
    small = size <= 24
    grid = 16 if small else 512
    factor = max(1, -(-2048 // size)) * size / grid
    image = Image.new("RGBA", (round(grid * factor),) * 2)
    pen = ImageDraw.Draw(image)

    def box(x1, y1, x2, y2, radius, colour, corners=(True, True, True, True)):
        area = [round(x1 * factor), round(y1 * factor), round(x2 * factor) - 1, round(y2 * factor) - 1]
        pen.rounded_rectangle(area, radius * factor, colour, corners=corners)

    if small:  # Whole pixels at 16: no digit, and two rows instead of three.
        box(2, 0, 14, 16, 2.5, OUTLINE)
        box(3, 1, 13, 15, 1.5, CASE)
        box(4, 2, 12, 6, 0.5, DISPLAY)
        box(9, 3, 11, 5, 0, DIGIT)
        for y in (7, 11):
            for x in (4, 7, 10):
                box(x, y, x + 2, y + 3, 1, ARCH, (True, True, False, False))
    else:
        box(64, 16, 448, 496, 68, OUTLINE)
        box(88, 40, 424, 472, 46, CASE)
        box(120, 72, 392, 172, 16, DISPLAY)
        # The digit 0 of seven segments, and its decimal point
        box(296, 90, 344, 154, 12, DIGIT)
        box(310, 104, 330, 140, 3, DISPLAY)
        box(356, 140, 370, 154, 4, DIGIT)
        for y in (196, 284, 372):
            for x in (120, 219, 318):
                box(x, y, x + 74, y + 66, 37, ARCH, (True, True, False, False))
            box(112, y + 66, 400, y + 76, 5, SHADE)  # The floor on which the arches stand

    return image.resize((size, size), Image.Resampling.BOX)


def png(size):
    stream = io.BytesIO()
    draw(size).save(stream, "PNG", optimize=True)
    return stream.getvalue()


def write_ico(path):
    pictures = [(size, png(size)) for size in ICO_SIZES]
    offset = 6 + 16 * len(pictures)
    head = struct.pack("<HHH", 0, 1, len(pictures))
    for size, data in pictures:
        head += struct.pack("<BBBBHHII", size % 256, size % 256, 0, 0, 1, 32, len(data), offset)
        offset += len(data)
    path.write_bytes(head + b"".join(data for _, data in pictures))


def write_icns(path):
    parts = b""
    for name, size in ICNS_TYPES.items():
        data = png(size)
        parts += name.encode() + struct.pack(">I", 8 + len(data)) + data
    path.write_bytes(b"icns" + struct.pack(">I", 8 + len(parts)) + parts)


if __name__ == "__main__":
    (ASSETS / "calcseum.png").write_bytes(png(512))
    write_ico(ASSETS / "calcseum.ico")
    write_icns(ASSETS / "calcseum.icns")
