# Scripts SQL (`src/sql/`)

Scripts para crear, poblar y consultar la base de datos **`DarioZubaray_TF`** (SQL Server).

## Contenido

| Archivo | Descripción |
|---------|-------------|
| [`01_v1.5.0_CreateTables.sql`](01_v1.5.0_CreateTables.sql) | **Esquema completo** (16 tablas: `roles`, `permissions`, `role_permissions`, `role_hierarchy`, `users`, `activity_logs`, `schema_versions`, `classrooms`, `courses`, `course_teachers`, `students`, `course_students`, `attendance`, `tickets`, `evaluations`, `grades`) con las columnas `dvh` de `users`, `evaluations` y `grades` y la columna `users.is_blocked` (v1.5.0). Incluye los datos core: roles (1–4), la matriz de 19 permisos, sus asignaciones por rol, el usuario `admin` por defecto y el registro de `1.5.0` en `schema_versions`. Idempotente: cada `CREATE`/`ALTER`/`INSERT`/`UPDATE` va con su guarda, por lo que puede re-ejecutarse sobre una base nueva **o** existente (en una base previa a v1.5.0 agrega `is_blocked`, crea índices/constraints faltantes, backfillea el DVH de `users` y marca `is_blocked = 1` donde `is_active = 0` y `retries_count >= 3`). |
| [`02_v1.5.0_SeedDemoData.sql`](02_v1.5.0_SeedDemoData.sql) | **Datos demo**: usuarios de prueba (ver tabla abajo), 15 alumnos, aulas, cursos con horario y docentes, inscripciones, asistencia semanal, evaluaciones (3 por curso), notas, tickets y bitácora de actividad, con backfill del DVH de `users`, `evaluations` y `grades`. Idempotente por bloque: puede re-ejecutarse (p. ej. desde *Respaldo y Restauración → Restaurar desde script*) y también sobre una base sembrada con versiones previas (corrige la planilla del curso 5, regenera las notas de perfil y agrega tickets/bitácora que falten). |
| `docker-compose.yml` | SQL Server en contenedor para desarrollo. |

> **Nota**: hasta la v1.4.0 existían los scripts incrementales `03`–`07` (migraciones y rollbacks). Desde v1.5.0 el esquema vive en un único `01` idempotente que se aplica automáticamente al arrancar la aplicación, por lo que esos archivos se eliminaron.

## Instalación

### Opción A — Aplicación (recomendada)

No requiere ejecutar scripts a mano:

- **Base nueva o desactualizada**: al iniciar, la aplicación detecta que faltan tablas o columnas (`users.is_blocked`, `users.dvh`, `evaluations.dvh`, `grades.dvh`) y ejecuta `01` sola (`Program.ProbeDatabase` → `SqlScriptRunner.RunDirectory`, que salta `02_`). Después muestra el formulario de registro (si no hay usuarios) o el login.
- **Instalador `.exe`**: empaqueta `01` en `{app}\sql` y la aplicación lo aplica en el primer arranque. No ejecuta `02` (los datos demo son opcionales).
- **Datos demo**: correr `02` a mano (SSMS, `sqlcmd` o *Restaurar desde script*).

La instalación deja el **administrador por defecto** `admin` / `admin` (creado por `01`), que sirve para el primer inicio de sesión; es además la cuenta que puede desbloquear la auditoría de integridad (DVH) si el sistema detecta filas alteradas fuera de la aplicación.

### Opción B — Scripts manuales

1. [`01_v1.5.0_CreateTables.sql`](01_v1.5.0_CreateTables.sql) — esquema + datos core + registro de `1.5.0`.
2. [`02_v1.5.0_SeedDemoData.sql`](02_v1.5.0_SeedDemoData.sql) — datos demo (opcional).

También existe la CLI: `TrabajoFinal-DarioZubaray.exe --bootstrap [--sql-dir <ruta>]` ejecuta los scripts del directorio **omitiendo `02_`** (es decir, solo `01`).

## Estado de un usuario: `is_active` vs `is_blocked`

Desde v1.5.0 el estado de un usuario se expresa con dos columnas independientes en `users`:

| Columna | Quién la cambia | Significado |
|---------|----------------|-------------|
| `is_active` | ABM de usuarios (alta/baja lógica) | `0` = eliminado (dado de baja); no puede iniciar sesión y no se muestra en la grilla (salvo que se tilda «Ver eliminados»). |
| `is_blocked` | Automático (3 intentos fallidos) o manual (checkbox «Bloqueado» en el formulario de edición) | `1` = bloqueado por exceso de reintentos; no puede iniciar sesión pero **sigue visible** en la grilla con Estado «Bloqueado» y puede desbloquearse desde el formulario. El 3er intento fallido deja `retries_count = 3` y `is_blocked = 1` **sin tocar** `is_active`. |

