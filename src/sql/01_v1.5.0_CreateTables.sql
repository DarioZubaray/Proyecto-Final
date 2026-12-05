USE DarioZubaray_TF;
GO

-- =============================================
-- CREATE v1.5.0: Esquema completo + datos core
--
-- Cadena de instalacion / actualizacion:
--   01                            (instalador / arranque de la app)
--   01 -> 02                      (demo / desarrollo, con datos de prueba)
--
-- Contenido:
--   a) 16 tablas del sistema (con las columnas dvh de
--      users, evaluations y grades)
--   b) users.is_blocked: bloqueo por exceso de intentos
--      fallidos, separado de is_active (baja logica del ABM)
--   c) Seed estructural: roles, permisos y matriz de permisos
--   d) Usuario administrador por defecto (user: admin / pass: admin)
--   e) Migracion de bases previas: columna is_blocked + datos de
--      usuarios bloqueados + recomputo del DVH con el payload nuevo
--   f) Registro de la version 1.5.0 en [schema_versions]
--
-- Idempotente: cada CREATE/INSERT/ALTER/UPDATE va con su guarda,
-- por lo que puede re-ejecutarse sobre una base ya creada. La
-- aplicacion lo corre sola al arrancar si detecta una base sin el
-- esquema actual (ver GUI.Program.ProbeDatabase).
-- =============================================

-- =============================================
-- LOTE 1: CREATE de las 16 tablas (guardado por tabla)
-- =============================================

-- 1.1 Roles
IF OBJECT_ID('dbo.roles', 'U') IS NULL
CREATE TABLE [dbo].[roles] (
	[id]   INT            NOT NULL PRIMARY KEY IDENTITY(1,1),
	[name] NVARCHAR(100)  NOT NULL UNIQUE
);

-- 1.2 Permisos
IF OBJECT_ID('dbo.permissions', 'U') IS NULL
CREATE TABLE [dbo].[permissions] (
	[id]          INT            NOT NULL PRIMARY KEY IDENTITY(1,1),
	[name]        NVARCHAR(100)  NOT NULL UNIQUE,
	[label]       NVARCHAR(100)  NOT NULL,
	[description] NVARCHAR(256)  NULL,
	[is_system]   BIT            NOT NULL DEFAULT 0
);

-- 1.3 Relacion Roles <-> Permisos (N:N)
IF OBJECT_ID('dbo.role_permissions', 'U') IS NULL
CREATE TABLE [dbo].[role_permissions] (
	[role_id]       INT NOT NULL,
	[permission_id] INT NOT NULL,
	PRIMARY KEY ([role_id], [permission_id]),
	CONSTRAINT fk_role_permissions_roles       FOREIGN KEY ([role_id])       REFERENCES [dbo].[roles]([id]),
	CONSTRAINT fk_role_permissions_permissions FOREIGN KEY ([permission_id]) REFERENCES [dbo].[permissions]([id])
);

-- 1.4 Jerarquia de roles
IF OBJECT_ID('dbo.role_hierarchy', 'U') IS NULL
CREATE TABLE [dbo].[role_hierarchy] (
	[parent_role_id] INT NOT NULL,
	[child_role_id]  INT NOT NULL,
	PRIMARY KEY ([parent_role_id], [child_role_id]),
	CONSTRAINT fk_role_hierarchy_parent FOREIGN KEY ([parent_role_id]) REFERENCES [dbo].[roles]([id]),
	CONSTRAINT fk_role_hierarchy_child  FOREIGN KEY ([child_role_id])  REFERENCES [dbo].[roles]([id])
);

