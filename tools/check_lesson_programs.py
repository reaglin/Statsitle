"""Runs every Python program in a module's lessons and compares what it prints with the output on the page.

    python -B -X utf8 tools/check_lesson_programs.py 17            compares; a difference is an error
    python -B -X utf8 tools/check_lesson_programs.py 17 --write    writes the output into the page

Needs numpy and scipy (the PythonPlus runtime has them). A program is a ```python block followed by its output in a ```text block;
--write also fills a line "@@OUT". A block with no output (data to copy) is only run.
"""
import contextlib
import io
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1] / "content/egn3443/modules"
number, write = int(sys.argv[1]), "--write" in sys.argv
BLOCK = re.compile(r"```python\n(.*?)\n```(?:\n\n(@@OUT|```text\n(.*?)\n```))?", re.S)
faults, ran = 0, 0
for page in sorted(next(ROOT.glob(f"{number:02}-*")).glob("*.md")):
    raw = page.read_bytes().decode("utf-8")
    text = raw.replace("\r\n", "\n")

    def run(m):
        global faults, ran
        said = io.StringIO()
        with contextlib.redirect_stdout(said):
            exec(compile(m[1], page.name, "exec"), {"__name__": "__main__"})
        ran += 1
        printed = "\n".join(line.rstrip() for line in said.getvalue().rstrip("\n").split("\n"))
        if m[2] is None:
            if printed:
                faults += 1
                print(f"{page.name}: a program prints something the page does not show")
            return m[0]
        if m[2] == "@@OUT" or m[3] != printed:
            if not write:
                faults += 1
                print(f"{page.name}: the page says\n{m[3]}\nand the program prints\n{printed}\n")
            return f"```python\n{m[1]}\n```\n\n```text\n{printed}\n```"
        return m[0]

    new = BLOCK.sub(run, text)
    if write and new != text:
        page.write_bytes(new.replace("\n", "\r\n" if "\r\n" in raw else "\n").encode("utf-8"))
print(ran, "programs run,", faults, "faults")
sys.exit(1 if faults else 0)
