"""Isolated regression tests. No writes to the user's repository or index."""
import shutil
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

SOURCE = Path(__file__).resolve().parents[2]
GDD_SHA = 'eb445c54a10769c4223b9a2d9dc93588012fb1ad5cb691e72c0dba9437cae880'


class FoundationTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory(prefix='undertow-check-')
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        for name in ('Docs', '.github', 'Packages', 'ProjectSettings'):
            shutil.copytree(SOURCE / name, self.root / name, ignore=shutil.ignore_patterns('*.pdf'))
        (self.root / 'Tools').mkdir()
        shutil.copyfile(SOURCE / 'Tools/check_foundation.py', self.root / 'Tools/check_foundation.py')
        for name in ('README.md', 'AGENTS.md', 'CLAUDE.md', '.gitattributes', '.editorconfig'):
            shutil.copyfile(SOURCE / name, self.root / name)
        (self.root / 'Docs/References/Undertow-GDD.pdf').write_text(
            f'version https://git-lfs.github.com/spec/v1\noid sha256:{GDD_SHA}\nsize 65512474\n', encoding='utf-8')
        subprocess.run(['git', 'init', '-q', str(self.root)], check=True, capture_output=True)

    def run_check(self):
        return subprocess.run([sys.executable, '-B', str(self.root / 'Tools/check_foundation.py')], capture_output=True, text=True, encoding='utf-8')

    def assert_failure(self, expected):
        result = self.run_check()
        self.assertEqual(result.returncode, 1, result.stdout + result.stderr)
        self.assertIn(expected, result.stdout)

    def asset(self, name, guid):
        path = self.root / 'Assets/_Undertow' / name
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text('// fixture\n', encoding='utf-8')
        Path(str(path) + '.meta').write_text(f'fileFormatVersion: 2\nguid: {guid}\n', encoding='utf-8')
        (self.root / 'Assets/_Undertow.meta').write_text('fileFormatVersion: 2\nguid: ' + 'f' * 32 + '\n', encoding='utf-8')
        return path

    def test_valid_baseline(self):
        result = self.run_check()
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)

    def test_broken_link(self):
        with (self.root / 'README.md').open('a', encoding='utf-8') as stream:
            stream.write('\n[missing](absent.md)\n')
        self.assert_failure('Broken link')

    def test_valid_asset_meta(self):
        self.asset('A.cs', 'a' * 32)
        result = self.run_check()
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)

    def test_lf_gdd_pointer(self):
        path = self.root / 'Docs/References/Undertow-GDD.pdf'
        path.write_bytes(path.read_bytes().replace(b'\r\n', b'\n'))
        result = self.run_check()
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)

    def test_missing_root_meta(self):
        self.asset('A.cs', 'a' * 32)
        (self.root / 'Assets/_Undertow.meta').unlink()
        self.assert_failure('Missing Unity meta')

    def test_duplicate_guid(self):
        self.asset('A.cs', 'a' * 32)
        self.asset('B.cs', 'a' * 32)
        self.assert_failure('Duplicate meta GUID')

    def test_invalid_guid(self):
        self.asset('A.cs', 'invalid')
        self.assert_failure('Invalid/missing meta GUID')

    def test_orphan_meta(self):
        self.asset('A.cs', 'a' * 32).unlink()
        self.assert_failure('Orphan Unity meta')

    def test_code_conflict(self):
        self.asset('A.cs', 'a' * 32).write_text('<<<<<<< HEAD\n// conflict\n', encoding='utf-8')
        self.assert_failure('Conflict marker')

    def test_unknown_teacher_task(self):
        path = self.root / 'Docs/Teacher-Feedback.md'
        path.write_text(path.read_text(encoding='utf-8').replace('CAM-01', 'CAM-99'), encoding='utf-8')
        self.assert_failure('Unknown task')

    def test_claude_bridge_missing(self):
        (self.root / 'CLAUDE.md').write_text('No import\n', encoding='utf-8')
        self.assert_failure('CLAUDE.md must import')

    def test_wrong_gdd_pointer(self):
        path = self.root / 'Docs/References/Undertow-GDD.pdf'
        path.write_text(path.read_text().replace(GDD_SHA, '0' * 64), encoding='utf-8')
        self.assert_failure('GDD LFS pointer')

    def test_case_collision_in_index(self):
        blob = subprocess.run(['git', '-C', str(self.root), 'hash-object', '-w', '--stdin'], input=b'x', capture_output=True, check=True).stdout.decode().strip()
        for name in ('Case.txt', 'case.txt'):
            subprocess.run(['git', '-C', str(self.root), 'update-index', '--add', '--cacheinfo', f'100644,{blob},{name}'], check=True, capture_output=True)
        self.assert_failure('Case-only path collision')


if __name__ == '__main__':
    unittest.main()
