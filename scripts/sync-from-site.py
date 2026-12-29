#!/usr/bin/env python3
"""Sincroniza docs/md y docs/mermaid-live/4. diagramas-caso-uso desde el sitio Docusaurus.

Fuente de verdad: docs/docu-site/docs/8-tp-carpeta/{4-casos-de-uso,6-cu-autenticacion}/*.mdx

Uso:
    python scripts/sync-from-site.py          # aplica cambios
    python scripts/sync-from-site.py --check  # solo reporta (exit 1 si hay cambios pendientes)
"""

from __future__ import annotations

import argparse
import os
import re
import sys

REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SITE_DIR = os.path.join(REPO, "docs", "docu-site", "docs", "8-tp-carpeta")
MD_DIR = os.path.join(REPO, "docs", "md")
MER_DIR = os.path.join(REPO, "docs", "mermaid-live")

SITE_SUBDIRS = ("4-casos-de-uso", "6-cu-autenticacion")

MERMAID_BLOCK_RE = re.compile(r"```mermaid\r?\n(.*?)\r?\n```", re.DOTALL)
HEADING_RE = re.compile(r"^(#{1,6}) (.*)$")
FRONTMATTER_RE = re.compile(r"^---\r?\n.*?\r?\n---\r?\n", re.DOTALL)
LIVE_LINK_RE = re.compile(
    r"\[Editar en mermaid\.live\]|\[Abrir en pestaña nueva\]"
)


def read_text(path: str) -> str:
    with open(path, encoding="utf-8") as f:
        return f.read()


def write_text(path: str, text: str) -> None:
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        f.write(text)


def cu_prefix_from_mdx(name: str) -> str:
    m = re.match(r"^(\d+\.\d+)-", name)
    if not m:
        raise ValueError(f"no se pudo extraer prefijo de {name}")
    return m.group(1)


def image_folder_for(prefix: str) -> str:
    if prefix.startswith("4."):
        return "4. diagramas-caso-uso"
    if prefix.startswith("6."):
        return "6. diagramas-cu-login-logout"
    raise ValueError(f"sin carpeta de imágenes para prefijo {prefix}")


def list_mmds(folder: str) -> list[str]:
    path = os.path.join(MER_DIR, folder)
    return sorted(n for n in os.listdir(path) if n.endswith(".mmd"))


def find_mmd(prefix: str, block_index: int, mmds: list[str]) -> str | None:
    """Mapea el i-ésimo bloque mermaid de un CU al .mmd correspondiente.

    block_index: 0=uso/general, 1=simple, 2=detallado, 3=alternativos.
    """
    if prefix == "4.01" and block_index == 0:
        target = "4.01.casos-uso-general.mmd"
        return target if target in mmds else None

    if block_index == 0:
        pat = re.compile(rf"^{re.escape(prefix)}\.0\..*--1_general\.mmd$")
    elif block_index == 1:
        pat = re.compile(rf"^{re.escape(prefix)}\.8\..*--2[_-]simple\.mmd$")
    elif block_index == 2:
        pat = re.compile(rf"^{re.escape(prefix)}\.8\..*--3[_-]detallado\.mmd$")
    elif block_index == 3:
        pat = re.compile(rf"^{re.escape(prefix)}\.8\..*--4_flujos_alternativos\.mmd$")
    else:
        return None

    hits = [n for n in mmds if pat.match(n)]
    if len(hits) == 1:
        return hits[0]
    if len(hits) > 1:
        raise ValueError(f"múltiples mmd para {prefix} bloque {block_index}: {hits}")
    return None


def image_rel_path(folder: str, mmd_name: str) -> str:
    png = mmd_name[: -len(".mmd")] + ".png"
    return f"../mermaid-live/{folder}/{png}"


def extract_blocks(mdx_text: str) -> list[str]:
    return [m.group(1) for m in MERMAID_BLOCK_RE.finditer(mdx_text)]