-- 1.5 Usuarios (con DVH y estado final)
--     is_active = baja logica del ABM; is_blocked = bloqueo
--     por intentos fallidos (los dos son independientes).
IF OBJECT_ID('dbo.users', 'U') IS NULL
CREATE TABLE [dbo].[users] (
	[id]            INT            NOT NULL PRIMARY KEY IDENTITY(1,1),
	[user_name]     NVARCHAR(100)  NOT NULL,
	[password_hash] NVARCHAR(256)  NOT NULL,
	[is_active]     BIT            NOT NULL DEFAULT 1,
	[is_blocked]    BIT            NOT NULL DEFAULT 0,
	[retries_count] INT            NOT NULL DEFAULT 0,
	[last_update]   DATETIME       NOT NULL,
	[created_at]    DATETIME       NOT NULL DEFAULT GETDATE(),
	[role_id]       INT            NULL,
	[language]      NVARCHAR(10)   NOT NULL DEFAULT 'es',
	[theme]         NVARCHAR(20)   NOT NULL DEFAULT 'System',
	[dvh]           NVARCHAR(64)   NULL,
	CONSTRAINT fk_users_roles FOREIGN KEY ([role_id]) REFERENCES [dbo].[roles]([id])
);

-- 1.6 Bitacora de actividad
IF OBJECT_ID('dbo.activity_logs', 'U') IS NULL
CREATE TABLE [dbo].[activity_logs] (
	[id]          INT            NOT NULL PRIMARY KEY IDENTITY(1,1),
	[user_id]     INT            NOT NULL,
	[action]      NVARCHAR(64)   NOT NULL,
	[form_name]   NVARCHAR(100)  NULL,
	[description] NVARCHAR(256)  NULL,
	[created_at]  DATETIME       NOT NULL DEFAULT GETDATE(),
	CONSTRAINT fk_activity_logs_users FOREIGN KEY ([user_id]) REFERENCES [dbo].[users]([id])
);

-- 1.7 Tabla de versiones de migracion
IF OBJECT_ID('dbo.schema_versions', 'U') IS NULL
CREATE TABLE [dbo].[schema_versions] (
	[id]          INT            NOT NULL PRIMARY KEY IDENTITY(1,1),
	[version]     NVARCHAR(20)   NOT NULL,
	[script_name] NVARCHAR(200)  NOT NULL,
	[applied_at]  DATETIME       NOT NULL DEFAULT GETDATE()
);

-- 1.8 Aulas
IF OBJECT_ID('dbo.classrooms', 'U') IS NULL
CREATE TABLE [dbo].[classrooms] (
	[id]           INT            NOT NULL PRIMARY KEY IDENTITY(1,1),
	[name]         NVARCHAR(100)  NOT NULL,
	[capacity]     INT            NOT NULL,
	[is_active]    BIT            NOT NULL DEFAULT 1,
	[created_at]   DATETIME       NOT NULL DEFAULT GETDATE(),
	[last_update]  DATETIME       NOT NULL DEFAULT GETDATE()
);

-- 1.9 Cursos
IF OBJECT_ID('dbo.courses', 'U') IS NULL
CREATE TABLE [dbo].[courses] (
	[id]            INT            NOT NULL PRIMARY KEY IDENTITY(1,1),
	[name]          NVARCHAR(200)  NOT NULL,
	[description]   NVARCHAR(500)  NULL,
	[start_date]    DATETIME       NOT NULL,
	[end_date]      DATETIME       NOT NULL,
	[classroom_id]  INT            NOT NULL,
	[day_of_week]   INT            NULL,
	[start_time]    TIME           NULL,
	[end_time]      TIME           NULL,
	[is_active]     BIT            NOT NULL DEFAULT 1,
	[created_at]    DATETIME       NOT NULL DEFAULT GETDATE(),
	[last_update]   DATETIME       NOT NULL DEFAULT GETDATE(),
	CONSTRAINT fk_courses_classrooms FOREIGN KEY ([classroom_id]) REFERENCES [dbo].[classrooms]([id])
);

-- 1.10 Profesores por curso (N:N)
IF OBJECT_ID('dbo.course_teachers', 'U') IS NULL
CREATE TABLE [dbo].[course_teachers] (
	[id]           INT      NOT NULL PRIMARY KEY IDENTITY(1,1),
	[course_id]    INT      NOT NULL,
	[teacher_id]   INT      NOT NULL,
	[is_active]    BIT      NOT NULL DEFAULT 1,
	[created_at]   DATETIME NOT NULL DEFAULT GETDATE(),
	CONSTRAINT fk_course_teachers_courses FOREIGN KEY ([course_id])  REFERENCES [dbo].[courses]([id]),
	CONSTRAINT fk_course_teachers_users   FOREIGN KEY ([teacher_id]) REFERENCES [dbo].[users]([id])
);

