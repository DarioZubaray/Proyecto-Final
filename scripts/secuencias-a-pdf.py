#!/usr/bin/env python3
"""Genera un PDF por caso de uso con sus diagramas de secuencia.

Por cada CU: pagina 1 = simple, pagina 2 = detallado.
Fondo #020817 (igual al de los PNG), orientacion automatica y hoja
con proporcion de la imagen entre A4 y A4x1.4 (max 40% de estiramiento).

Entrada:
  docs/mermaid-live/4. diagramas-caso-uso/*simple*.png / *detallado*.png
  docs/mermaid-live/6. diagramas-cu-login-logout/*simple*.png / *detallado*.png

Salida:
  D:/UAI/05-TrabajoFinal/Entregas/6-Final/<nombre del CU>.pdf

Uso:
  python scripts/secuencias-a-pdf.py
"""

import os
import re
import struct

import pymupdf

REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
FOLDERS = [
    os.path.join(REPO, "docs", "mermaid-live", "4. diagramas-caso-uso"),
    os.path.join(REPO, "docs", "mermaid-live", "6. diagramas-cu-login-logout"),
]
OUT_DIR = r"D:\UAI\05-TrabajoFinal\Entregas\6-Final"

BG = (2 / 255, 8 / 255, 23 / 255)  # #020817
MARGIN = 12.0  # pt
A4_W, A4_H = 595.0, 842.0  # vertical; apaisado = intercambiado
STRETCH_MAX = 1.4

# base de nombre del md: "4.04 CU-04 Crear Usuario" / "6.01 CU-01 Login"
MD_NAME = re.compile(r"^((?:4|6)\.\d{2})\s+(CU-\d+\s+.+)$")


def png_size(path):
    with open(path, "rb") as f:
        d = f.read(24)
    if d[1:4] == b"PNG":
        return struct.unpack(">II", d[16:24])
    raise SystemExit("not a png: " + path)


def collect():
    """Devuelve {cu_key: {'simple':.., 'detallado':.., 'flujos':.., 'base':..}}."""
    kinds = ("simple", "detallado", "flujos")
    cus = {}
    for folder in FOLDERS:
        for name in sorted(os.listdir(folder)):
            if not name.endswith(".png"):
                continue
            low = name.lower()
            kind = next((k for k in kinds if k in low), None)
            if kind is None:
                continue  # general
            m = re.match(r"^((?:4|6)\.\d+)\.8\.", name)
            if not m:
                continue
            cu_key = m.group(1)
            # normalizar 4.4 -> 4.04 para emparejar con el md
            sec, num = cu_key.split(".", 1)
            cu_key = "%s.%02d" % (sec, int(num))
            entry = cus.setdefault(
                cu_key, {"simple": None, "detallado": None, "flujos": None, "base": None}
            )
            entry[kind] = os.path.join(folder, name)
            if entry["base"] is None:
                md = find_md_base(cu_key)
                if md:
                    entry["base"] = md
                else:
                    entry["base"] = cu_key
    return cus


def find_md_base(cu_key):
    md_dir = os.path.join(REPO, "docs", "md")
    pat = re.compile(r"^" + re.escape(cu_key) + r"\s+.*\.md$")
    hits = [n for n in os.listdir(md_dir) if pat.match(n)]
    if not hits:
        return None
    return os.path.splitext(sorted(hits)[0])[0]


def best_page(w, h):
    """(page_w, page_h, img_scale) optimo para la imagen w x h.

    Intenta hoja con proporcion de la imagen en rango [A4, A4*1.4] ambos
    lados; si no es factible, A4 puro con la imagen contenida.
    """
    best = None
    for w0, h0 in ((A4_W, A4_H), (A4_H, A4_W)):
        # hoja perfecta (mismo aspecto que la imagen) dentro del rango
        s_lo = max((w0 - 2 * MARGIN) / w, (h0 - 2 * MARGIN) / h)
        s_hi = min(
            (STRETCH_MAX * w0 - 2 * MARGIN) / w,
            (STRETCH_MAX * h0 - 2 * MARGIN) / h,
        )
        if s_lo <= s_hi:
            s = s_lo
            pw = min(w * s + 2 * MARGIN, STRETCH_MAX * w0)
            ph = min(h * s + 2 * MARGIN, STRETCH_MAX * h0)
            # re-encajar si el clamp rompio el aspecto: recalcular s
            s = min((pw - 2 * MARGIN) / w, (ph - 2 * MARGIN) / h)
        else:
            # A4 puro, contenida
            s = min((w0 - 2 * MARGIN) / w, (h0 - 2 * MARGIN) / h)
            pw, ph = w0, h0
        area = (w * s) * (h * s)
        if best is None or area > best[3]:
            best = (pw, ph, s, area)
    return best[0], best[1], best[2]


def add_page(doc, png_path):
    w, h = png_size(png_path)
    pw, ph, s = best_page(w, h)
    page = doc.new_page(width=pw, height=ph)
    page.draw_rect(page.rect, color=None, fill=BG)
    dw, dh = w * s, h * s
    x0 = (pw - dw) / 2
    y0 = (ph - dh) / 2
    page.insert_image(pymupdf.Rect(x0, y0, x0 + dw, y0 + dh), filename=png_path)
    return pw, ph


def main():
    os.makedirs(OUT_DIR, exist_ok=True)
    cus = collect()

    # solo CUs con simple + detallado (flujos alternativos es opcional)
    complete = {
        k: v for k, v in cus.items() if v["simple"] and v["detallado"]
    }
    incomplete = [k for k in cus if k not in complete]
    if incomplete:
        print("WARN incompletos (se omiten):", incomplete)

    made = 0
    for cu_key in sorted(complete):
        info = complete[cu_key]
        out = os.path.join(OUT_DIR, info["base"] + ".pdf")
        doc = pymupdf.open()
        page_sizes = []
        for kind in ("simple", "detallado", "flujos"):
            if info.get(kind):
                page_sizes.append(add_page(doc, info[kind]))
        doc.save(out)
        doc.close()
        made += 1
        sizes_str = "  ".join(
            "p%d=%.0fx%.0f" % (i + 1, s[0], s[1])
            for i, s in enumerate(page_sizes)
        )
        print("%s.pdf  %s" % (info["base"], sizes_str))

    print("listo: %d PDFs en %s" % (made, OUT_DIR))


if __name__ == "__main__":
    main()