`retries_count` lleva la cuenta de intentos fallidos consecutivos y se pone en `0` al iniciar sesión bien, al restaurar un usuario eliminado o al desbloquear. El usuario `admin` (nombre, no rol) es exento de bloqueo y de la verificación de estado en el login.

## Convención de nombres

**Tablas v1.0.0** (PascalCase, se mantienen por compatibilidad):
`Roles`, `Permissions`, `RolePermissions`, `RoleHierarchy`, `Users`, `ActivityLogs`, `SchemaVersions`

**Tablas v1.1.0+** (snake_case plural inglés):
`classrooms`, `courses`, `course_teachers`, `course_students`, `attendance`, `tickets`, `students`, `evaluations`, `grades`

**Columnas**: Todas `snake_case` (`start_date`, `day_of_week`, `is_active`, `is_blocked`, etc.)

**Columna `users.dvh`**: Dígito Verificador Horizontal (SHA-256 en hex). Se regenera desde la aplicación en cada INSERT/UPDATE (la orquestación vive en `BLL.DVHHelperBLL`) y se valida al inicio de la aplicación. Debe calcularse con el mismo formato que `BLL.DVHHelperBLL` (valores en orden de columna unidos por `,`, fechas estilo `126` —sin fracción si ms = 0—, `role_id NULL` → vacío) y hashear el payload en **UTF-16LE**, igual que `HASHBYTES('SHA2_256', <NVARCHAR>)`.

Payload de `users` (v1.5.0 — orden exacto, `is_blocked` al final):

```sql
CONCAT(
    CONVERT(NVARCHAR(MAX), u.[id]),          ',',
    u.[user_name],                           ',',
    u.[password_hash],                       ',',
    CASE WHEN u.[is_active] = 1 THEN '1' ELSE '0' END, ',',
    CONVERT(NVARCHAR(MAX), u.[retries_count]), ',',
    CONVERT(NVARCHAR(30), u.[last_update], 126), ',',
    CONVERT(NVARCHAR(30), u.[created_at], 126),  ',',
    CASE WHEN u.[role_id] IS NULL THEN '' ELSE CONVERT(NVARCHAR(MAX), u.[role_id]) END, ',',
    u.[language],                            ',',
    u.[theme],                               ',',
    CASE WHEN u.[is_blocked] = 1 THEN '1' ELSE '0' END
)
```

En C# es `UserBE.GetDvhValues()`: `id, user_name, password_hash, is_active, retries_count, last_update, created_at, role_id, language, theme, is_blocked` (los `bool` se normalizan a `'1'`/`'0'`). La paridad entre ambas expresiones la cubre el test `Dvh_BackfillExpression_MatchesApplicationHash`.

**Columnas `evaluations.dvh` y `grades.dvh`** (v1.4.0): mismo contrato que `users.dvh`, con las columnas de cada tabla menos `dvh`, en orden de columna:

| Tabla | Payload (orden de columna) |
|-------|----------------------------|
| `evaluations` | `id`, `course_id`, `name`, `date` (convertido a `DATETIME` antes del estilo `126`, para igualar `Normalize(DateTime)` de la app), `created_by`, `created_at`, `last_update` |
| `grades` | `id`, `evaluation_id`, `student_id`, `grade` (`DECIMAL(4,2)` → `'7.30'`, igual que el formato invariante de la app) |

Se regeneran en cada alta/modificación de evaluación y notas (`EvaluationBLL.Save` relee la fila desde BD y llama a `DVHHelperBLL.Regenerate`) y se verifican junto al DVH de `users` en el escaneo de integridad (login + formulario de Auditoría de Integridad, con «Aceptar y regenerar»).

## Matriz de permisos por rol (estado final v1.3.0 — 19 permisos)

| Rol | Permisos |
|-----|----------|
| Admin | todos (19) |
| Coordinador | `FORM_STUDENT_MGMT`, `FORM_CURSO_MGMT`, `FORM_CLASSROOM_MGMT`, `FORM_INSCRIPCION_MGMT`, `FORM_ASISTENCIA_VIEW`, `FORM_TICKET_MGMT`, `FORM_TICKET_CREATE` + los 5 base (12) |
| Profesor | `FORM_ASISTENCIA_MGMT`, `FORM_EVAL_MGMT`, `FORM_TICKET_CREATE` + los 5 base (8) |
| Director | `FORM_REPORTS`, `FORM_REPORT_DETAIL` + los 5 base (7) |

