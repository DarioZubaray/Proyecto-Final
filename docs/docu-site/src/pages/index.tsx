import type {ReactNode} from 'react';
import clsx from 'clsx';
import Link from '@docusaurus/Link';
import useDocusaurusContext from '@docusaurus/useDocusaurusContext';
import Layout from '@theme/Layout';
import Heading from '@theme/Heading';

import styles from './index.module.css';

const features = [
  {
    title: 'Cómo se instala y arranca',
    description:
      'Instalador offline/online, bootstrap del esquema, CLI de mantenimiento y el flujo completo de Program.Main.',
    to: '/docs/2-instalacion/instalador',
  },
  {
    title: 'Arquitectura en capas',
    description:
      'GUI → BLL → MPP → DAL → BE, patrones de diseño (Composite, Multiton, Decorator, Strategy) y SOLID.',
    to: '/docs/4-arquitectura/capas',
  },
  {
    title: 'Datos, i18n y temas',
    description:
      'Conexión a SQL Server, guardado end-to-end, DVH, internacionalización (es/en/pt-BR) y temas de color.',
    to: '/docs/5-datos/conexion-bd',
  },
  {
    title: 'Logging y errores',
    description:
      'Historial de actividad con Decorator, logs de diagnóstico y el catálogo centralizado de códigos de error.',
    to: '/docs/7-logging-y-errores/historial-de-actividad',
  },
  {
    title: 'Pruebas',
    description:
      'BLL.Tests con mocks (sin base) y MPP.Tests de integración contra SQL Server, con MSTest + Moq.',
    to: '/docs/pruebas',
  },
  {
    title: 'FAQ de defensa',
    description:
      'Preguntas típicas de la defensa del TP con respuestas: por qué cada decisión y cómo funciona cada parte.',
    to: '/docs/faq-defensa',
  },
];

function HomepageHeader() {
  const {siteConfig} = useDocusaurusContext();
  return (
    <header className={clsx('hero hero--primary', styles.heroBanner)}>
      <div className="container">
        <Heading as="h1" className="hero__title">
          {siteConfig.title}
        </Heading>
        <p className="hero__subtitle">{siteConfig.tagline}</p>
        <div className={styles.buttons}>
          <Link
            className="button button--secondary button--lg"
            to="/docs/intro">
            Comenzar →
          </Link>
          <Link
            className="button button--outline button--secondary button--lg"
            to="/docs/faq-defensa"
            style={{marginLeft: '1rem'}}>
            FAQ de defensa
          </Link>
        </div>
      </div>
    </header>
  );
}

export default function Home(): ReactNode {
  const {siteConfig} = useDocusaurusContext();
  return (
    <Layout
      title={siteConfig.title}
      description="Know-how transfer para incorporarse al equipo del Trabajo Final: instalación, arquitectura en capas, conexión a datos, i18n, temas y más.">
      <HomepageHeader />
      <main>
        <section className={styles.features}>
          <div className="container">
            <div className="row">
              {features.map((feature) => (
                <div key={feature.title} className={clsx('col col--4', styles.featureItem)}>
                  <Heading as="h3">{feature.title}</Heading>
                  <p>{feature.description}</p>
                  <Link to={feature.to}>Ver documentación →</Link>
                </div>
              ))}
            </div>
          </div>
        </section>
      </main>
    </Layout>
  );
}
