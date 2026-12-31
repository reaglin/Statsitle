"""Gives each lesson its "terms:" (the glossary's terms it teaches), so each module has a Glossary of its own (Learning Core 4).

A lesson teaches a term it sets in bold or names in a heading; a term no lesson does that for goes to the first lesson that uses it.
    python -I -X utf8 tools/item_terms.py      writes them; safe to run again after a lesson or the glossary changes
"""
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1] / "content/egn3443"
glossary = (ROOT / "glossary.md").read_text(encoding="utf-8")
forms, names = {}, []
for part in re.split(r"\n(?=## )", glossary)[1:]:
    name = part.split("\n")[0][3:].strip()
    names.append(name)
    also = re.search(r"^Also: (.*)$", part, re.M)
    for form in [name] + ([a.strip() for a in also[1].split(",")] if also else []):
        forms[form.lower()] = name


def term(words):
    words = re.sub(r"\s*\(.*\)$", "", words.lower().strip(" .:,;"))
    return forms.get(words) or forms.get(words.removesuffix("s"))


# words a heading uses in their everyday (or another field's) sense: these terms need the bold
BOLD_ONLY = {"Sample", "Statistic", "Regression", "Weighting", "Reliability", "Resolution", "Alias", "Validity", "Sensitivity", "Benchmark"}
# "Reliability" is a measure's consistency in this glossary, not a component's life
NOT_HERE = {"Reliability": ("01-", "05-", "13-", "16-", "17-", "19-"),
            "Hazard": ("21-",), "Stationarity": ("15-",)}   # natural hazards; the stationary point of a surface
# terms whose glossary name is not how a lesson writes them
TAUGHT_IN = {
    "Power of a test": "08-hypothesis/06-errors.md", "Beta (finance)": "20-business-economics/05-asset-pricing.md",
    "Precision (classification)": "23-data-science/02-classification.md", "Recall (classification)": "23-data-science/02-classification.md",
    "Prior probability": "03-probability/05-interpreting.md",
}

lessons, own = [], {}
for file in sorted(ROOT.glob("modules/*/[0-9]*.md")):
    text = file.read_bytes().decode("utf-8").replace("\r\n", "\n")
    if re.search(r"^kind: assess|^covers:", text, re.M):
        continue
    body = text.split("\n---\n", 1)[1]
    found = {t for b in re.findall(r"\*\*([^*\n]+)\*\*", body) if (t := term(b))}
    for heading in re.findall(r"^#+ (.*)$", body, re.M):
        for form, name in forms.items():
            if len(form) > 3 and name not in BOLD_ONLY and re.search(rf"(?<!\w){re.escape(form)}s?(?!\w)", heading.lower()):
                found.add(name)
    where = file.relative_to(ROOT / "modules").as_posix()
    found |= {name for name, lesson in TAUGHT_IN.items() if lesson == where}
    found -= {name for name, modules in NOT_HERE.items() if where.startswith(modules)}
    lessons.append((file, text, body))
    own[file] = found
for name in names:
    if any(name in t for t in own.values()):
        continue
    mine = [f for f, n in forms.items() if n == name]
    for file, _, body in lessons:
        if any(re.search(rf"(?<!\w){re.escape(f)}(?!\w)", body.lower()) for f in mine):
            own[file].add(name)
            break
    else:
        print("no lesson uses", name)
for file, text, _ in lessons:
    crlf = b"\r\n" in file.read_bytes()
    text = re.sub(r"^terms: .*\n", "", text, count=1, flags=re.M)
    listed = [n for n in names if n in own[file]]
    if listed:
        text = text.replace("\n---\n", f"\nterms: [{', '.join(listed)}]\n---\n", 1)
    file.write_bytes((text.replace("\n", "\r\n") if crlf else text).encode("utf-8"))
print(len(lessons), "lessons;", sum(bool(t) for t in own.values()), "teach a term;", max(map(len, own.values())), "at most")
