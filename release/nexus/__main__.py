"""Checks, then adds the archive of a release to its Nexus Mods file.

`check` reads the declaration (`release/nexus.json`) and the changes of a version, offline: CI runs it on every build,
so a version that Nexus would refuse fails on its pull request. `publish` adds the archive, the asset of the GitHub
release, to the declared file. The API key only comes from the environment (`NEXUS_API_KEY`): never as an argument,
never written, never printed."""

import argparse
import os
import sys
import time
from pathlib import Path

from .api import NexusApi
from .changelog import changes_of, read_changelog
from .declaration import read_declaration
from .publisher import NexusPlan, publish
from .transport import Session, Storage
from .versions import release_version

API_KEY_VARIABLE = "NEXUS_API_KEY"


def parse_arguments(argv):
    parser = argparse.ArgumentParser(prog="python -m release.nexus",
                                     description="Publication d'une release sur Nexus Mods.")
    commands = parser.add_subparsers(dest="command", required=True)
    check = commands.add_parser("check", help="vérifie la fiche Nexus et les nouveautés d'une version, sans réseau")
    check.add_argument("--version", required=True, help="version de Directory.Build.props")
    send = commands.add_parser("publish", help="ajoute l'archive d'une version au fichier Nexus Mods")
    send.add_argument("--version", required=True, help="version de Directory.Build.props")
    send.add_argument("--archive", required=True, type=Path, help="archive de la release GitHub de cette version")
    return parser.parse_args(argv)


def plan_of(options):
    version = release_version(options.version)
    declaration, changes = read_declaration(), read_changelog()
    changes_of(changes, version)
    archive = getattr(options, "archive", None)
    if archive is not None:
        archive = verified_archive(archive, declaration.archive_name_of(version))
    return NexusPlan(declaration, version, archive, changes)


def verified_archive(path, expected_name):
    if path.is_symlink() or not path.is_file() or path.stat().st_size == 0:
        raise ValueError(f"L'archive {path} n'est pas un fichier ordinaire non vide.")
    if path.name != expected_name:
        raise ValueError(f"L'archive de cette version s'appelle {expected_name}, pas {path.name}.")
    return path


def describe(plan):
    declaration, version = plan.declaration, plan.version
    return (f"Nexus Mods : « {declaration.display_name_of(version)} » ({declaration.archive_name_of(version)}), "
            f"{len(changes_of(plan.changes, version))} changement(s), fichier {declaration.file_id} "
            f"de {declaration.page}.")


def connect_to_nexus(api_key):
    return NexusApi(Session(api_key), Storage())


def main(argv=None, environ=os.environ, connect=connect_to_nexus, wait=time.sleep):
    options = parse_arguments(argv)
    try:
        api = connect(environ.get(API_KEY_VARIABLE, "")) if options.command == "publish" else None
        plan = plan_of(options)
        print(describe(plan))
        if api is not None:
            publish(api, plan, print, wait)
    except (OSError, ValueError, TypeError, KeyError) as error:
        print(f"Publication Nexus Mods refusée : {error}", file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