-- 1.11 Alumnos (entidad propia; no son usuarios)
IF OBJECT_ID('dbo.students', 'U') IS NULL
CREATE TABLE [dbo].[students] (
	[id]            INT            IDENTITY(1,1) NOT NULL,
	[first_name]    NVARCHAR(100)  NOT NULL,
	[last_name]     NVARCHAR(100)  NOT NULL,
	[document]      NVARCHAR(20)   NOT NULL,
	[email]         NVARCHAR(150)  NULL,
	[phone]         NVARCHAR(50)   NULL,
	[is_active]     BIT            NOT NULL,
	[created_at]    DATETIME       NOT NULL,
	[last_update]   DATETIME       NOT NULL,
	CONSTRAINT [pk_students] PRIMARY KEY ([id]),
	CONSTRAINT [uq_students_document] UNIQUE ([document])
);

-- 1.12 Inscripciones (FK a students)
IF OBJECT_ID('dbo.course_students', 'U') IS NULL
CREATE TABLE [dbo].[course_students] (
	[id]           INT      NOT NULL PRIMARY KEY IDENTITY(1,1),
	[course_id]    INT      NOT NULL,
	[student_id]   INT      NOT NULL,
	[is_active]    BIT      NOT NULL DEFAULT 1,
	[created_at]   DATETIME NOT NULL DEFAULT GETDATE(),
	CONSTRAINT fk_course_students_courses FOREIGN KEY ([course_id])  REFERENCES [dbo].[courses]([id]),
	CONSTRAINT fk_course_students_students FOREIGN KEY ([student_id]) REFERENCES [dbo].[students]([id])
);

-- 1.13 Asistencia (FK a students)
IF OBJECT_ID('dbo.attendance', 'U') IS NULL
CREATE TABLE [dbo].[attendance] (
	[id]           INT      NOT NULL PRIMARY KEY IDENTITY(1,1),
	[course_id]    INT      NOT NULL,
	[student_id]   INT      NOT NULL,
	[date]         DATE     NOT NULL,
	[is_present]   BIT      NOT NULL DEFAULT 0,
	[created_at]   DATETIME NOT NULL DEFAULT GETDATE(),
	CONSTRAINT fk_attendance_courses FOREIGN KEY ([course_id])  REFERENCES [dbo].[courses]([id]),
	CONSTRAINT fk_attendance_students FOREIGN KEY ([student_id]) REFERENCES [dbo].[students]([id]),
	CONSTRAINT uq_attendance_unique  UNIQUE ([course_id], [student_id], [date])
);

-- 1.14 Tickets
IF OBJECT_ID('dbo.tickets', 'U') IS NULL
CREATE TABLE [dbo].[tickets] (
	[id]          INT            NOT NULL PRIMARY KEY IDENTITY(1,1),
	[user_id]     INT            NOT NULL,
	[subject]     NVARCHAR(200)  NOT NULL,
	[description] NVARCHAR(MAX)  NOT NULL,
	[is_closed]   BIT            NOT NULL DEFAULT 0,
	[created_at]  DATETIME       NOT NULL DEFAULT GETDATE(),
	[closed_at]   DATETIME       NULL,
	[closed_by]   INT            NULL,
	CONSTRAINT fk_tickets_user FOREIGN KEY ([user_id]) REFERENCES [dbo].[users]([id]),
	CONSTRAINT fk_tickets_closed_by FOREIGN KEY ([closed_by]) REFERENCES [dbo].[users]([id])
);

