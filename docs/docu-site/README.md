# docu-site — Guía de desarrollo (know-how transfer)

Sitio de documentación del proyecto construido con [Docusaurus 3](https://docusaurus.io/) (locale `es`, con soporte **Mermaid** para diagramas).

Es la guía de incorporación al equipo: instalación, bootstrap, arquitectura en capas, conexión y guardado de datos, i18n, temas, logging, pruebas, un **FAQ de defensa** del TP y el **documento TP (Carpeta)** con los casos de uso CU-01 a CU-21.

## Comandos

```bash
npm install        # primera vez
npm start          # servidor de desarrollo → http://localhost:3000
npm run build      # build de producción en build/ (valida enlaces rotos)
npm run typecheck  # chequeo de TypeScript
npm run serve      # sirve el build localmente
```

Requiere **Node.js ≥ 20**.

## Despliegue (GitHub Pages)

Sitio publicado: **https://dariozubaray.github.io/Proyecto-Final/**

El despliegue es automático vía GitHub Actions (`.github/workflows/deploy-docu-site.yml`):

- Se dispara con cada push a `main` que cambie `docs/docu-site/**` (o el propio workflow), y también a mano (`workflow_dispatch`).
- En PRs a `main` solo corre `typecheck` + `build` (sin desplegar) para validar la documentación antes de merge.
- Usa el flujo oficial de Pages: `upload-pages-artifact` + `deploy-pages` (no hay rama `gh-pages`).

Configuración asociada en `docusaurus.config.ts`: `url: https://dariozubaray.github.io`, `baseUrl: /Proyecto-Final/`, `organizationName: DarioZubaray`, `projectName: Proyecto-Final`.

## Estructura del contenido

```
docs/
├── intro.mdx                     # bienvenida y mapa del sitio
├── 1-empezar/                    # requisitos + arquitectura general
├── 2-instalacion/                # instalador, desde fuente, CLI
├── 3-arranque-y-bootstrap/       # Program.Main, scripts SQL, primer registro
├── 4-arquitectura/               # capas, patrones, SOLID
├── 5-datos/                      # conexión, guardado, esquema (ER), DVH
├── 6-ui-transversal/             # i18n (es/en/pt-BR) y temas de color
├── 7-logging-y-errores/          # historial de actividad, logs, códigos
├── 8-tp-carpeta/                 # documento TP (Carpeta): descripción, roles, especificación funcional,
│                                 # casos de uso CU-01 a CU-21 (flujos + diagramas), requisitos no
│                                 # funcionales, diagrama de clases y DER (copia manual de docs/md
│                                 # y docs/mermaid-live, con bloques Mermaid en línea)
├── pruebas.mdx                   # BLL.Tests vs MPP.Tests
└── faq-defensa.mdx               # Q&A para la defensa del TP
```

- El orden del sidebar se controla con `_category_.json` (carpetas) y `sidebar_position` (archivos raíz).
- Los diagramas son bloques ` ```mermaid ` (habilitados con `@docusaurus/theme-mermaid` + `markdown.mermaid: true` en `docusaurus.config.ts`) y bloques ASCII.
- `numberPrefixParser: false` mantiene los prefijos numéricos (`1-empezar/...`) en las URLs.

## Configuración clave (`docusaurus.config.ts`)

| Opción | Valor |
|--------|-------|
| `title` | Trabajo Final — Guía de desarrollo |
| `i18n.defaultLocale` | `es` |
| `themes` | `['@docusaurus/theme-mermaid']` |
| `markdown.mermaid` | `true` |
| `blog` | `false` |
| `onBrokenLinks` | `throw` (el build falla si hay enlaces rotos) |
| `prism.additionalLanguages` | csharp, sql, powershell, bash, batch |
| `clientModules` | `['./src/mermaid-d3-patch.js']` (ver nota abajo) |

### Nota: workaround `tooltipElem.transition is not a function`

**Síntoma**: al pasar el mouse sobre los nodos de cualquier `flowchart` Mermaid, el overlay de errores del dev server muestra `TypeError: tooltipElem.transition is not a function`. El diagrama se renderiza bien; el error es solo al hacer hover.

**Causa** (bug upstream: [mermaid#8845](https://github.com/mermaid-js/mermaid/issues/8845), [docusaurus#12938](https://github.com/meta/docusaurus/issues/12938)): desde `d3@7.9.1`, `d3/package.json` declara `"sideEffects": false`, así que webpack resuelve `select` directo desde `d3-selection` y **no ejecuta el entry de `d3`**, que es el único que importa `d3-transition`. `d3-transition` agrega `selection.prototype.transition` como efecto secundario; sin él, Mermaid revienta al hacer hover.

**Fix aplicado**: `src/mermaid-d3-patch.js` hace `import 'd3-transition';` y se registra en `clientModules`, de modo que el parche del prototype se ejecuta antes que Mermaid. Es la recomendación del mantenedor de d3 (importar `d3-transition` directamente).

**Alternativa** (si el fix oficial de Docusaurus/mermaid ya está liberado y se quiere quitar el workaround): eliminar `clientModules` y esta nota, o fijar `d3@7.9.0` con `overrides` en `package.json` (versión anterior al cambio de `sideEffects`).
