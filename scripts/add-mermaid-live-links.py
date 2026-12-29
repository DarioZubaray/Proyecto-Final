#!/usr/bin/env python3
"""Inserta o actualiza links de mermaid.live bajo cada bloque ```mermaid
de los archivos .mdx del sitio Docusaurus.

Para cada bloque genera dos links con el codigo del diagrama embebido
(formato #pako: de mermaid.live):

    [Editar en mermaid.live](https://mermaid.live/edit#pako:...) · [Abrir en pestaña nueva](https://mermaid.live/view#pako:...)

Forma canonica tras cada fence de cierre: linea en blanco, link, linea en
blanco. Idempotente: reconoce las lineas de link generadas por este script,
las reemplaza y normaliza los espacios, de modo que se puede correr tras
cualquier cambio de diagramas.

Uso:
    python scripts/add-mermaid-live-links.py          # aplica cambios
    python scripts/add-mermaid-live-links.py --check  # solo reporta (exit 1 si hay cambios pendientes)
"""

from __future__ import annotations

import argparse
import base64
import json
import re
import sys
import zlib
from pathlib import Path

SITE_DOCS = Path(__file__).resolve().parent.parent / "docs" / "docu-site" / "docs"

LINK_TEMPLATE = (
    "[Editar en mermaid.live](https://mermaid.live/edit#pako:{token})"
    " \u00b7 "
    "[Abrir en pesta\u00f1a nueva](https://mermaid.live/view#pako:{token})"
)

# Linea de link generada por este script (edit o view, mismo token).
LINK_LINE_RE = re.compile(
    r"^\s*\[Editar en mermaid\.live\]"
    r"\(https://mermaid\.live/(?:edit|view)#pako:[A-Za-z0-9_\-]+\)"
)


def encode_token(code: str) -> str:
    """Codigo -> estado JSON -> zlib deflate (nivel 9) -> base64url sin padding."""
    state = json.dumps(
        {
            "code": code,
            "mermaid": json.dumps({"theme": "dark"}),
            "autoSync": True,
            "updateDiagram": True,
        },
        ensure_ascii=False,
    )
    raw = zlib.compress(state.encode("utf-8"), 9)
    return base64.urlsafe_b64encode(raw).decode("ascii").rstrip("=")


def decode_token(token: str) -> str:
    """Inversa de encode_token, para auto-verificacion."""
    padded = token + "=" * (-len(token) % 4)
    raw = zlib.decompress(base64.urlsafe_b64decode(padded))
    return json.loads(raw.decode("utf-8"))["code"]


def find_blocks(lines: list[str]) -> list[tuple[int, int]]:
    """Devuelve pares (indice_fence_apertura, indice_fence_cierre)."""
    blocks: list[tuple[int, int]] = []
    i = 0
    while i < len(lines):
        if lines[i].strip() == "```mermaid":
            j = i + 1
            while j < len(lines) and lines[j].strip() != "```":
                j += 1
            if j < len(lines):
                blocks.append((i, j))
                i = j + 1
                continue
        i += 1
    return blocks


def transform(lines: list[str]) -> tuple[list[str], int, int, int]:
    """Quita links viejos y deja la forma canonica tras cada bloque.

    Devuelve (lineas, links_viejos_quitados, links_insertados, bloques).
    """
    kept = [ln for ln in lines if not LINK_LINE_RE.match(ln)]
    removed = len(lines) - len(kept)
    lines = kept

    blocks = find_blocks(lines)
    inserted = 0
    # En reversa: los cambios no afectan los indices de bloques anteriores.
    for open_i, close_i in reversed(blocks):
        code = "\n".join(lines[open_i + 1 : close_i])
        token = encode_token(code)
        if decode_token(token) != code:
            raise RuntimeError("Auto-verificacion del token fallida")
        link = LINK_TEMPLATE.format(token=token)

        # Normalizar: quitar todos los blancos entre el fence y el contenido...
        k = close_i + 1
        while k < len(lines) and lines[k].strip() == "":
            k += 1
        del lines[close_i + 1 : k]
        # ...y dejar exactamente: blanco, link, blanco.
        lines[close_i + 1 : close_i + 1] = ["", link, ""]
        inserted += 1

    return lines, removed, inserted, len(blocks)


def process_file(path: Path, check: bool) -> tuple[int, int, int, bool]:
    """(bloques, links viejos, links insertados, necesita_cambio)."""
    text = path.read_text(encoding="utf-8")
    newline = "\r\n" if "\r\n" in text else "\n"
    lines, removed, inserted, blocks = transform(text.splitlines())
    new_text = newline.join(lines) + newline
    needs_change = new_text != text
    if needs_change and not check:
        path.write_text(new_text, encoding="utf-8", newline="")
    return blocks, removed, inserted, needs_change


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument(
        "--check",
        action="store_true",
        help="no escribe; sale con codigo 1 si hay cambios pendientes",
    )
    args = parser.parse_args()

    total_blocks = total_removed = total_inserted = 0
    changed_files: list[Path] = []

    for path in sorted(SITE_DOCS.rglob("*.mdx")):
        blocks, removed, inserted, needs_change = process_file(path, args.check)
        if not blocks:
            continue
        total_blocks += blocks
        total_removed += removed
        total_inserted += inserted
        if needs_change:
            changed_files.append(path)
            if not args.check:
                print(
                    f"{path.relative_to(SITE_DOCS)}: {blocks} bloque(s), "
                    f"-{removed} link(s) viejo(s), +{inserted} link(s)"
                )

    if args.check:
        if changed_files:
            print(f"CHECK: {len(changed_files)} archivo(s) necesitan cambios:")
            for p in changed_files:
                print(f"  - {p.relative_to(SITE_DOCS)}")
            return 1
        print(f"CHECK: todo al dia ({total_blocks} bloques).")
        return 0

    print(
        f"Listo: {total_blocks} bloque(s), "
        f"-{total_removed} link(s) viejo(s), +{total_inserted} link(s) "
        f"en {len(changed_files)} archivo(s)."
    )
    return 0


if __name__ == "__main__":
    sys.exit(main())
