import {deflate} from 'pako';

export type MermaidLiveMode = 'edit' | 'view';
export type MermaidLiveTheme = 'default' | 'dark';

/**
 * Construye una URL de mermaid.live con el código del diagrama embebido.
 * Formato: JSON {code, mermaid, autoSync, updateDiagram} -> zlib deflate (level 9)
 * -> base64url sin padding, con prefijo #pako: (mismo formato que serde.ts de
 * mermaid-live-editor).
 */
export function mermaidLiveUrl(
  code: string,
  mode: MermaidLiveMode,
  theme: MermaidLiveTheme = 'default',
): string {
  const state = JSON.stringify({
    code,
    mermaid: JSON.stringify({theme}),
    autoSync: true,
    updateDiagram: true,
  });
  const compressed = deflate(new TextEncoder().encode(state));
  let binary = '';
  const chunk = 0x8000;
  for (let i = 0; i < compressed.length; i += chunk) {
    binary += String.fromCharCode(...compressed.subarray(i, i + chunk));
  }
  const token = btoa(binary)
    .replace(/\+/g, '-')
    .replace(/\//g, '_')
    .replace(/=+$/, '');
  return `https://mermaid.live/${mode}#pako:${token}`;
}
