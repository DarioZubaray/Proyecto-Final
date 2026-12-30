# Proyecto Final

**English** | [Español](README.es.md)

[![CircleCI](https://dl.circleci.com/status-badge/img/circleci/7DHGkLmEDcbqoULerZnCjV/RzsQ2Spz3kcyFEmZ8LQqf1/tree/main.svg?style=svg)](https://dl.circleci.com/status-badge/redirect/circleci/7DHGkLmEDcbqoULerZnCjV/RzsQ2Spz3kcyFEmZ8LQqf1/tree/main)
[![Coveralls](https://coveralls.io/repos/github/DarioZubaray/Proyecto-Final/badge.svg?branch=main)](https://coveralls.io/github/DarioZubaray/Proyecto-Final?branch=main)
[![Docs](https://github.com/DarioZubaray/Proyecto-Final/actions/workflows/deploy-docu-site.yml/badge.svg)](https://github.com/DarioZubaray/Proyecto-Final/actions/workflows/deploy-docu-site.yml)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![C#](https://img.shields.io/badge/C%23-14-239120)
![Platform](https://img.shields.io/badge/Platform-Windows-0078D6)

Repository for the **Final Project** course of the **Analista Programador a Distancia** (Distance Programming Analyst) program, Faculty of Information Technology, Universidad Abierta Interamericana (UAI).

- Desktop<br/>
![demos user creation](imgs/demo-user-creation.gif)

- Web<br/>
![demos web](imgs/demo-webapp.gif)

## Repository contents

This repository groups **all the parts** that make up the final project. Each one is described below along with where to find it.

| Part | Location | Description |
|------|----------|-------------|
| **.NET application** | [`src/TrabajoFinal-DarioZubaray/`](src/TrabajoFinal-DarioZubaray/) | Desktop solution (WinForms, **.NET 10**, `net10.0-windows`) with a layered architecture. Includes its own README. |
| **.NET application — README** | [`src/TrabajoFinal-DarioZubaray/README.md`](src/TrabajoFinal-DarioZubaray/README.md) | Documentation of the .NET project: classes, layers, responsibilities, patterns (Composite, Singleton/Multiton, Decorator, Strategy) and SOLID principles. |
| **Database — SQL scripts** | [`src/sql/`](src/sql/) | Ordered scripts to create, populate and query the `DarioZubaray_TF` database. See [`src/sql/README.md`](src/sql/README.md). |
| **Installer** | [`installer/`](installer/) | Desktop installer (Inno Setup) in two modes: offline (self-contained) and online (downloads the .NET 10 Desktop Runtime). See [Installation](#installation-exe). |
| **Images** | [`imgs/`](imgs/) | Images and Gifs required for readme files. |
| **Diagrams (Mermaid Live)** | [`docs/mermaid-live/`](docs/mermaid-live/) | Diagrams in Mermaid format: use cases, classes, ER and login/logout sequences. |
| **Documentation site (Docusaurus)** | [`docs/docu-site/`](docs/docu-site/) | Development guide (know-how transfer) published on GitHub Pages: https://dariozubaray.github.io/Proyecto-Final/ |
| **General documentation (`docs/`)** | [`docs/README.md`](docs/README.md) | Navigation guide for the documentation material (diagrams, EA models and course work). |

## .NET application (`src/TrabajoFinal-DarioZubaray/`)

Solution with the following layered architecture (each layer is a project):

- **GUI** — graphical user interface (WinForms).
- **GUI.Web** — graphical user interface (Webapp).
- **BLL** — business logic and services.
- **DAL** — low-level data access (SQL Server).
- **MPP** — **mapping** layer: transforms database objects (`DataTable`) into **BE** entities (and vice versa).
- **BE** — *Business Entities*: entities, DTOs and the **Composite** pattern for roles/permissions.

![demos app layers](imgs/demo-app-layers.jpg)

Four design patterns stand out:

- **[Composite](https://refactoring.guru/design-patterns/composite)** — `RoleComponentBE` (abstract generic entity), `RoleCompositeBE` (composite) and `PermissionLeafBE` (leaf) represent the roles/permissions hierarchy as a tree.
- **[Singleton](https://refactoring.guru/design-patterns/singleton) / Multiton** — `ServiceLocatorBLL` (services singleton) and `SessionManagerBLL` (sessions multiton, one per user).
- **[Decorator](https://refactoring.guru/design-patterns/decorator)** — `ActivityLoggingDecoratorBLL` wraps an activity (`IActivityLogEntryBE`/`ActivityLogEntryBE`) and, when finished, stores a record in the **Activity History**.
- **[Strategy](https://refactoring.guru/design-patterns/strategy)** — `PasswordHasherBLL` chooses among interchangeable hash algorithms (`BcryptPasswordStrategyBLL` and `LegacySha256PasswordStrategyBLL`) for password encryption/verification. The SHA-256 implementation exists **only once** in the system (`LegacySha256PasswordStrategyBLL.HashPayload`) and is shared with the horizontal integrity check (DVH).

In addition, the application applies the **[SOLID principles](https://en.wikipedia.org/wiki/SOLID)** (SRP, Open/Closed, Liskov, Interface Segregation and Dependency Inversion) — the patterns above materialize them (e.g. **Strategy** implements Open/Closed and enables dependency injection) — all documented in the project README.

For the full detail of classes, layers, responsibilities and patterns, see [`src/TrabajoFinal-DarioZubaray/README.md`](src/TrabajoFinal-DarioZubaray/README.md).

The application also centralizes an **error code catalog** by domain (`ErrorCodesBLL`, prefixes `DB-`, `AUTH-`, `VAL-`, `BIZ-`, `GEN-`, `INT-`) with a **global exception handler** in `Program.cs`. See the section *"Manejo de errores y códigos de error"* in the .NET project README.

It also applies a **Horizontal Verification Digit (DVH)** on the `users`, `evaluations` and `grades` tables: each row stores its SHA-256 in the `dvh` column; on startup the application recomputes the hashes and **blocks access** if it detects rows altered outside the app (only the sysadmin can audit and regenerate them). See the section *"Integridad de datos (DVH)"* in the .NET project README.

## Database (`src/sql/`)

Contains the scripts to create, populate and query the `DarioZubaray_TF` database. Full details in [`src/sql/README.md`](src/sql/README.md). There are **two idempotent scripts**:

1. `01_v1.5.0_CreateTables.sql` — full schema (16 tables, including the `dvh` columns on `users`, `evaluations` and `grades`, plus `users.is_blocked`) + core data (roles, 19-permission matrix, `admin` user, `1.5.0` entry in `schema_versions`).
2. `02_v1.5.0_SeedDemoData.sql` — demo data (test users, students, classrooms, courses, attendance, evaluations, grades, tickets and activity log, with DVH backfill). Optional.

**The application runs `01` on its own at startup** if the database is empty or missing columns (`users.is_blocked`, `users.dvh`, `evaluations.dvh`, `grades.dvh`); `02` is run manually when demo data is wanted. Until v1.4.0 there were incremental scripts `03`–`07` (migrations and rollbacks): they were removed because `01` already applies the final state idempotently over new or existing databases.

**User states (v1.5.0):** `is_active` is the logical delete in the CRUD (hides the user from the grid unless "Show deleted") and `is_blocked` is the lockout after 3 failed attempts (the user stays visible in the grid with status "Blocked" and is unblocked from the edit form). The 3rd failed attempt only sets `is_blocked = 1` without touching `is_active`; the `users` DVH includes `is_blocked` at the end of the payload.

## Installation (`.exe`)

![demos installation](imgs/demo-installer.gif)

The repository includes a desktop installer (Inno Setup, no privilege elevation required) in `installer/Output/`:

| Installer | Description |
|-----------|-------------|
| `Setup-TrabajoFinal-offline.exe` | Recommended. Bundles the .NET 10 runtime (no internet or prior .NET required). |
| `Setup-TrabajoFinal-online.exe` | Lightweight installer; downloads and installs the .NET 10 Desktop Runtime if the machine does not have it. |

The wizard:

1. Asks for the connection string (server and database; defaults `localhost\SQLEXPRESS` / `DarioZubaray_TF`) and stores it in the installed application's `App.config`.
2. Copies script `01` to `{app}\sql` — never `02` (demo data is optional). The database is prepared **on first run**: if it is empty or missing columns, the application runs `01` by itself.
3. Offers to launch the application. On first run, if the database does not exist yet, a dialog offers to **create it from the scripts** or **restore it from a `.bak`** (or cancel and return to the connection settings); if it exists but has no users, the application shows the registration form (CU-03) to create the administrator account; if users already exist, it shows the login (CU-01).

The installation leaves the default administrator `admin` / `admin` (first login and, when needed, to unlock the DVH audit).

For maintenance, the application exposes a CLI: `TrabajoFinal-DarioZubaray.exe --test-connection` (verifies the connection, exits with 0/2) and `--bootstrap [--sql-dir <path>]` (runs the scripts in the directory skipping `02_`, i.e. only `01`; exits with 0/1/2/3). Details of scripts and test data are in [`src/sql/README.md`](src/sql/README.md).

### Test data

| User | Password | Role |
|------|----------|------|
| `admin` | `admin` | Admin (all permissions) — exempt from attempt lockout, the only one who sees the Integrity Audit |
| `dario` | `123` | Admin (all permissions) |
| `coord1`, `coord2`, `coord3` | `123` | Coordinator (CRUD screens) |
| `prof_brooks`, `prof_omh`, `prof_conway`, `prof_pareto`, `prof_amdahl`, `prof_kirchhoff`, `prof_murphy`, `prof_newton` | `123` | Professor (attendance, evaluations, tickets) |
| `user_blocked`, `user_deleted`, `user_1retry`, `user_2retry` | `admin` / `123` | Test data: locked after 3 attempts (`is_blocked`), deleted (`is_active = 0`) and with 1/2 accumulated retries |

## Diagrams (`docs/mermaid-live/`)

![demos diagram flow](imgs/demo-diagram-flow.gif)

These are [Mermaid](https://mermaid.js.org/) files that can be viewed on GitHub or with any tool that supports the format, such as the [Mermaid Live Editor](https://mermaid.live/) (full index in [`docs/README.md`](docs/README.md)):

- `3.1.4.modelo-conceptual.mmd` — conceptual model (BE class diagram, with the Composite).
- `4.1.casos-uso-general.mmd` — general use case diagram (Administrator, Coordinator, Professor and Director).
- `7. diagramas-clases/7.1` to `7.5` — class diagrams per module (security, academic, tickets, activity/integrity, infrastructure), brief view showing the Composite, Strategy, Decorator, Singleton and Multiton patterns.
- `8. diagramas-entidad-relacion/8.1` to `8.3` — entity-relationship model per module (security, academic, tickets).
- `4.2.8.secuencia-crear-curso.mmd` — simple sequence for creating a course (high-level view).
- `4.2.8.secuencia-crear-curso-completo.mmd` — full sequence with the whole chain: Coordinator → CourseBLL → CourseMPP → AccessDAL → SQL Server.
- `6.1.8.secuencia-login.mmd` — simple login sequence (high-level view).
- `6.1.8.secuencia-login-completo.mmd` — full sequence with the whole chain: AuthBLL → UserMPP → AccessDAL → SQL Server, ActivityBLL, PermissionBLL → RoleMPP, SessionManagerBLL, AppPreferencesBLL.
- `6.2.8.secuencia-logout.mmd` — simple logout sequence (high-level view).
- `6.2.8.secuencia-logout-completo.mmd` — full sequence: AppPreferencesBLL (file), SessionManagerBLL (memory), ActivityBLL → ActivityMPP → AccessDAL → SQL Server, CultureHelperBLL, ThemeHelper.

## Useful links

- [UAI - Program website](https://uai.edu.ar/facultades/tecnolog%C3%ADa-inform%C3%A1tica/analista-programador-a-distancia/)
- [C# - Programming Language](https://dotnet.microsoft.com/en-us/languages/csharp)
- [Dotnet - Platform](https://dotnet.microsoft.com/en-us/)
- [SQL Server - Database](https://www.microsoft.com/en/sql-server)
- [Inno setup - Installer](https://jrsoftware.org/inno-setup)
- [Design Patterns](https://refactoring.guru/design-patterns)
- [SOLID principles](https://en.wikipedia.org/wiki/SOLID)
- [Mermaid Live - Online Diagram Editor](https://mermaid.js.org/)
- [Drawio - Online Diagram Editor](https://app.diagrams.net/)
- [Docusaurus - static site generator](https://docusaurus.io/)
- [Docu-site - Documentation Site](https://dariozubaray.github.io/Proyecto-Final/)
- [Git - Version control system](https://git-scm.com/)
