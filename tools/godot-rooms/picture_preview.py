"""Labelled sheets of Rebirth's pictures, and what names a picture, for looking into a problem (#4748).

    python tools/godot-rooms/picture_preview.py sheets <output> [<folder> ...]
    python tools/godot-rooms/picture_preview.py where <picture>

`sheets` writes, for every folder of godot/assets holding pictures (or only the folders given, each with every folder
beneath it, as paths under godot/assets such as enemies/alcoon), one sheet of every picture lying in it at
<output>/<folder>.png: each picture enlarged by a whole number, boxed, with its file's name beneath it, packed in rows in
the order of their names, so a picture's front part, emission map, map of regions and other companions follow it.
Clear pixels show as a checkerboard. A sheet taller than PAGE_HEIGHT goes on over further pages, <folder>.2.png and on.
<output> must not exist: sheets are never mixed with older ones.

`where` prints every file that names a picture, given as its path under godot/assets: the asset files and the
project's scenes and scripts, a name with a part in braces (a timeline's {direction}) matching any one folder or name.

Neither writes anything under godot/; nothing of the game reads a sheet. The Classic counterpart is the debug runner's
picture-preview and picture-tag (#1639).
"""
from __future__ import annotations

import os
import re
import sys

from PIL import Image, ImageDraw, ImageFont

GODOT = os.path.normpath(os.path.join(os.path.dirname(__file__), '..', '..', 'godot'))
ASSETS = os.path.join(GODOT, 'assets')

SCALE = 2
"""The whole number every picture is enlarged by."""

ROW_WIDTH = 2048
"""The widest a row grows before the next starts, in sheet pixels; a single wider cell has a row to itself."""

PAGE_HEIGHT = 4096
"""The tallest a page grows before the next starts, in sheet pixels; a single taller row has a page to itself."""

SPACING = 6
"""The space between neighbouring cells, and about the sheet's edge, in sheet pixels."""

LABEL_SIZE = 12
"""The size of a label's letters."""

BACKGROUND = (0x30, 0x30, 0x30, 0xFF)
CHECKER = ((0x58, 0x58, 0x58, 0xFF), (0x70, 0x70, 0x70, 0xFF))
BOX = (0x00, 0xFF, 0x00, 0xFF)
STRIP = (0x00, 0x00, 0x00, 0xFF)
TEXT = (0xFF, 0xFF, 0xFF, 0xFF)

NAMED = re.compile(r'"([a-z0-9_{}]+(?:/[a-z0-9_{}.]+)+\.png)"')
"""A picture named in a file: a quoted path under godot/assets ending .png."""


_checker = Image.new('RGBA', (0, 0))