Los 5 permisos base (menú Archivo y Ayuda, `is_system = 1`, aplicados **siempre a todos los roles**): `FORM_PREFERENCES`, `FORM_CHANGE_PASS`, `FORM_ACTIVITY_HISTORY`, `FORM_LOGOUT`, `FORM_ABOUT`.

## Usuarios de prueba (seed de `02`)

| Usuario | Contraseña | Rol | Estado |
|---------|-----------|-----|--------|
| `admin` | `admin` | Admin — exento de bloqueo por 3 intentos; único que ve la Auditoría de Integridad | activo |
| `dario` | `123` | Admin | activo |
| `coord1`, `coord2`, `coord3` | `123` | Coordinador | activos |
| `prof_brooks`, `prof_omh`, `prof_conway`, `prof_pareto`, `prof_amdahl`, `prof_kirchhoff`, `prof_murphy`, `prof_newton` | `123` | Profesor | activos |
| `user_blocked` | `admin` | Profesor — `is_blocked = 1` (prueba de login bloqueado; sigue visible en la grilla como «Bloqueado») | activo pero bloqueado |
| `user_deleted` | `123` | Coordinador — `is_active = 0` (prueba de baja lógica; no aparece en la grilla salvo «Ver eliminados») | eliminado |
| `user_1retry`, `user_2retry` | `123` | Coordinador / Admin — con 1 y 2 reintentos fallidos acumulados (prueba de bloqueo por contraseña) | activos |

> Los alumnos **no son usuarios ni actores del sistema**: se gestionan en la tabla `students` (menú Administración → Alumnos, permiso `FORM_STUDENT_MGMT`). El seed trae 15 filas (`ids` 1–15, nombres `juan` a `enzo`).

## Cursos de prueba (Ago-Dic 2026, seed de `02`)

| Curso | Aula | Día | Horario | Docentes | Alumnos |
|-------|------|-----|---------|----------|---------|
| Ingles A1 | Aula 101 | Lunes | 08:00-10:00 | brooks, omh | 5 |
| Ingles B1 | Aula 102 | Miércoles | 10:00-12:00 | conway | 3 |
| Frances A1 | Aula 201 | Martes | 14:00-16:00 | pareto | 4 |
| Portugues A1 | Laboratorio 1 | Jueves | 18:00-20:00 | amdahl, kirchhoff | 3 |
| Italiano A1 | Aula 101 | Viernes | 09:00-11:00 | murphy | 2 |

## Datos académicos del seed (informes del director)

`02` carga los datos académicos que alimentan los informes (Rendimiento Académico, Asistencia por curso y Notas por curso):

| Dato | Filas | Detalle |
|------|-------|---------|
| Asistencia | 161 | 2–10 sesiones por curso (ago–oct 2026), fechas alineadas al día del curso; presencia determinística (~80 %), con un alumno al 50 % (romina, curso 2) para que el porcentaje más bajo se note en el informe de rendimiento. |
| Evaluaciones | 15 | `Parcial 1`, `Parcial 2` y `Final` por curso, creadas por el docente del curso. |
| Notas | 44 | Una por alumno inscripto y evaluación (rango 4.00–10.00); se omiten 4 para mostrar alumnos con menos notas que evaluaciones y julieta (curso 3) queda sin notas (leyenda «Sin notas»). Un alumno por curso queda con promedio menor a 6, de modo que el donut de aprobados/rechazados muestra la porción roja en los 5 cursos. |
| Tickets | 6 | 2 originales + 4 en español (abiertos y cerrados, de `dario`, `dir_schwarzenegger`, `coord1`, `coord3` y `prof_brooks`), con cierre trazado. |
| Bitácora de actividad | 48 | Sesiones completas (`LOGIN` / `FORM_ACCESS` / `LOGOUT`) de `admin` (15), `dario` (10), `dir_schwarzenegger` (9), `coord1` (7) y `prof_brooks` (7): el Historial de Actividad se consulta por usuario y pagina a 10 filas. |

Con esto los informes muestran porcentajes de asistencia, cantidades de notas y promedios desde la primera carga, y los gráficos (donut, histograma y barras) tienen distribución de datos real.
