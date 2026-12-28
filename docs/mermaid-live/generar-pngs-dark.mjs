#!/usr/bin/env node
/**
 * Genera PNGs de los .mmd de una carpeta con mermaid 13 (tema dark vibrante,
 * igual que mermaid.live). Usa el mermaid 13 instalado en docs/docu-site.
 *
 * Uso:
 *   node docs/mermaid-live/generar-pngs-dark.mjs [carpeta]
 *
 * carpeta por defecto: "4. diagramas-caso-uso" (relativa a docs/mermaid-live)
 */

import fs from 'node:fs';
import path from 'node:path';
import {createRequire} from 'node:module';
import {fileURLToPath} from 'node:url';

const require = createRequire(import.meta.url);
const puppeteer = require(
  'C:/Users/dario/AppData/Roaming/npm/node_modules/@mermaid-js/mermaid-cli/node_modules/puppeteer-core',
);

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const REPO = path.resolve(__dirname, '..', '..');
const SITE_MERMAID_MIN = path.join(
  REPO,
  'docs',
  'docu-site',
  'node_modules',
  'mermaid',
  'dist',
  'mermaid.min.js',
);
const EDGE =
  'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe';

const BG = '#020817';
const SCALE = 3;
const VIEWPORT = {width: 4096, height: 4096};

const folderArg = process.argv[2] || '4. diagramas-caso-uso';
const MMD_DIR = path.join(__dirname, folderArg);

if (!fs.existsSync(SITE_MERMAID_MIN)) {
  console.error('mermaid.min.js no encontrado:', SITE_MERMAID_MIN);
  process.exit(1);
}
if (!fs.existsSync(MMD_DIR)) {
  console.error('carpeta no encontrada:', MMD_DIR);
  process.exit(1);
}

const mmdFiles = fs
  .readdirSync(MMD_DIR)
  .filter((n) => n.endsWith('.mmd'))
  .sort();

if (mmdFiles.length === 0) {
  console.error('sin .mmd en', MMD_DIR);
  process.exit(1);
}

async function renderOne(page, mmdPath) {
  const code = fs.readFileSync(mmdPath, 'utf8');
  await page.goto('about:blank', {waitUntil: 'load'});
  await page.addScriptTag({path: SITE_MERMAID_MIN});
  await page.evaluate(async (diagramCode, bg) => {
    mermaid.initialize({
      theme: 'dark',
      startOnLoad: false,
      securityLevel: 'loose',
    });
    const id = 'm' + Math.random().toString(36).slice(2);
    const {svg} = await mermaid.render(id, diagramCode);
    const host = document.createElement('div');
    host.innerHTML = svg;
    const svgEl = host.querySelector('svg');
    if (svgEl) {
      const vb = svgEl.viewBox.baseVal;
      if (vb && vb.width > 0) {
        svgEl.setAttribute('width', String(Math.ceil(vb.width)));
        svgEl.setAttribute('height', String(Math.ceil(vb.height)));
        // No removeAttribute('style'): el style del SVG raíz lleva las
        // variables CSS del tema (--_l, --_ucr, ...) sin las cuales el
        // diagrama se pinta en negro. Solo liberar max-width.
        svgEl.style.maxWidth = 'none';
      }
    }
    document.body.style.cssText =
      `margin:0;background:${bg};padding:32px;` +
      'display:inline-block;min-width:100%;min-height:100%;box-sizing:border-box';
    document.body.innerHTML =
      `<div id="wrap" style="display:inline-block;background:${bg};padding:8px">` +
      host.innerHTML +
      '</div>';
    await new Promise((r) => requestAnimationFrame(() => requestAnimationFrame(r)));
  }, code, BG);

  const wrap = await page.$('#wrap');
  if (!wrap) throw new Error('no se renderizó #wrap');
  return wrap;
}

async function main() {
  if (!fs.existsSync(EDGE)) {
    console.error('Edge no encontrado:', EDGE);
    process.exit(1);
  }

  const browser = await puppeteer.launch({
    executablePath: EDGE,
    headless: 'new',
    args: ['--no-sandbox', '--disable-setuid-sandbox', '--font-render-hinting=none'],
  });

  let ok = 0;
  let fail = 0;

  try {
    for (const name of mmdFiles) {
      const mmdPath = path.join(MMD_DIR, name);
      const pngPath = mmdPath.slice(0, -'.mmd'.length) + '.png';
      const page = await browser.newPage();
      try {
        await page.setViewport({...VIEWPORT, deviceScaleFactor: SCALE});
        const wrap = await renderOne(page, mmdPath);
        await wrap.screenshot({path: pngPath, type: 'png'});
        const stat = fs.statSync(pngPath);
        console.log(`ok   ${name} -> ${path.basename(pngPath)} (${stat.size} bytes)`);
        ok++;
      } catch (e) {
        console.error(`FAIL ${name}: ${e.message}`);
        fail++;
      } finally {
        await page.close();
      }
    }
  } finally {
    await browser.close();
  }

  console.log(`listo: ${ok} ok, ${fail} fail, ${mmdFiles.length} total`);
  if (fail > 0) process.exit(1);
}

main().catch((e) => {
  console.error(e);
  process.exit(1);
});