-- 1.15 Evaluaciones (con DVH, estado final)
IF OBJECT_ID('dbo.evaluations', 'U') IS NULL
CREATE TABLE [dbo].[evaluations] (
	[id]           INT            IDENTITY(1,1) NOT NULL,
	[course_id]    INT            NOT NULL,
	[name]         NVARCHAR(200)  NOT NULL,
	[date]         DATE           NOT NULL,
	[created_by]   INT            NOT NULL,
	[created_at]   DATETIME       NOT NULL,
	[last_update]  DATETIME       NOT NULL,
	[dvh]          NVARCHAR(64)   NULL,
	CONSTRAINT [pk_evaluations] PRIMARY KEY ([id]),
	CONSTRAINT [fk_evaluations_courses] FOREIGN KEY ([course_id]) REFERENCES [dbo].[courses]([id]),
	CONSTRAINT [fk_evaluations_users] FOREIGN KEY ([created_by]) REFERENCES [dbo].[users]([id])
);

-- 1.16 Notas (0 a 10, unica por alumno y evaluacion; con DVH)
IF OBJECT_ID('dbo.grades', 'U') IS NULL
CREATE TABLE [dbo].[grades] (
	[id]             INT           IDENTITY(1,1) NOT NULL,
	[evaluation_id]  INT           NOT NULL,
	[student_id]     INT           NOT NULL,
	[grade]          DECIMAL(4,2)  NOT NULL,
	[dvh]            NVARCHAR(64)  NULL,
	CONSTRAINT [pk_grades] PRIMARY KEY ([id]),
	CONSTRAINT [fk_grades_evaluations] FOREIGN KEY ([evaluation_id]) REFERENCES [dbo].[evaluations]([id]),
	CONSTRAINT [fk_grades_students]    FOREIGN KEY ([student_id])    REFERENCES [dbo].[students]([id]),
	CONSTRAINT [uq_grades_evaluation_student] UNIQUE ([evaluation_id], [student_id]),
	CONSTRAINT [ck_grades_range] CHECK ([grade] >= 0 AND [grade] <= 10)
);

GO

-- =============================================
-- LOTE 2: indices, constraints y columnas faltantes
-- (bases previas sin is_blocked / sin dvh)
-- =============================================

IF NOT EXISTS (
	SELECT 1 FROM [sys].[key_constraints]
	WHERE [name] = 'uq_users_username'
	  AND [parent_object_id] = OBJECT_ID('dbo.users')
)
	ALTER TABLE [dbo].[users] ADD CONSTRAINT uq_users_username UNIQUE ([user_name]);

-- Bases creadas antes de v1.5.0: la tabla users existe sin is_blocked.
IF COL_LENGTH('dbo.users', 'is_blocked') IS NULL
	ALTER TABLE [dbo].[users] ADD [is_blocked] BIT NOT NULL DEFAULT 0;