def convert_mdx_to_md(
    mdx_text: str,
    prefix: str,
    mmds: list[str],
) -> str:
    """Convierte un .mdx del site al formato .md de docs/md."""
    text = FRONTMATTER_RE.sub("", mdx_text, count=1)
    lines = text.splitlines()

    folder = image_folder_for(prefix)
    out: list[str] = []
    i = 0
    block_idx = -1
    pending_seq_label: str | None = None

    def emit_image(idx: int, label: str | None = None) -> None:
        mmd = find_mmd(prefix, idx, mmds)
        if mmd is None:
            raise ValueError(f"sin mmd para {prefix} bloque {idx}")
        rel = image_rel_path(folder, mmd)
        line = f"![]({rel})" if label is None else f"{label}: ![]({rel})"
        out.append(line)

    while i < len(lines):
        line = lines[i]

        if LIVE_LINK_RE.search(line):
            i += 1
            continue

        m = HEADING_RE.match(line)
        if m:
            level = len(m.group(1))
            title = m.group(2).strip()

            # Sub-encabezados de secuencia del site: se eliminan; el bloque
            # mermaid siguiente se identifica por el texto del encabezado.
            if level == 4 and title.lower().startswith("diagrama de secuencia"):
                low = title.lower()
                if "alternativ" in low:
                    pending_seq_label = "DSD (detallado, flujos alternativos)"
                elif "simple" in low:
                    pending_seq_label = "DSS (simple)"
                else:
                    pending_seq_label = "DSD (detallado)"
                i += 1
                continue

            # # y ## -> #### (estructura plana de docs/md)
            new_level = 4 if level <= 2 else level
            out.append("#" * new_level + " " + title)
            if level == 1:
                out.append("")

            # Secciones numeradas 4.x.N / 6.x.N
            first = title.split(" ")[0].rstrip(".")
            nums = first.split(".")
            if prefix == "4.01" and level == 1:
                # Caso especial: 4.1 (sin tercer nivel) lleva una sola imagen
                out.append("")
                emit_image(0)
                out.append("")
            elif len(nums) >= 3 and nums[0].isdigit():
                sec = nums[2]
                if sec == "0":
                    # Sección de diagrama de caso de uso: imagen + bloque
                    out.append("")
                    emit_image(0)
                    out.append("")
                elif sec == "8":
                    # Sección de secuencia: todas las imágenes juntas
                    out.append("")
                    emit_image(1, "DSS (simple)")
                    emit_image(2, "DSD (detallado)")
                    # alternativos solo si el mmd existe
                    if find_mmd(prefix, 3, mmds) is not None:
                        emit_image(3, "DSD (detallado, flujos alternativos)")
                    out.append("")

            i += 1
            continue

        if line.strip() == "```mermaid":
            block_idx += 1
            out.append(line)
            i += 1
            while i < len(lines) and not lines[i].strip().startswith("```"):
                out.append(lines[i])
                i += 1
            if i < len(lines):
                out.append(lines[i])
                i += 1
            pending_seq_label = None
            continue

        out.append(line)
        i += 1

    # Normalizar: quitar líneas en blanco múltiples, asegurar fin de archivo
    result: list[str] = []
    prev_blank = False
    for ln in out:
        blank = ln.strip() == ""
        if blank and prev_blank:
            continue
        result.append(ln)
        prev_blank = blank

    while result and result[0].strip() == "":
        result.pop(0)
    while result and result[-1].strip() == "":
        result.pop()
    return "\n".join(result) + "\n"


def md_target_name(mdx_name: str) -> str:
    """4.14-cu-14-crear-ticket.mdx -> 4.14 CU-14 Crear Ticket.md (nombres ya renombrados)."""
    # Los nombres en docs/md ya fueron renombrados por el usuario; resolvemos
    # por prefijo numérico para no depender del slug exacto.
    prefix = cu_prefix_from_mdx(mdx_name)
    hits = [
        n
        for n in os.listdir(MD_DIR)
        if n.endswith(".md") and n.startswith(prefix + " ")
    ]
    if len(hits) == 1:
        return hits[0]
    if not hits:
        raise FileNotFoundError(f"sin md para prefijo {prefix} (site: {mdx_name})")
    raise ValueError(f"múltiples md para prefijo {prefix}: {hits}")


def collect_site_files() -> list[tuple[str, str]]:
    """Devuelve [(ruta_mdx, nombre_mdx)] de todos los .mdx del site."""
    out = []
    for sub in SITE_SUBDIRS:
        d = os.path.join(SITE_DIR, sub)
        for name in sorted(os.listdir(d)):
            if name.endswith(".mdx"):
                out.append((os.path.join(d, name), name))
    return out


def sync(check_only: bool) -> int:
    pending: list[str] = []

    for mdx_path, mdx_name in collect_site_files():
        prefix = cu_prefix_from_mdx(mdx_name)
        mdx_text = read_text(mdx_path)
        blocks = extract_blocks(mdx_text)
        folder = image_folder_for(prefix)
        mmds = list_mmds(folder)

        # --- mmd (solo carpeta 4; carpeta 6 no se toca) ---
        if prefix.startswith("4."):
            for idx, block in enumerate(blocks):
                mmd_name = find_mmd(prefix, idx, mmds)
                if mmd_name is None:
                    raise ValueError(f"sin mmd para {prefix} bloque {idx}")
                mmd_path = os.path.join(MER_DIR, folder, mmd_name)
                new_content = block.strip() + "\n"
                old_content = (
                    read_text(mmd_path) if os.path.exists(mmd_path) else None
                )
                if old_content != new_content:
                    rel = os.path.relpath(mmd_path, REPO)
                    if check_only:
                        pending.append(rel)
                    else:
                        write_text(mmd_path, new_content)
                        print(f"mmd  <- site: {rel}")

        # --- md ---
        md_name = md_target_name(mdx_name)
        md_path = os.path.join(MD_DIR, md_name)
        new_md = convert_mdx_to_md(mdx_text, prefix, mmds)
        old_md = read_text(md_path) if os.path.exists(md_path) else None
        if old_md != new_md:
            rel = os.path.relpath(md_path, REPO)
            if check_only:
                pending.append(rel)
            else:
                write_text(md_path, new_md)
                print(f"md   <- site: {rel}")

    if check_only:
        if pending:
            print("cambios pendientes:")
            for p in pending:
                print(f"  {p}")
            return 1
        print("sin cambios pendientes")
        return 0

    print("listo")
    return 0


def main() -> int:
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--check", action="store_true", help="solo reporta cambios")
    args = ap.parse_args()
    return sync(check_only=args.check)


if __name__ == "__main__":
    sys.exit(main())
