"""Read-only repository checks. No Unity launch, staging, or file writes."""
import json
import hashlib
import re
import subprocess
import sys
from pathlib import Path
from urllib.parse import unquote

ROOT = Path(__file__).resolve().parents[1]
errors = []


def check(condition, message):
    if not condition:
        errors.append(message)


def read(relative):
    path = ROOT / relative
    if not path.is_file():
        errors.append(f'Missing required file: {relative}')
        return ''
    return path.read_text(encoding='utf-8-sig')


required = [
    'README.md', 'AGENTS.md', 'CLAUDE.md', 'Docs/Design-Decisions.md',
    'Docs/Team-Ownership.md', 'Docs/Collaboration.md', 'Docs/Game-Design.md',
    'Docs/Teacher-Feedback.md', 'Docs/Production-Plan.md',
    'Docs/System-Contracts.md', 'Docs/Asset-List.md', 'Docs/AI-Asset-Pipeline.md',
    'Docs/Test-Checklist.md', 'Docs/Tasks/TEMPLATE.md',
    'Docs/References/GDD-Extracted.md', 'Docs/References/README.md',
    '.github/pull_request_template.md', '.github/CODEOWNERS', '.gitattributes', '.editorconfig',
    'Docs/AI-Handoff.md', 'Docs/Foundation-Audit.md',
]
for name in required:
    read(name)
check((ROOT / 'Docs/References/Undertow-GDD.pdf').is_file(), 'Original GDD missing')
check(re.search(r'^@AGENTS\.md\s*$', read('CLAUDE.md'), re.M), 'CLAUDE.md must import shared AGENTS.md')
pdf = ROOT / 'Docs/References/Undertow-GDD.pdf'
expected_sha = 'eb445c54a10769c4223b9a2d9dc93588012fb1ad5cb691e72c0dba9437cae880'
if pdf.is_file():
    with pdf.open('rb') as stream:
        prefix = stream.read(256).replace(b'\r\n', b'\n')
        stream.seek(0)
        if prefix.startswith(b'version https://git-lfs.github.com/spec/v1\n'):
            check(f'oid sha256:{expected_sha}\n'.encode() in prefix, 'GDD LFS pointer identity changed')
        else:
            check(hashlib.file_digest(stream, 'sha256').hexdigest() == expected_sha, 'Original GDD content changed')
version = read('ProjectSettings/ProjectVersion.txt')
check('m_EditorVersion: 6000.3.9f1\n' in version, 'Unexpected Unity version; review version decision')
try:
    packages = json.loads(read('Packages/manifest.json'))['dependencies']
    check(packages.get('com.unity.render-pipelines.universal') == '17.3.0', 'Unexpected URP version')
except (ValueError, KeyError):
    errors.append('Invalid Packages/manifest.json')
check('m_SerializationMode: 2' in read('ProjectSettings/EditorSettings.asset'), 'Force Text not enabled')
check('m_Mode: Visible Meta Files' in read('ProjectSettings/VersionControlSettings.asset'), 'Visible Meta Files not enabled')

documents = [ROOT / 'README.md', ROOT / 'AGENTS.md', ROOT / 'CLAUDE.md', *sorted((ROOT / 'Docs').rglob('*.md'))]
for path in documents:
    if not path.exists():
        continue
    text = path.read_text(encoding='utf-8-sig')
    check(not re.search(r'^(<<<<<<< |=======\s*$|>>>>>>> )', text, re.M), f'Conflict marker: {path.relative_to(ROOT)}')
    # Ordinary Markdown local links used by these documents; source transcription is plain text.
    if path.name == 'GDD-Extracted.md':
        continue
    for target in re.findall(r'\]\(([^)]+)\)', text):
        if re.match(r'^[a-zA-Z][a-zA-Z0-9+.-]*:', target) or target.startswith('#'):
            continue
        destination = unquote(target.split('#', 1)[0].strip('<>'))
        check((path.parent / destination).exists(), f'Broken link: {path.relative_to(ROOT)} -> {target}')

tracked = subprocess.run(['git', '-C', str(ROOT), 'ls-files', '-z'], capture_output=True, check=True).stdout.decode('utf-8').split('\0')
for name in filter(None, tracked):
    check(not name.lower().startswith(('library/', 'temp/', 'logs/', 'usersettings/', 'incomingassets/', 'testresults/', 'artifacts/')), f'Generated/private folder tracked: {name}')

names = subprocess.run(['git', '-C', str(ROOT), 'ls-files', '--cached', '--others', '--exclude-standard', '-z'], capture_output=True, check=True).stdout.decode('utf-8').split('\0')
case_names = {}
text_suffixes = {'.cs', '.json', '.yml', '.yaml', '.ps1', '.py', '.unity', '.prefab', '.asset', '.meta', '.shader'}
for name in sorted(set(filter(None, names))):
    lower = name.casefold()
    check(lower not in case_names, f'Case-only path collision: {name} / {case_names.get(lower)}')
    case_names[lower] = name
    path = ROOT / name
    if path.is_file() and path.suffix.lower() in text_suffixes and path.stat().st_size < 2 * 1024 * 1024:
        try:
            text = path.read_text(encoding='utf-8-sig')
        except UnicodeError:
            continue  # Some Unity assets are binary; Unity validates those.
        check(not re.search(r'^(<<<<<<< |=======\s*$|>>>>>>> |\|{7} )', text, re.M), f'Conflict marker: {name}')

plan_ids = re.findall(r'^\| ([A-Z]+-\d+) \|', read('Docs/Production-Plan.md'), re.M)
check(len(plan_ids) == len(set(plan_ids)), 'Duplicate task ID in production plan')
feedback = read('Docs/Teacher-Feedback.md')
feedback_ids = re.findall(r'^\| (H\d+) \|', feedback, re.M)
check(set(feedback_ids) == {f'H{i:02}' for i in range(1, 17)} and len(feedback_ids) == 16, 'Teacher feedback H01-H16 coverage changed')
for task in set(re.findall(r'\b[A-Z]{2,}-\d{2,}\b', feedback)):
    check(task in plan_ids, f'Unknown task in teacher feedback: {task}')

game = ROOT / 'Assets/_Undertow'
if game.exists():
    for path in [game, *game.rglob('*')]:
        if path.name.startswith('.') or path.suffix == '.meta':
            continue
        check(Path(str(path) + '.meta').is_file(), f'Missing Unity meta: {path.relative_to(ROOT)}')
    for meta in game.rglob('*.meta'):
        check(Path(str(meta)[:-5]).exists(), f'Orphan Unity meta: {meta.relative_to(ROOT)}')

guids = {}
for meta in sorted((ROOT / 'Assets').rglob('*.meta')):
    match = re.search(r'^guid: ([0-9a-fA-F]{32})\s*$', read(meta.relative_to(ROOT)), re.M)
    check(match is not None, f'Invalid/missing meta GUID: {meta.relative_to(ROOT)}')
    if match:
        guid = match[1].lower()
        check(guid not in guids, f'Duplicate meta GUID: {meta.relative_to(ROOT)} / {guids.get(guid)}')
        guids[guid] = str(meta.relative_to(ROOT))

if errors:
    for error in errors:
        print(f'FAIL: {error}')
    sys.exit(1)
print(f'PASS: foundation, {len(documents)} documents, AI bridge, links, GDD identity, feedback/task IDs, Unity settings, conflict markers, path casing and meta GUIDs.')
print('NOT RUN: Unity compile, Play Mode, gameplay, PC build, GitHub protection. LFS pointer validates expected GDD identity only, not remote object availability.')
