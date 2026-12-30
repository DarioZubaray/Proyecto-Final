# Proyecto Final

[English](README.md) | **Español**

[![CircleCI](https://dl.circleci.com/status-badge/img/circleci/7DHGkLmEDcbqoULerZnCjV/RzsQ2Spz3kcyFEmZ8LQqf1/tree/main.svg?style=svg)](https://dl.circleci.com/status-badge/redirect/circleci/7DHGkLmEDcbqoULerZnCjV/RzsQ2Spz3kcyFEmZ8LQqf1/tree/main)
[![Coveralls](https://coveralls.io/repos/github/DarioZubaray/Proyecto-Final/badge.svg?branch=main)](https://coveralls.io/github/DarioZubaray/Proyecto-Final?branch=main)
[![Docs](https://github.com/DarioZubaray/Proyecto-Final/actions/workflows/deploy-docu-site.yml/badge.svg)](https://github.com/DarioZubaray/Proyecto-Final/actions/workflows/deploy-docu-site.yml)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![C#](https://img.shields.io/badge/C%23-14-239120)
![Platform](https://img.shields.io/badge/Platform-Windows-0078D6)

Repositorio de la materia **Proyecto Final** de la carrera **Analista Programador a Distancia**, Facultad de Tecnología Informática, Universidad Abierta Interamericana (UAI).

- Escritorio<br/>
![demos user creation](imgs/demo-user-creation.gif)

- Web<br/>
![demos web](imgs/demo-webapp.gif)

## Contenido del repositorio

Este repositorio agrupa **todas las partes** que conforman el trabajo final. A continuación se describe cada una y dónde encontrarla.

| Parte | Ubicación | Descripción |
|-------|-----------|-------------|
| **Aplicación .NET** | [`src/TrabajoFinal-DarioZubaray/`](src/TrabajoFinal-DarioZubaray/) | Solución de escritorio (WinForms, **.NET 10**, `net10.0-windows`) con arquitectura en capas. Incluye su propio README. |
| **Aplicación .NET — README** | [`src/TrabajoFinal-DarioZubaray/README.md`](src/TrabajoFinal-DarioZubaray/README.md) | Documentación del proyecto .NET: clases, capas, responsabilidades, patrones (Composite, Singleton/Multiton, Decorator, Strategy) y principios SOLID. |
| **Base de datos — scripts SQL** | [`src/sql/`](src/sql/) | Scripts ordenados para crear, poblar y consultar la base de datos `DarioZubaray_TF`. Ver [`src/sql/README.md`](src/sql/README.md). |
| **Instalador** | [`installer/`](installer/) | Instalador de escritorio (Inno Setup) en dos modos: offline (self-contained) y online (descarga .NET 10 Desktop Runtime). Ver [Instalación](#instalación-exe). |
| **Imagenes** | [`imgs/`](imgs/) | Imagenes and Gifs requiridos para los archivos 'readme'. |
| **Diagramas (Mermaid Live)** | [`docs/mermaid-live/`](docs/mermaid-live/) | Diagramas en formato Mermaid: casos de uso, clases, ER y secuencias de login/logout. |
| **Sitio de documentación (Docusaurus)** | [`docs/docu-site/`](docs/docu-site/) | Guía de desarrollo (know-how transfer) publicada en GitHub Pages: https://dariozubaray.github.io/Proyecto-Final/ |
| **Documentación general (`docs/`)** | [`docs/README.md`](docs/README.md) | Guía de navegación del material de documentación (diagramas, modelos EA y cursada). |

## Aplicación .NET (`src/TrabajoFinal-DarioZubaray/`)

Solución con la siguiente arquitectura en capas (cada capa es un proyecto):

- **GUI** — interfaz gráfica (WinForms).
- **GUI.Web** — interfaz gráfica (Webapp).
- **BLL** — lógica de negocio y servicios.
- **DAL** — acceso a datos de bajo nivel (SQL Server).
- **MPP** — capa de **mapeo**: transforma los objetos de base de datos (`DataTable`) en entidades de **BE** (y viceversa).
- **BE** — *Business Entities*: entidades, DTOs y el patrón **Composite** de roles/permisos.

![demos app layers](imgs/demo-app-layers.jpg)

Se destacan **cuatro** patrones de diseño:

- **[Objeto compuesto (composite)](https://refactoring.guru/es/design-patterns/composite)** — `RoleComponentBE` (entidad genérica abstracta), `RoleCompositeBE` (compuesto) y `PermissionLeafBE` (hoja) representan la jerarquía de roles/permisos como un árbol.
- **[Instancia única (Singleton)](https://refactoring.guru/es/design-patterns/singleton) / Multiton** — `ServiceLocatorBLL` (singleton de servicios) y `SessionManagerBLL` (multiton de sesiones, una por usuario).
- **[Decorador (Decorator)](https://refactoring.guru/es/design-patterns/decorator)** — `ActivityLoggingDecoratorBLL` envuelve una actividad (`IActivityLogEntryBE`/`ActivityLogEntryBE`) y, al finalizar, guarda un registro en el **Historial de Actividad**.
- **[Estrategia (Strategy)](https://refactoring.guru/es/design-patterns/strategy)** — `PasswordHasherBLL` elige entre algoritmos de hash intercambiables (`BcryptPasswordStrategyBLL` y `LegacySha256PasswordStrategyBLL`) para el cifrado/verificación de contraseñas.

Además, la aplicación aplica los **[principios SOLID](https://es.wikipedia.org/wiki/SOLID)** (SRP, Open/Closed, Liskov, Interface Segregation y Dependency Inversion) — los patrones anteriores los materializan (p. ej. **Strategy** hace Open/Closed y facilita la inyección de dependencias) — todo documentado en el README del proyecto.

Para el detalle completo de clases, capas, responsabilidades y patrones, ver [`src/TrabajoFinal-DarioZubaray/README.md`](src/TrabajoFinal-DarioZubaray/README.md).

La aplicación también centraliza un **catálogo de códigos de error** por dominio (`ErrorCodesBLL`, prefijos `DB-`, `AUTH-`, `VAL-`, `BIZ-`, `GEN-`, `INT-`) con un **handler global** de excepciones en `Program.cs`. Ver la sección *"Manejo de errores y códigos de error"* en el README del proyecto .NET.

Además, aplica un **Dígito Verificador Horizontal (DVH)** sobre las tablas `users`, `evaluations` y `grades`: cada fila guarda su SHA-256 en la columna `dvh`; al iniciar, la aplicación recalcula los hashes y **bloquea el acceso** si detecta filas alteradas fuera de la app (solo el sysadmin puede auditarlas y regenerarlas). Ver la sección *"Integridad de datos (DVH)"* en el README del proyecto .NET.

## Base de datos (`src/sql/`)

Contiene los scripts para crear, poblar y consultar la base `DarioZubaray_TF`. Detalle completo en [`src/sql/README.md`](src/sql/README.md). Son **dos scripts idempotentes**:

1. `01_v1.5.0_CreateTables.sql` — esquema completo (16 tablas, con las columnas `dvh` de `users`, `evaluations` y `grades` y `users.is_blocked`) + datos core (roles, matriz de 19 permisos, usuario `admin`, registro `1.5.0` en `schema_versions`).
2. `02_v1.5.0_SeedDemoData.sql` — datos demo (usuarios de prueba, alumnos, aulas, cursos, asistencia, evaluaciones, notas, tickets y bitácora de actividad, con backfill del DVH). Opcional.

**La aplicación aplica `01` sola al iniciar** si la base está vacía o le faltan columnas (`users.is_blocked`, `users.dvh`, `evaluations.dvh`, `grades.dvh`); `02` se corre a mano cuando se quieren los datos demo. Hasta la v1.4.0 había scripts incrementales `03`–`07` (migraciones y rollbacks): se eliminaron porque `01` ya aplica el estado final de forma idempotente sobre bases nuevas o existentes.

**Estado de usuarios (v1.5.0):** `is_active` es la baja lógica del ABM (oculta el usuario de la grilla salvo «Ver eliminados») e `is_blocked` es el bloqueo por 3 intentos fallidos (el usuario sigue visible en la grilla con Estado «Bloqueado» y se desbloquea desde el formulario de edición). El 3er intento fallido solo pone `is_blocked = 1` sin tocar `is_active`; el DVH de `users` incluye `is_blocked` al final del payload.

## Instalación (`.exe`)

![demos installation](imgs/demo-installer.gif)

El repositorio incluye un instalador de escritorio (Inno Setup, sin elevación de privilegios) en `installer/Output/`:

| Instalador | Descripción |
|------------|-------------|
| `Setup-TrabajoFinal-offline.exe` | Recomendado. Incluye .NET 10 runtime (no requiere internet ni .NET previo). |
| `Setup-TrabajoFinal-online.exe` | Instalador liviano; descarga e instala .NET 10 Desktop Runtime si el equipo no lo tiene. |

El asistente:

1. Pide la cadena de conexión (servidor y base de datos; por defecto `localhost\SQLEXPRESS` / `DarioZubaray_TF`) y la guarda en el `App.config` de la aplicación instalada.
2. Copia el script `01` a `{app}\sql` — nunca `02` (los datos demo son opcionales). La base se prepara **al primer arranque**: si está vacía o le faltan columnas, la aplicación ejecuta `01` sola.
3. Ofrece lanzar la aplicación. Al primer arranque, si la base todavía no existe, un diálogo ofrece **crearla desde los scripts** o **restaurarla desde un `.bak`** (o cancelar y volver a la configuración de conexión); si existe pero quedó sin usuarios, la aplicación muestra el formulario de registro (CU-03) para crear la cuenta administradora; si ya hay usuarios, muestra el login (CU-01).

La instalación deja el administrador por defecto `admin` / `admin` (primer inicio y, si hace falta, desbloqueo de la auditoría DVH).

Para mantenimiento, la aplicación expone una CLI: `TrabajoFinal-DarioZubaray.exe --test-connection` (verifica la conexión, sale con 0/2) y `--bootstrap [--sql-dir <ruta>]` (ejecuta los scripts del directorio omitiendo `02_`, es decir solo `01`; sale con 0/1/2/3). El detalle de scripts y datos de prueba está en [`src/sql/README.md`](src/sql/README.md).

### Datos de prueba

| Usuario | Contraseña | Rol |
|---------|-----------|-----|
| `admin` | `admin` | Admin (todos los permisos) — exento de bloqueo por intentos, único que ve la Auditoría de Integridad |
| `dario` | `123` | Admin (todos los permisos) |
| `coord1`, `coord2`, `coord3` | `123` | Coordinador (ABMs) |
| `prof_brooks`, `prof_omh`, `prof_conway`, `prof_pareto`, `prof_amdahl`, `prof_kirchhoff`, `prof_murphy`, `prof_newton` | `123` | Profesor (asistencia, evaluaciones, tickets) |
| `user_blocked`, `user_deleted`, `user_1retry`, `user_2retry` | `admin` / `123` | Datos de prueba: bloqueado por 3 intentos (`is_blocked`), eliminado (`is_active = 0`) y con 1/2 reintentos acumulados |

## Diagramas (`docs/mermaid-live/`)

![demos diagram flow](imgs/demo-diagram-flow.gif)

Son archivos [Mermaid](https://mermaid.js.org/) que pueden visualizarse en GitHub o con herramientas que soporten el formato, como el [Mermaid Live Editor](https://mermaid.live/) (índice completo en [`docs/README.md`](docs/README.md)):

- `3.1.4.modelo-conceptual.mmd` — modelo conceptual (diagrama de clases de BE, con el Composite).
- `4.1.casos-uso-general.mmd` — diagrama general de casos de uso (Administrador, Coordinador, Profesor y Director).
- `7. diagramas-clases/7.1` a `7.5` — diagramas de clases por módulo (seguridad, académico, tickets, actividad/integridad, infraestructura), vista breve con los patrones Composite, Strategy, Decorator, Singleton y Multiton.
- `8. diagramas-entidad-relacion/8.1` a `8.3` — modelo entidad-relación por módulo (seguridad, académico, tickets).
- `4.2.8.secuencia-crear-curso.mmd` — secuencia simple de crear curso (vista de alto nivel).
- `4.2.8.secuencia-crear-curso-completo.mmd` — secuencia completa con toda la cadena: Coordinador → CourseBLL → CourseMPP → AccessDAL → SQL Server.
- `6.1.8.secuencia-login.mmd` — secuencia simple del inicio de sesión (vista de alto nivel).
- `6.1.8.secuencia-login-completo.mmd` — secuencia completa con toda la cadena: AuthBLL → UserMPP → AccessDAL → SQL Server, ActivityBLL, PermissionBLL → RoleMPP, SessionManagerBLL, AppPreferencesBLL.
- `6.2.8.secuencia-logout.mmd` — secuencia simple del cierre de sesión (vista de alto nivel).
- `6.2.8.secuencia-logout-completo.mmd` — secuencia completa: AppPreferencesBLL (archivo), SessionManagerBLL (memoria), ActivityBLL → ActivityMPP → AccessDAL → SQL Server, CultureHelperBLL, ThemeHelper.

## Enlaces útiles

- [UAI - Página de la carrera](https://uai.edu.ar/facultades/tecnolog%C3%ADa-inform%C3%A1tica/analista-programador-a-distancia/)
- [C# - Página del lenguaje](https://dotnet.microsoft.com/es-es/languages/csharp)
- [Dotnet - Página de la platforma](https://dotnet.microsoft.com/es-es/)
- [Sql Server - Página de la base de datos](https://www.microsoft.com/es/sql-server)
- [Inno setup - Instalador](https://jrsoftware.org/inno-setup)
- [Patrones de diseño](https://refactoring.guru/es/design-patterns)
- [Principios SOLID](https://es.wikipedia.org/wiki/SOLID)
- [Mermaid Live - Online Diagram Editor](https://mermaid.js.org/)
- [Drawio - Online Diagram Editor](https://app.diagrams.net/)
- [Docusaurus - Generador de sitio web éstaticos](https://docusaurus.io/)
- [Docu-site - sitio de Documentacion](https://dariozubaray.github.io/Proyecto-Final/)
- [Git - Sistema de control de versión](https://git-scm.com/)
