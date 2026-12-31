"""Writes the hints of the practice questions into the quizzes from tools/hints/*.txt.

    python -I -X utf8 tools/add_hints.py [--check] [mNN ...]

A file has a line "quiz-file q-id" for each question (m2-central q1), then "- option :: reason" for two of its wrong options, with the
option's words exactly as in the quiz. A hint says why that option is wrong and never gives the answer.
"""
import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
QUIZZES = ROOT / "content/egn3443/quizzes"
only = [a for a in sys.argv[1:] if not a.startswith("-")]
hints, at, faults = {}, None, []
for file in sorted((ROOT / "tools/hints").glob("*.txt")):
    if only and file.stem not in only:
        continue
    for line in file.read_text(encoding="utf-8").splitlines():
        if not line.strip() or line.startswith("#"):
            continue
        if line.startswith("- "):
            option, _, why = line[2:].partition(" :: ")
            hints[at].append((option.strip(), why.strip()))
        else:
            at = tuple(line.split())
            hints[at] = []

changed = 0
for name in sorted({q for q, _ in hints}):
    path = QUIZZES / f"{name}.json"
    raw = path.read_bytes().decode("utf-8")
    text = raw.replace("\r\n", "\n")
    quiz = json.loads(text)
    for (_, qid), said in ((k, v) for k, v in hints.items() if k[0] == name):
        q = next((q for q in quiz["questions"] if q["id"] == qid), None)
        if q is None:
            faults.append(f"{name} {qid}: no such question")
            continue
        row = [""] * len(q["options"])
        for option, why in said:
            if option not in q["options"]:
                faults.append(f"{name} {qid}: no option {option!r}")
            elif q["options"].index(option) in q["correct"]:
                faults.append(f"{name} {qid}: {option!r} is the right answer")
            else:
                row[q["options"].index(option)] = why
        most = min(2, len(q["options"]) - 2)
        if sum(map(bool, row)) != most:
            faults.append(f"{name} {qid}: {sum(map(bool, row))} hints, wanted {most}")
        line = '      "hints": ' + json.dumps(row, ensure_ascii=False) + ","
        start = text.index(f'"id": "{qid}"')
        end = text.find('"id": "', start + 5)
        block = text[start:end if end > 0 else len(text)]
        block = re.sub(r'\n      "hints": \[.*?\],(?=\n)', "", block)
        new = re.sub(r'(\n      "correct": \[[^\]]*\],)', lambda m: m.group(1) + "\n" + line, block, count=1)
        if new == block:
            faults.append(f"{name} {qid}: found no place for the hints")
        text = text[:start] + new + (text[end:] if end > 0 else "")
        changed += 1
    json.loads(text)
    if "--check" not in sys.argv and not faults:
        path.write_bytes(text.replace("\n", "\r\n" if "\r\n" in raw else "\n").encode("utf-8"))
if faults:
    raise SystemExit("\n".join(faults))
print(changed, "questions have hints")
