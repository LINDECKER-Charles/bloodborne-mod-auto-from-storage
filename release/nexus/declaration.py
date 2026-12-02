"""The Nexus Mods file that every release is added to, declared in `release/nexus.json`.

`modId` and `fileId` are the numeric identifiers the file's *Advanced* tab shows: `modId` is not the number in the
page address. The templates only know `{version}`. The description of each version is `docs/nexus/file-description.txt`,
the text of the manual upload, so that both never drift apart."""

import json
import re
from dataclasses import dataclass
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
DECLARATION = ROOT / "release/nexus.json"
DESCRIPTION = ROOT / "docs/nexus/file-description.txt"
FIELDS = frozenset({"page", "modId", "fileId", "displayName", "archiveName"})
NEXUS_ID = re.compile(r"[1-9][0-9]{0,19}")
PAGE = re.compile(r"https://www\.nexusmods\.com/[a-z0-9]+/mods/[1-9][0-9]*")
ARCHIVE_NAME = re.compile(r"[A-Za-z0-9][A-Za-z0-9._+-]*\.zip")
# API v3 limits: beyond them, Nexus would refuse the version once the archive is sent.
MAX_DESCRIPTION_LENGTH = 255
MAX_DISPLAY_NAME_LENGTH = 100
# A version of the usual shape, to try the templates as soon as they are read.
SAMPLE_VERSION = "1.0.0"


@dataclass(frozen=True)
class NexusDeclaration:
    page: str
    mod_id: str
    file_id: str
    display_name: str
    archive_name: str
    description: str

    def display_name_of(self, version):
        return bounded(self.display_name.format(version=version), MAX_DISPLAY_NAME_LENGTH, "Le nom")

    def archive_name_of(self, version):
        name = self.archive_name.format(version=version)
        if not ARCHIVE_NAME.fullmatch(name):
            raise ValueError(f"Nom d'archive refusé : {name}")
        return name


def bounded(text, limit, label):
    if not text.strip() or len(text) > limit:
        raise ValueError(f"{label} de la version Nexus doit tenir en 1 à {limit} caractères.")
    return text


def read_declaration(path=DECLARATION, description=DESCRIPTION):
    data = json.loads(Path(path).read_text(encoding="utf-8"))
    if not isinstance(data, dict) or set(data) != FIELDS:
        raise ValueError(f"La fiche Nexus déclare exactement : {', '.join(sorted(FIELDS))}.")
    if not all(isinstance(data[field], str) for field in FIELDS):
        raise ValueError("La fiche Nexus ne porte que des textes.")
    text = bounded(Path(description).read_text(encoding="utf-8").strip(), MAX_DESCRIPTION_LENGTH,
                   "La description")
    return validated(NexusDeclaration(data["page"], data["modId"], data["fileId"], data["displayName"],
                                      data["archiveName"], text))


def validated(declaration):
    if not PAGE.fullmatch(declaration.page):
        raise ValueError("La page du mod doit être une adresse www.nexusmods.com.")
    if not NEXUS_ID.fullmatch(declaration.mod_id) or not NEXUS_ID.fullmatch(declaration.file_id):
        raise ValueError("modId et fileId sont les identifiants numériques de l'onglet Advanced du fichier.")
    try:
        declaration.display_name_of(SAMPLE_VERSION)
        declaration.archive_name_of(SAMPLE_VERSION)
    except (KeyError, IndexError, ValueError) as error:
        raise ValueError(f"Gabarit de la fiche Nexus refusé : {error}") from None
    return declaration
