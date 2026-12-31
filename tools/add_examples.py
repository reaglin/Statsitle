"""Writes each term's "Example:" line into the glossary from tools/examples/*.txt ("Term :: sentence" per line).

    python -I -X utf8 tools/add_examples.py          writes them; a term that has one gets the new sentence
"""
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
GLOSSARY = ROOT / "content/egn3443/glossary.md"

wanted = {}
for file in sorted((ROOT / "tools/examples").glob("*.txt")):
    for line in file.read_text(encoding="utf-8").splitlines():
        if line.strip() and not line.startswith("#"):
            term, sentence = (part.strip() for part in line.split(" :: ", 1))
            if term in wanted:
                raise SystemExit(f"{file.name}: {term} has an example already")
            wanted[term] = sentence

raw = GLOSSARY.read_bytes().decode("utf-8")
newline = "\r\n" if "\r\n" in raw else "\n"
parts = re.split(r"\n(?=## )", raw.replace("\r\n", "\n"))
for i, part in enumerate(parts):
    term = part.split("\n", 1)[0][3:].strip()
    if part.startswith("## ") and term in wanted:
        body = re.sub(r"\n+Example: [^\n]*", "", part).rstrip("\n")
        body, _, after = body.partition("\n\nPicture: ")   # the picture's line comes last
        parts[i] = f"{body}\n\nExample: {wanted.pop(term)}\n" + (f"\nPicture: {after}\n" if after else "")
if wanted:
    raise SystemExit("not in the glossary: " + ", ".join(wanted))
GLOSSARY.write_bytes("\n".join(parts).replace("\n", newline).encode("utf-8"))
print(sum("\nExample: " in p for p in parts), "of", len(parts) - 1, "terms have an example")
