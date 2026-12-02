"""The declared Nexus file names the archive of a release and only carries what the API accepts."""

import json
import tempfile
import unittest
from pathlib import Path

from release.nexus.declaration import DECLARATION, DESCRIPTION, read_declaration


class DeclarationTests(unittest.TestCase):
    def setUp(self):
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.folder = Path(temporary.name)

    def declare(self, description=None, **changes):
        data = {**json.loads(DECLARATION.read_text(encoding="utf-8")), **changes}
        path = self.folder / "nexus.json"
        path.write_text(json.dumps(data), encoding="utf-8")
        text = self.folder / "file-description.txt"
        text.write_text(DESCRIPTION.read_text(encoding="utf-8") if description is None else description,
                        encoding="utf-8")
        return read_declaration(path, text)

    def test_the_shipped_declaration_names_the_archive_of_package_ps1(self):
        declaration = read_declaration()
        self.assertEqual(declaration.archive_name_of("1.2.0"), "bb-auto-refill-1.2.0-win-x64.zip")
        self.assertEqual(declaration.display_name_of("1.2.0"), "bb-auto-refill 1.2.0 (Windows)")
        self.assertEqual(declaration.description, DESCRIPTION.read_text(encoding="utf-8").strip())

    def test_refuses_what_nexus_would_refuse_once_the_archive_is_sent(self):
        for description in ("", "x" * 256):
            with self.assertRaises(ValueError):
                self.declare(description=description)
        with self.assertRaises(ValueError):
            self.declare(displayName="x" * 101)

    def test_refuses_a_page_or_identifiers_that_are_not_nexus_ones(self):
        for changes in ({"page": "https://example.test/mods/1"}, {"modId": "0"}, {"fileId": "12a"},
                        {"modId": 11}):
            with self.assertRaises(ValueError):
                self.declare(**changes)

    def test_refuses_unknown_fields_and_templates(self):
        with self.assertRaises(ValueError):
            self.declare(extra="x")
        for template in ("{build}", "{0}", "{"):
            with self.assertRaises(ValueError):
                self.declare(displayName=template)
        with self.assertRaises(ValueError):
            self.declare(archiveName="../{version}.zip")


if __name__ == "__main__":
    unittest.main()
