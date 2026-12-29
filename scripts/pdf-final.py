#!/usr/bin/env python3
"""Inserta paginas A4 de diagramas (desde PNGs) en el PDF intermedio del docx
y guarda el PDF final del TP.

Requiere:
  docs/_tp-pdf-intermediate.pdf   (export Word del docx --pdf-mode)
  docs/_diag-manifest.json        (001 -> path.png, ...)

Uso:
  python scripts/pdf-final.py
"""

import json
import os
import shutil
import struct

import pymupdf

REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DOCS = os.path.join(REPO, "docs")
INTER_PDF = os.path.join(DOCS, "_tp-pdf-intermediate.pdf")
MANIFEST = os.path.join(DOCS, "_diag-manifest.json")
OUT_PDF = os.path.join(DOCS, "TP Final - Analista Programador - Dario Zubaray.pdf")
DIAG_DIR = os.path.join(DOCS, "pdf-diagramas")
MARGIN = 24.0  # pt


def png_size(path):
    with open(path, "rb") as f:
        d = f.read(24)
    if d[1:4] == b"PNG":
        return struct.unpack(">II", d[16:24])
    raise SystemExit("not a png: " + path)


def is_landscape_name(name):
    n = name.lower()
    if "_secuencia" in n:
        return True
    return any(tok in n for tok in ("--2_", "--3_", "--3-", "--4_"))


def a4_rect(landscape):
    r = pymupdf.paper_rect("a4")  # 595 x 842 pt
    if landscape:
        return pymupdf.Rect(0, 0, r.height, r.width)
    return r


def draw_png_on(page, png_path):
    w, h = png_size(png_path)
    aw = page.rect.width - 2 * MARGIN
    ah = page.rect.height - 2 * MARGIN
    scale = min(aw / w, ah / h)
    dw, dh = w * scale, h * scale
    x0 = (page.rect.width - dw) / 2
    y0 = (page.rect.height - dh) / 2
    page.insert_image(
        pymupdf.Rect(x0, y0, x0 + dw, y0 + dh), filename=png_path
    )


def add_diagram_page(doc, pno, png_path):
    """Inserta una pagina A4 (orientacion segun el nombre) tras el indice pno."""
    land = is_landscape_name(os.path.basename(png_path))
    rect = a4_rect(land)
    page = doc.new_page(pno=pno + 1, width=rect.width, height=rect.height)
    draw_png_on(page, png_path)
    return land


def export_single(png_path, pdf_path):
    land = is_landscape_name(os.path.basename(png_path))
    rect = a4_rect(land)
    d = pymupdf.open()
    page = d.new_page(width=rect.width, height=rect.height)
    draw_png_on(page, png_path)
    d.save(pdf_path)
    d.close()


def main():
    if not os.path.exists(INTER_PDF):
        raise SystemExit("falta " + INTER_PDF)
    if not os.path.exists(MANIFEST):
        raise SystemExit("falta " + MANIFEST)

    with open(MANIFEST, encoding="utf-8") as f:
        manifest = json.load(f)

    os.makedirs(DIAG_DIR, exist_ok=True)
    for key, png in manifest.items():
        base = os.path.splitext(os.path.basename(png))[0]
        export_single(png, os.path.join(DIAG_DIR, base + ".pdf"))
    print("pdfs individuales: %d en %s" % (len(manifest), DIAG_DIR))

    doc = pymupdf.open(INTER_PDF)
    print("paginas intermedio:", len(doc))

    # 1) localizar marcadores en orden del documento y redactarlos
    insertions = []  # (pno_original, png) en orden del documento
    not_found = []
    for key in sorted(manifest.keys()):
        needle = "@@DIAG:%s@@" % key
        hit = None
        for pno in range(len(doc)):
            rects = doc[pno].search_for(needle)
            if rects:
                hit = (pno, rects)
                break
        if hit is None:
            not_found.append(needle)
            continue
        pno, rects = hit
        page = doc[pno]
        for r in rects:
            page.add_redact_annot(r)
        page.apply_redactions()
        insertions.append((pno, manifest[key]))

    if not_found:
        print("WARN marcadores no encontrados (%d): %s" % (len(not_found), not_found))

    # 2) insertar paginas de diagrama en orden inverso al documento
    #    (indices originales estables: inserciones en pno+1 con pno no decreciente)
    n_land = 0
    for pno, png in reversed(insertions):
        if add_diagram_page(doc, pno, png):
            n_land += 1

    print(
        "paginas insertadas: %d (apaisadas: %d, verticales: %d)"
        % (len(insertions), n_land, len(insertions) - n_land)
    )
    print("paginas finales:", len(doc))

    # 3) backup + guardar entregable
    if os.path.exists(OUT_PDF):
        bak = OUT_PDF[:-4] + ".bak.pdf"
        shutil.copy2(OUT_PDF, bak)
        print("backup:", bak)

    doc.save(OUT_PDF, garbage=3, deflate=True)
    doc.close()
    print("saved:", OUT_PDF)


if __name__ == "__main__":
    main()
