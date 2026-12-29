# Scripts de Python

Scripts auxiliares usados para generar la documentación del TP (Word/PDF) y sincronizar el sitio Docusaurus. No forman parte de la aplicación; son herramientas de pipeline editorial.

Requisitos: Python 3 con `python-docx` y `pymupdf` (`pip install python-docx pymupdf`).

## Pipeline del documento TP

El flujo para regenerar el PDF final del TP es:

```text
1. python scripts/sync-from-site.py            # sincroniza md/ y mermaid-live/ desde docu-site/
2. python scripts/add-mermaid-live-links.py    # (opcional) agrega links mermaid.live en los .mdx
3. python scripts/build-docx.py --pdf-mode     # regenera el docx intermedio + manifiesto de diagramas
   (exportar el docx a PDF con Word → docs/_tp-pdf-intermediate.pdf)
4. python scripts/pdf-final.py                 # inserta páginas A4 de diagramas → PDF final del TP
```

Los diagramas de secuencia por caso de uso se generan aparte con `secuencias-a-pdf.py` (ver abajo) y se fusionan en la entrega final.

## Scripts

| Script | Uso | Descripción |
|--------|-----|-------------|
| `sync-from-site.py` | `python scripts/sync-from-site.py [--check]` | Sincroniza `docs/md/` y `docs/mermaid-live/4. diagramas-caso-uso` desde la fuente de verdad del sitio Docusaurus (`docs/docu-site/docs/8-tp-carpeta/{4-casos-de-uso,6-cu-autenticacion}`). Con `--check` solo reporta diferencias (exit 1 si hay cambios pendientes), sin escribir. |
| `add-mermaid-live-links.py` | `python scripts/add-mermaid-live-links.py [--check]` | Inserta/actualiza bajo cada bloque ` ```mermaid ` de los `.mdx` del sitio dos links a mermaid.live con el diagrama embebido (`#pako:`). Idempotente; `--check` solo reporta. |
| `build-docx.py` | `python scripts/build-docx.py [--pdf-mode]` | Regenera dentro del `.docx` del TP las secciones 4 (casos de uso), 6 (CU autenticación) y 7/8 (diagramas de clases y DER) a partir de `docs/md/` y los PNGs de `docs/mermaid-live/`. Sin flags guarda el docx final; con `--pdf-mode` genera `docs/_tp-pdf-intermediate.docx` + `docs/_diag-manifest.json` (mapa `@@DIAG:xxx@@` → PNG) para el paso de PDF. |
| `pdf-final.py` | `python scripts/pdf-final.py` | Toma `docs/_tp-pdf-intermediate.pdf` (export Word del docx en modo `--pdf-mode`) y `docs/_diag-manifest.json`, reemplaza los marcadores `@@DIAG:…@@` por páginas A4 con cada diagrama (orientación según nombre de archivo) y guarda el PDF final del TP. |
| `secuencias-a-pdf.py` | `python scripts/secuencias-a-pdf.py` | Genera un PDF por caso de uso con sus diagramas de secuencia (simple + detallado) desde los PNGs de `docs/mermaid-live/4. diagramas-caso-uso/` y `6. diagramas-cu-login-logout/`. Salida en `D:\UAI\05-TrabajoFinal\Entregas\6-Final\` (ruta fija, usada para armar la entrega). |

## Notas

- Todos los scripts resuelven la raíz del repo con `dirname(dirname(__file__))`, por lo que deben ejecutarse desde cualquier lado con la ruta `scripts/...`.
- La fusión de los PDFs parciales del TP en el entregable final se hizo con scripts puntuales fuera del repo (`merge_final.py`, `recomprimir_partes.py`, `recuperar_partes.py` en la carpeta de la 6ta entrega), no incluidos aquí por depender de rutas locales de esa entrega.
