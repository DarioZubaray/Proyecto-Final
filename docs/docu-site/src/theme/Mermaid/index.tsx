import React, {useRef, useState, type ReactNode} from 'react';
import Mermaid from '@theme-original/Mermaid';
import type MermaidType from '@theme/Mermaid';
import type {WrapperProps} from '@docusaurus/types';
import {useColorMode} from '@docusaurus/theme-common';
import {mermaidLiveUrl} from './mermaidLive';

type Props = WrapperProps<typeof MermaidType>;

const MIN_ZOOM = 0.4;
const MAX_ZOOM = 4;
const ZOOM_STEP = 1.25;

export default function MermaidWrapper(props: Props): ReactNode {
  const [zoom, setZoom] = useState(1);
  const [showCode, setShowCode] = useState(false);
  const containerRef = useRef<HTMLDivElement>(null);
  const {colorMode} = useColorMode();

  const code = props.value;

  const clamp = (z: number): number => Math.min(MAX_ZOOM, Math.max(MIN_ZOOM, z));

  const openLive = (mode: 'edit' | 'view'): void => {
    // Abre mermaid.live con el mismo tema que se está viendo en el sitio.
    const theme = colorMode === 'dark' ? 'dark' : 'default';
    window.open(mermaidLiveUrl(code, mode, theme), '_blank', 'noopener,noreferrer');
  };

  const toggleFullscreen = (): void => {
    const el = containerRef.current;
    if (!el) {
      return;
    }
    if (document.fullscreenElement) {
      document.exitFullscreen();
    } else {
      el.requestFullscreen();
    }
  };

  return (
    <div className="mermaid-diagram" ref={containerRef}>
      <div className="mermaid-toolbar" role="toolbar" aria-label="Controles del diagrama">
        <button
          type="button"
          title="Acercar"
          aria-label="Acercar"
          onClick={() => setZoom((z) => clamp(z * ZOOM_STEP))}
        >
          +
        </button>
        <button
          type="button"
          title="Alejar"
          aria-label="Alejar"
          onClick={() => setZoom((z) => clamp(z / ZOOM_STEP))}
        >
          &minus;
        </button>
        <button
          type="button"
          title="Zoom al 100%"
          aria-label="Zoom al 100%"
          onClick={() => setZoom(1)}
        >
          1:1
        </button>
        <button
          type="button"
          title="Pantalla completa"
          aria-label="Pantalla completa"
          onClick={toggleFullscreen}
        >
          &#x26F6;
        </button>
        <button
          type="button"
          title="Editar el código del diagrama en mermaid.live"
          aria-label="Editar en mermaid.live"
          onClick={() => openLive('edit')}
        >
          mermaid.live
        </button>
        <button
          type="button"
          title="Ver el código fuente del diagrama"
          aria-label="Ver código fuente"
          onClick={() => setShowCode((v) => !v)}
        >
          {'{ }'}
        </button>
      </div>
      <div className="mermaid-zoom" style={{zoom}}>
        <Mermaid key={colorMode} {...props} />
      </div>
      {showCode && (
        <pre className="mermaid-code-view">
          <code>{code}</code>
        </pre>
      )}
    </div>
  );
}
