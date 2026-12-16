import os
import stat
import tempfile
import unittest
from pathlib import Path
from provision_reports_credentials import KEYS, entries, provision

class TestProvision(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.prod = Path(self.tmp.name) / "production.env"
        self.stage = Path(self.tmp.name) / "staging.env"
        self.prod.write_text("KEEP=untouched\n")
        self.prod.chmod(0o600)
        self.stage.write_text("".join(k + "=" + str(i + 1) * 64 + "\n" for i, k in enumerate(KEYS)))
    def tearDown(self):
        self.tmp.cleanup()
    def test_missing_detected_without_write(self):
        before = self.prod.read_bytes()
        with self.assertRaises(ValueError): provision(self.prod, self.stage)
        self.assertEqual(self.prod.read_bytes(), before)
    def test_provision_idempotent_and_separate(self):
        self.assertEqual(provision(self.prod, self.stage, True), 3)
        self.assertTrue(self.prod.read_text().startswith("KEEP=untouched\n"))
        self.assertEqual(stat.S_IMODE(self.prod.stat().st_mode), 0o600)
        keys = entries(self.prod.read_text())
        self.assertEqual(len({v for _, v in keys.values()}), 3)
        self.assertFalse({v for _, v in keys.values()} & {v for _, v in entries(self.stage.read_text()).values()})
        before = self.prod.read_bytes()
        self.assertEqual(provision(self.prod, self.stage, True), 0)
        self.assertEqual(self.prod.read_bytes(), before)
    def test_existing_preserved(self):
        self.prod.write_text(KEYS[0] + "=" + "a" * 64 + "\n" + KEYS[1] + "=\n")
        self.assertEqual(provision(self.prod, self.stage, True), 2)
        self.assertEqual(entries(self.prod.read_text())[KEYS[0]][1], "a" * 64)
    def test_reject_reuse_and_duplicate(self):
        for content in (KEYS[0]+"="+"1"*64+"\n", KEYS[0]+"="+"a"*64+"\n"+KEYS[0]+"="+"b"*64+"\n"):
            self.prod.write_text(content)
            with self.assertRaises(ValueError): provision(self.prod,self.stage,True)
            self.assertEqual(self.prod.read_text(),content)
    def test_reject_open_permissions(self):
        self.prod.chmod(0o644)
        with self.assertRaises(ValueError): provision(self.prod,self.stage,True)

if __name__ == "__main__":
    unittest.main()
