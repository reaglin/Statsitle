"""Puts the glossary's drawings and paintings into the book (Learning Core 4, "Picture:" lines).

    python tools/add_drawings.py <content folder> <pictures folder> [extra.txt]

The pictures folder holds the PNG files and DRAWINGS-1-REPORT.md, whose table gives each file, the terms it serves and its words. extra.txt has
more lines, "Term; Term :: file :: words :: credit". A term keeps one picture. Each picture is copied to images/term-<file>.png.
Check every picture against its terms' definitions first. Run it again after a change."""
import re
import sys
from pathlib import Path

from PIL import Image

CREDIT = "Drawn by a program from calculated values"


def rows(folder, extra):
    for line in (folder / "DRAWINGS-1-REPORT.md").read_text(encoding="utf-8").splitlines():
        if re.match(r"\| *\d+ *\|", line):
            _, _, file, terms, words, *_ = [c.strip() for c in line.split("|")]
            yield [t.strip() for t in terms.split(",")], re.search(r"([\w-]+)\.png", file)[1], words.replace("`", ""), CREDIT
    if extra:
        for line in Path(extra).read_text(encoding="utf-8").splitlines():
            if line.strip():
                terms, file, words, credit = [c.strip() for c in line.split("::")]
                yield [t.strip() for t in terms.split(";")], file, words, credit


def main(content, folder, extra=None):
    content, folder = Path(content), Path(folder)
    glossary = content / "glossary.md"
    head, *blocks = re.split(r"^(?=## )", glossary.read_text(encoding="utf-8"), flags=re.M)
    index = {b.split("\n", 1)[0][3:].strip().lower(): i for i, b in enumerate(blocks)}
    missing, done, had = [], 0, set()
    for terms, file, words, credit in rows(folder, extra):
        words = words.replace(";", ",")
        for term in terms:
            i = index.get(term.lower())
            if i is None:
                missing.append(f"{term} ({file})")
                continue
            if i in had:   # its first picture stays
                continue
            had.add(i)
            block = re.sub(r"\n+Picture:.*", "", blocks[i].rstrip("\n"))
            blocks[i] = f"{block}\n\nPicture: term-{file}; says {words}; credit {credit}\n\n"
            done += 1
        picture = Image.open(folder / f"{file}.png").convert("RGB")
        picture.thumbnail((1200, 800), Image.LANCZOS)
        picture.save(content / "images" / f"term-{file}.png", optimize=True)
    glossary.write_text((head + "".join(blocks)).rstrip("\n") + "\n", encoding="utf-8", newline="\n")
    print(f"{done} terms have a picture. Not in the glossary: {missing or 'none'}")


if __name__ == "__main__":
    main(*sys.argv[1:])