def checkerboard(width: int, height: int) -> Image.Image:
    """The checkerboard clear pixels show, width by height, cut from one board grown as a larger one is asked for."""
    global _checker
    if width > _checker.width or height > _checker.height:
        square = 4 * SCALE
        grown = (max(width, _checker.width, 512), max(height, _checker.height, 512))
        _checker = Image.new('RGBA', grown, CHECKER[0])
        draw = ImageDraw.Draw(_checker)
        for y in range(0, grown[1], square):
            for x in range((y // square) % 2 * square, grown[0], 2 * square):
                draw.rectangle((x, y, x + square - 1, y + square - 1), fill=CHECKER[1])
    return _checker.crop((0, 0, width, height))


class Cell:
    """One picture as a sheet shows it: enlarged, boxed, its name beneath."""

    def __init__(self, path: str, font: ImageFont.ImageFont | ImageFont.FreeTypeFont) -> None:
        self.name = os.path.basename(path)
        with Image.open(path) as source:
            picture = source.convert('RGBA')
        self.picture = picture.resize((picture.width * SCALE, picture.height * SCALE), Image.Resampling.NEAREST)
        left, top, right, bottom = font.getbbox(self.name)
        self.label_width = right - left
        self.label_height = bottom
        self.width = max(self.picture.width + 2, self.label_width + 4)
        self.height = self.picture.height + 2 + self.label_height + 4

    def draw(self, sheet: Image.Image, draw: ImageDraw.ImageDraw, x: int, y: int,
             font: ImageFont.ImageFont | ImageFont.FreeTypeFont) -> None:
        inner_x = x + 1
        inner_y = y + 1
        width, height = self.picture.size
        checker = checkerboard(width, height)
        checker.alpha_composite(self.picture)
        sheet.paste(checker, (inner_x, inner_y))
        draw.rectangle((x, y, x + width + 1, y + height + 1), outline=BOX)
        strip_top = y + height + 2
        draw.rectangle((x, strip_top, x + self.width - 1, strip_top + self.label_height + 3), fill=STRIP)
        draw.text((x + 2, strip_top + 1), self.name, font=font, fill=TEXT)


def folders_under(start: str) -> list[str]:
    """Every folder at or beneath start holding a picture, as paths under godot/assets, in order."""
    found = []
    for folder, children, names in os.walk(start):
        children.sort()
        if any(name.endswith('.png') for name in names):
            found.append(os.path.relpath(folder, ASSETS).replace(os.sep, '/'))
    return found


def pack(cells: list[Cell]) -> list[list[tuple[int, int, list[Cell]]]]:
    """The cells laid out in rows and the rows in pages: each page a list of (row top, row height, row's cells)."""
    rows: list[list[Cell]] = []
    row: list[Cell] = []
    width = SPACING
    for cell in cells:
        if row and width + cell.width + SPACING > ROW_WIDTH:
            rows.append(row)
            row, width = [], SPACING
        row.append(cell)
        width += cell.width + SPACING
    if row:
        rows.append(row)
    pages: list[list[tuple[int, int, list[Cell]]]] = []
    page: list[tuple[int, int, list[Cell]]] = []
    top = SPACING
    for row in rows:
        height = max(cell.height for cell in row)
        if page and top + height + SPACING > PAGE_HEIGHT:
            pages.append(page)
            page, top = [], SPACING
        page.append((top, height, row))
        top += height + SPACING
    if page:
        pages.append(page)
    return pages


def write_sheets(output: str, folders: list[str]) -> None:
    if os.path.exists(output):
        raise FileExistsError(f'{output} already exists; sheets are never mixed with older ones.')
    font = ImageFont.load_default(size=LABEL_SIZE)
    chosen: list[str] = []
    for given in folders or ['']:
        start = os.path.normpath(os.path.join(ASSETS, given))
        if not os.path.isdir(start):
            raise FileNotFoundError(f'{given} is not a folder of godot/assets ({start}).')
        chosen += [folder for folder in folders_under(start) if folder not in chosen]
    if not chosen:
        raise FileNotFoundError(f'No pictures under {", ".join(folders) or "godot/assets"}.')
    sheet_count = 0
    picture_count = 0
    for folder in chosen:
        here = os.path.join(ASSETS, folder)
        names = sorted(name for name in os.listdir(here) if name.endswith('.png'))
        cells = [Cell(os.path.join(here, name), font) for name in names]
        pages = pack(cells)
        for number, page in enumerate(pages, start=1):
            width = max(SPACING + sum(cell.width + SPACING for cell in row) for _, _, row in page)
            height = page[-1][0] + page[-1][1] + SPACING
            sheet = Image.new('RGBA', (width, height), BACKGROUND)
            draw = ImageDraw.Draw(sheet)
            for top, _, row in page:
                x = SPACING
                for cell in row:
                    cell.draw(sheet, draw, x, top, font)
                    x += cell.width + SPACING
            stem = folder if folder != '.' else 'assets'
            path = os.path.join(output, *stem.split('/')) + ('' if number == 1 else f'.{number}') + '.png'
            os.makedirs(os.path.dirname(path), exist_ok=True)
            sheet.save(path)
            sheet_count += 1
        picture_count += len(cells)
        print(f'{folder}: {len(cells)} pictures, {len(pages)} page(s)')
    print(f'Wrote {sheet_count} sheets of {picture_count} pictures into {os.path.abspath(output)}')


def naming_files() -> list[str]:
    """The files that can name a picture: the asset files, and the project's scenes, resources and scripts."""
    found = []
    for folder, children, names in os.walk(GODOT):
        children[:] = sorted(child for child in children if child != '.godot')
        in_assets = os.path.commonpath([folder, ASSETS]) == ASSETS
        for name in sorted(names):
            if name.endswith('.json') if in_assets else name.endswith(('.cs', '.tscn', '.tres')):
                found.append(os.path.join(folder, name))
    return found


def as_pattern(named: str) -> re.Pattern[str]:
    """A named path as a pattern, each part in braces standing for any one folder or name."""
    return re.compile(''.join('[^/]+' if part.startswith('{') else re.escape(part) for part in re.split(r'(\{[^}]*\})', named)) + r'\Z')


def where(picture: str) -> None:
    picture = picture.replace('\\', '/').removeprefix('godot/').removeprefix('assets/')
    if not os.path.isfile(os.path.join(ASSETS, picture)):
        raise FileNotFoundError(f'{picture} is not a picture under godot/assets.')
    hits = 0
    for path in naming_files():
        with open(path, encoding='utf-8-sig') as source:
            for number, line in enumerate(source, start=1):
                for named in NAMED.findall(line):
                    if as_pattern(named).match(picture):
                        print(f'{os.path.relpath(path, GODOT)}:{number}: {named}')
                        hits += 1
    print(f'{hits} file line(s) name {picture}')


def main(arguments: list[str]) -> int:
    if len(arguments) >= 2 and arguments[0] == 'sheets':
        write_sheets(arguments[1], arguments[2:])
        return 0
    if len(arguments) == 2 and arguments[0] == 'where':
        where(arguments[1])
        return 0
    print(__doc__, file=sys.stderr)
    return 2


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
