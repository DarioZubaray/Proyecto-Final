import {themes as prismThemes} from 'prism-react-renderer';
import type {Config} from '@docusaurus/types';
import type * as Preset from '@docusaurus/preset-classic';

// This runs in Node.js - Don't use client-side code here (browser APIs, JSX...)

const config: Config = {
  title: 'Trabajo Final — Guía de desarrollo',
  tagline:
    'Know-how transfer para incorporarse al equipo: instalación, arquitectura, datos, i18n, temas y más',
  favicon: 'img/favicon.ico',

  // Future flags, see https://docusaurus.io/docs/api/docusaurus-config#future
  future: {
    v4: true, // Improve compatibility with the upcoming Docusaurus v4
  },

  url: 'https://dariozubaray.github.io',
  baseUrl: '/Proyecto-Final/',
  trailingSlash: false,

  organizationName: 'DarioZubaray',
  projectName: 'Proyecto-Final',

  onBrokenLinks: 'throw',

  // Mermaid: bloques ```mermaid en Markdown/MDX
  markdown: {
    mermaid: true,
  },

  i18n: {
    defaultLocale: 'es',
    locales: ['es'],
  },

  themes: ['@docusaurus/theme-mermaid'],

  presets: [
    [
      'classic',
      {
        docs: {
          sidebarPath: './sidebars.ts',
          routeBasePath: 'docs',
          // Conservar el prefijo numérico de las carpetas en los IDs y URLs
          // (1-empezar, 2-instalacion, ...) para que coincidan con los enlaces.
          numberPrefixParser: false,
        },
        blog: false,
        theme: {
          customCss: './src/css/custom.css',
        },
      } satisfies Preset.Options,
    ],
  ],

  themeConfig: {
    image: 'img/docusaurus-social-card.jpg',
    colorMode: {
      // Oscuro por defecto en todos los visitantes (sin seguir el sistema).
      defaultMode: 'dark',
      respectPrefersColorScheme: false,
    },
    // Diagramas Mermaid: en modo oscuro usan el tema "dark" (v13: colores
    // por actor sobre fondo oscuro, igual a mermaid.live); en claro, la
    // paleta colorida "default".
    mermaid: {
      theme: {
        light: 'default',
        dark: 'dark',
      },
    },
    navbar: {
      title: 'Trabajo Final — Guía de desarrollo',
      logo: {
        alt: 'Logo del proyecto',
        src: 'img/logo.svg',
      },
      items: [
        {
          type: 'docSidebar',
          sidebarId: 'docsSidebar',
          position: 'left',
          label: 'Documentación',
        },
        {
          type: 'doc',
          docId: '8-tp-carpeta/index',
          position: 'left',
          label: 'Carpeta',
        },
        {
          type: 'doc',
          docId: 'faq',
          position: 'left',
          label: 'FAQ',
        },
      ],
    },
    footer: {
      style: 'dark',
      links: [
        {
          title: 'Documentación',
          items: [
            {
              label: 'Introducción',
              to: '/docs/intro',
            },
            {
              label: 'Arquitectura general',
              to: '/docs/1-empezar/arquitectura-general',
            },
            {
              label: 'FAQ',
              to: '/docs/faq',
            },
          ],
        },
        {
          title: 'Recursos',
          items: [
            {
              label: 'Mermaid Live Editor',
              href: 'https://mermaid.live/',
            },
            {
              label: 'Documentación de Docusaurus',
              href: 'https://docusaurus.io/',
            },
            {
              label: 'Github Repository',
              href: 'https://github.com/DarioZubaray/Proyecto-Final',
            },
          ],
        },
      ],
      copyright: `Copyright © ${new Date().getFullYear()} Proyecto Final — UAI. Documentación construida con Docusaurus.`,
    },
    prism: {
      theme: prismThemes.github,
      darkTheme: prismThemes.dracula,
      additionalLanguages: ['csharp', 'sql', 'powershell', 'bash', 'batch'],
    },
  } satisfies Preset.ThemeConfig,
};

export default config;