-- Bases creadas antes de v1.4.0: evaluations/grades sin dvh.
IF OBJECT_ID('dbo.grades', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.grades', 'dvh') IS NULL
	ALTER TABLE [dbo].[grades] ADD [dvh] NVARCHAR(64) NULL;

IF OBJECT_ID('dbo.evaluations', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.evaluations', 'dvh') IS NULL
	ALTER TABLE [dbo].[evaluations] ADD [dvh] NVARCHAR(64) NULL;

IF NOT EXISTS (
	SELECT 1 FROM [sys].[indexes]
	WHERE [name] = 'ix_activity_logs_user_created'
	  AND [object_id] = OBJECT_ID('dbo.activity_logs')
)
	CREATE INDEX ix_activity_logs_user_created ON [dbo].[activity_logs] ([user_id], [created_at] DESC);

IF NOT EXISTS (
	SELECT 1 FROM [sys].[indexes]
	WHERE [name] = 'ix_students_name'
	  AND [object_id] = OBJECT_ID('dbo.students')
)
	CREATE INDEX ix_students_name ON [dbo].[students] ([last_name], [first_name]);

IF NOT EXISTS (
	SELECT 1 FROM [sys].[indexes]
	WHERE [name] = 'ix_tickets_user_created'
	  AND [object_id] = OBJECT_ID('dbo.tickets')
)
	CREATE INDEX ix_tickets_user_created ON [dbo].[tickets] ([user_id], [created_at] DESC);

IF NOT EXISTS (
	SELECT 1 FROM [sys].[indexes]
	WHERE [name] = 'ix_tickets_is_closed'
	  AND [object_id] = OBJECT_ID('dbo.tickets')
)
	CREATE INDEX ix_tickets_is_closed ON [dbo].[tickets] ([is_closed], [created_at] DESC);

IF NOT EXISTS (
	SELECT 1 FROM [sys].[indexes]
	WHERE [name] = 'ix_evaluations_course'
	  AND [object_id] = OBJECT_ID('dbo.evaluations')
)
	CREATE INDEX ix_evaluations_course ON [dbo].[evaluations] ([course_id], [date]);

GO

-- =============================================
-- LOTE 3: seeds estructurales (roles, permisos, admin)
-- =============================================

SET IDENTITY_INSERT [dbo].[roles] ON;

INSERT INTO [dbo].[roles] ([id], [name])
SELECT v.[id], v.[name]
FROM (VALUES
	(1, 'Admin'),
	(2, 'Coordinador'),
	(3, 'Profesor'),
	(4, 'Director')
) AS v([id], [name])
WHERE NOT EXISTS (
	SELECT 1 FROM [dbo].[roles] r WHERE r.[id] = v.[id]
);

SET IDENTITY_INSERT [dbo].[roles] OFF;

INSERT INTO [dbo].[permissions] (name, label, description, is_system)
SELECT v.name, v.label, v.description, v.is_system
FROM (VALUES
	('FORM_PREFERENCES',      'Preferencias',            'Formulario de idioma/tema',                                   1),
	('FORM_CHANGE_PASS',      'Cambiar Contraseña',      'Formulario de cambio de contraseña',                          1),
	('FORM_ACTIVITY_HISTORY', 'Historial de Actividad',  'Bitacora de actividad del usuario',                           1),
	('FORM_LOGOUT',           'Cerrar Sesion',           'Cierre de sesion desde el menu principal',                    1),

	('FORM_USER_MGMT',        'ABM Usuarios',            'Formulario de gestion de usuarios',                           0),
	('FORM_ROLE_MGMT',        'ABM Roles',               'Formulario de gestion de roles',                              0),
	('FORM_STUDENT_MGMT',     'ABM Alumnos',             'Formulario de gestion de alumnos',                            0),
	('FORM_CLASSROOM_MGMT',   'ABM Aulas',               'Formulario de gestion de aulas',                              0),
	('FORM_CURSO_MGMT',       'ABM Cursos',              'Formulario de gestion de cursos',                             0),
	('FORM_INSCRIPCION_MGMT', 'ABM Inscripciones',       'Formulario de gestion de inscripciones de alumnos a cursos',  0),
	('FORM_BACKUP_MGMT',      'Respaldo y Restauracion', 'Generacion de respaldos y restauración de la base de datos',  0),

	('FORM_TICKET_MGMT',      'Gestion de Tickets',      'Listar y cerrar tickets de todos los usuarios',               0),
	('FORM_TICKET_CREATE',    'Crear Tickets',           'Alta de tickets de soporte (Coordinador y Profesor)',         0),

	('FORM_ASISTENCIA_MGMT',  'Asistencia',              'Registro de asistencia de alumnos en clases',                 0),
	('FORM_ASISTENCIA_VIEW',  'Ver Asistencia',          'Consulta de asistencia de alumnos',                           0),
	('FORM_EVAL_MGMT',        'Evaluaciones',            'Registro de evaluaciones y notas de los cursos del profesor',  0),

	('FORM_REPORTS',          'Reportes',                'Formulario de reportes',                                      0),
	('FORM_REPORT_DETAIL',    'Informes Personalizados', 'Generacion y exportacion de informes academicos por curso',   0),

	('FORM_ABOUT',            'Acerca de',               'Ventana acerca de la aplicacion',                             1)
) AS v(name, label, description, is_system)
WHERE NOT EXISTS (
	SELECT 1 FROM [dbo].[permissions] p WHERE p.[name] = v.name
);

-- Los 5 permisos base son de sistema: se aplican siempre a todo rol
UPDATE [dbo].[permissions]
SET [is_system] = 1
WHERE [name] IN ('FORM_PREFERENCES', 'FORM_CHANGE_PASS', 'FORM_ACTIVITY_HISTORY', 'FORM_LOGOUT', 'FORM_ABOUT');

-- Admin (1): todos los permisos
INSERT INTO [dbo].[role_permissions] (role_id, permission_id)
SELECT 1, p.id FROM [dbo].[permissions] p
WHERE p.name NOT IN
('FORM_ASISTENCIA_MGMT', 'FORM_EVAL_MGMT')
AND NOT EXISTS (
	SELECT 1 FROM [dbo].[role_permissions] rp
	WHERE rp.role_id = 1 AND rp.permission_id = p.id
);

-- Coordinador (2): tareas diarias (sin ABM de usuarios/roles ni reportes)
INSERT INTO [dbo].[role_permissions] (role_id, permission_id)
SELECT 2, p.id FROM [dbo].[permissions] p
WHERE p.name IN
('FORM_STUDENT_MGMT', 'FORM_CURSO_MGMT', 'FORM_CLASSROOM_MGMT', 'FORM_INSCRIPCION_MGMT', 'FORM_ASISTENCIA_VIEW', 'FORM_TICKET_MGMT', 'FORM_TICKET_CREATE',
'FORM_PREFERENCES', 'FORM_CHANGE_PASS', 'FORM_ACTIVITY_HISTORY', 'FORM_LOGOUT', 'FORM_ABOUT')
AND NOT EXISTS (
	SELECT 1 FROM [dbo].[role_permissions] rp
	WHERE rp.role_id = 2 AND rp.permission_id = p.id
);

-- Profesor (3): operador de asistencia/evaluaciones + creacion de tickets
INSERT INTO [dbo].[role_permissions] (role_id, permission_id)
SELECT 3, p.id FROM [dbo].[permissions] p
WHERE p.name IN
('FORM_ASISTENCIA_MGMT', 'FORM_EVAL_MGMT', 'FORM_TICKET_CREATE',
'FORM_PREFERENCES', 'FORM_CHANGE_PASS', 'FORM_ACTIVITY_HISTORY', 'FORM_LOGOUT', 'FORM_ABOUT')
AND NOT EXISTS (
	SELECT 1 FROM [dbo].[role_permissions] rp
	WHERE rp.role_id = 3 AND rp.permission_id = p.id
);

-- Director (4): solo consulta de reportes
INSERT INTO [dbo].[role_permissions] (role_id, permission_id)
SELECT 4, p.id FROM [dbo].[permissions] p
WHERE p.name IN
('FORM_REPORTS', 'FORM_REPORT_DETAIL',
'FORM_PREFERENCES', 'FORM_CHANGE_PASS', 'FORM_ACTIVITY_HISTORY', 'FORM_LOGOUT', 'FORM_ABOUT')
AND NOT EXISTS (
	SELECT 1 FROM [dbo].[role_permissions] rp
	WHERE rp.role_id = 4 AND rp.permission_id = p.id
);

-- =============================================
-- Usuario administrador por defecto
--
-- Hash BCrypt para password "admin":$2a$11$h9OQXeWvXFC29T2cytB8HemgdlZQG35mnA6bmyZMTx3RNOMahmI0G
--
-- Es el unico usuario que desbloquea el sistema cuando
-- el DVH detecta una inconsistencia (rol Admin con todos
-- los permisos, exento de bloqueo por reintentos).
-- El dvh se completa en el LOTE 5 (backfill SHA-256).
-- =============================================
IF NOT EXISTS (SELECT 1 FROM [dbo].[users] WHERE [user_name] = 'admin')
	INSERT INTO [dbo].[users]
		([user_name], [password_hash], [is_active], [retries_count], [last_update], [created_at], [role_id], [language], [theme])
	VALUES
		('admin',
		 '$2a$11$h9OQXeWvXFC29T2cytB8HemgdlZQG35mnA6bmyZMTx3RNOMahmI0G',
		 1, 0, GETDATE(), GETDATE(),
		 (SELECT [id] FROM [dbo].[roles] WHERE [name] = 'Admin'),
		 'es', 'System');

-- =============================================
-- Registrar la version 1.5.0
-- =============================================
IF NOT EXISTS (
	SELECT 1 FROM [dbo].[schema_versions]
	WHERE [script_name] = '01_v1.5.0_CreateTables.sql'
)
	INSERT INTO [dbo].[schema_versions] ([version], [script_name], [applied_at])
	VALUES ('1.5.0', '01_v1.5.0_CreateTables.sql', GETDATE());

GO

-- =============================================
-- LOTE 4: migracion de datos de bases previas
--
-- Las bases creadas antes de v1.5.0 marcan como bloqueados a los
-- usuarios que estaban desactivados por exceso de intentos
-- (is_active = 0 con retries_count en el maximo). El resto de los
-- desactivados quedan como baja logica del ABM (is_active = 0).
-- =============================================
IF COL_LENGTH('dbo.users', 'is_blocked') IS NOT NULL
	UPDATE [dbo].[users]
	SET [is_blocked] = 1
	WHERE [is_active] = 0
	  AND [retries_count] >= 3;

GO

-- =============================================
-- LOTE 5: backfill del digito verificador (DVH)
--
-- Serializacion canonica de BLL.DVHHelperBLL: payload de
-- UserBE.GetDvhValues() = columnas de la fila en orden fijo
-- (id, user_name, password_hash, is_active, retries_count,
-- last_update, created_at, role_id, language, theme, is_blocked),
-- unidas por coma; fechas estilo 126 (sin fraccion si ms = 0);
-- role_id NULL -> vacio; SHA2_256 sobre NVARCHAR (UTF-16LE).
--
-- El DVH de users se recalcula SIEMPRE (incondicional): al
-- agregar is_blocked al payload, los hashes ya persistidos de
-- bases previas quedarian desalineados. evaluations/grades solo
-- se completan si estan en NULL (su payload no cambio).
-- =============================================
IF OBJECT_ID('dbo.users', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.users', 'is_blocked') IS NOT NULL
BEGIN
	UPDATE u
	SET u.[dvh] = LOWER(CONVERT(VARCHAR(64),
		HASHBYTES('SHA2_256',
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
		), 2))
	FROM [dbo].[users] u;
END

IF OBJECT_ID('dbo.evaluations', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.evaluations', 'dvh') IS NOT NULL
BEGIN
    UPDATE e
    SET e.[dvh] = LOWER(CONVERT(VARCHAR(64),
        HASHBYTES('SHA2_256',
            CONCAT(
                CONVERT(NVARCHAR(MAX), e.[id]),                ',',
                CONVERT(NVARCHAR(MAX), e.[course_id]),         ',',
                e.[name],                                      ',',
                CONVERT(NVARCHAR(30), CAST(e.[date] AS DATETIME), 126), ',',
                CONVERT(NVARCHAR(MAX), e.[created_by]),        ',',
                CONVERT(NVARCHAR(30), e.[created_at], 126),    ',',
                CONVERT(NVARCHAR(30), e.[last_update], 126)
            )
        ), 2))
    FROM [dbo].[evaluations] e
    WHERE e.[dvh] IS NULL;
END

IF OBJECT_ID('dbo.grades', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.grades', 'dvh') IS NOT NULL
BEGIN
    UPDATE g
    SET g.[dvh] = LOWER(CONVERT(VARCHAR(64),
        HASHBYTES('SHA2_256',
            CONCAT(
                CONVERT(NVARCHAR(MAX), g.[id]),             ',',
                CONVERT(NVARCHAR(MAX), g.[evaluation_id]),  ',',
                CONVERT(NVARCHAR(MAX), g.[student_id]),     ',',
                CONVERT(NVARCHAR(MAX), g.[grade])
            )
        ), 2))
    FROM [dbo].[grades] g
    WHERE g.[dvh] IS NULL;
END
GO
