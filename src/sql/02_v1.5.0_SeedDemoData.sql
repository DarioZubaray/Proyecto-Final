USE DarioZubaray_TF;
GO

-- =============================================
-- SEED DEMO v1.5.0: Datos de prueba
--
-- Requiere haber corrido 01_v1.5.0_CreateTables.sql
-- (roles, permisos y usuario admin por defecto).
--
-- Carga usuarios de prueba (incluidos los de bloqueo:
-- user_blocked con is_blocked = 1, user_deleted con
-- is_active = 0, y user_1retry / user_2retry con
-- reintentos fallidos acumulados), alumnos, aulas,
-- cursos, inscripciones, asistencia semanal,
-- evaluaciones y notas, para que los informes del
-- director (rendimiento, asistencia y notas por
-- curso) tengan datos desde la primera carga.
--
-- Los datos estan pensados para que los graficos se
-- lean bien: en los 5 cursos hay aprobados y
-- desaprobados (el donut no sale todo verde), un
-- curso tiene ademas un alumno sin notas (leyenda
-- "Sin notas"), un alumno queda con asistencia 50%
-- y hay bitacora de actividad y tickets para las
-- demas pantallas.
--
-- Idempotente por bloque: puede re-ejecutarse.
-- =============================================

-- Usuario dev (rol 1)
IF NOT EXISTS (SELECT 1 FROM [dbo].[users] WHERE [user_name] = 'dario')
    INSERT INTO [dbo].[users] (user_name, password_hash, is_active, retries_count, last_update, created_at, role_id, language, theme) VALUES
    ('dario',  '$2a$11$W5VIDAKnapRa9s7EksbNresgKwgSIgse6G5eJyt2MeErQOEji5Czy', 1, 0, GETDATE(), GETDATE(), 1, 'es', 'System');

-- Coordinadores (rol 2)
IF NOT EXISTS (SELECT 1 FROM [dbo].[users] WHERE [user_name] = 'coord1')
    INSERT INTO [dbo].[users] (user_name, password_hash, is_active, retries_count, last_update, created_at, role_id, language, theme) VALUES
    ('coord1', '$2a$11$W5VIDAKnapRa9s7EksbNresgKwgSIgse6G5eJyt2MeErQOEji5Czy', 1, 0, GETDATE(), GETDATE(), 2, 'es', 'System'),
    ('coord2', '$2a$11$W5VIDAKnapRa9s7EksbNresgKwgSIgse6G5eJyt2MeErQOEji5Czy', 1, 0, GETDATE(), GETDATE(), 2, 'es', 'System'),
    ('coord3', '$2a$11$W5VIDAKnapRa9s7EksbNresgKwgSIgse6G5eJyt2MeErQOEji5Czy', 1, 0, GETDATE(), GETDATE(), 2, 'es', 'System');

-- Profesores (rol 3)
IF NOT EXISTS (SELECT 1 FROM [dbo].[users] WHERE [user_name] = 'prof_brooks')
    INSERT INTO [dbo].[users] (user_name, password_hash, is_active, retries_count, last_update, created_at, role_id, language, theme) VALUES
    ('prof_brooks',   '$2a$11$W5VIDAKnapRa9s7EksbNresgKwgSIgse6G5eJyt2MeErQOEji5Czy',  1, 0, GETDATE(), GETDATE(), 3, 'es', 'System'),
    ('prof_omh',      '$2a$11$W5VIDAKnapRa9s7EksbNresgKwgSIgse6G5eJyt2MeErQOEji5Czy',  1, 0, GETDATE(), GETDATE(), 3, 'es', 'System'),
    ('prof_conway',   '$2a$11$W5VIDAKnapRa9s7EksbNresgKwgSIgse6G5eJyt2MeErQOEji5Czy',  1, 0, GETDATE(), GETDATE(), 3, 'es', 'System'),
    ('prof_pareto',   '$2a$11$W5VIDAKnapRa9s7EksbNresgKwgSIgse6G5eJyt2MeErQOEji5Czy',  1, 0, GETDATE(), GETDATE(), 3, 'es', 'System'),
    ('prof_amdahl',   '$2a$11$W5VIDAKnapRa9s7EksbNresgKwgSIgse6G5eJyt2MeErQOEji5Czy',  1, 0, GETDATE(), GETDATE(), 3, 'es', 'System'),
    ('prof_kirchhoff','$2a$11$W5VIDAKnapRa9s7EksbNresgKwgSIgse6G5eJyt2MeErQOEji5Czy',  1, 0, GETDATE(), GETDATE(), 3, 'es', 'System'),
    ('prof_murphy',   '$2a$11$W5VIDAKnapRa9s7EksbNresgKwgSIgse6G5eJyt2MeErQOEji5Czy',  1, 0, GETDATE(), GETDATE(), 3, 'es', 'System'),
    ('prof_newton',   '$2a$11$W5VIDAKnapRa9s7EksbNresgKwgSIgse6G5eJyt2MeErQOEji5Czy',  1, 0, GETDATE(), GETDATE(), 3, 'es', 'System');

-- Director (rol 4)
IF NOT EXISTS (SELECT 1 FROM [dbo].[users] WHERE [user_name] = 'dir_schwarzenegger')
	INSERT INTO [dbo].[users] (user_name, password_hash, is_active, retries_count, last_update, created_at, role_id, language, theme) VALUES
    ('dir_schwarzenegger', '$2a$11$W5VIDAKnapRa9s7EksbNresgKwgSIgse6G5eJyt2MeErQOEji5Czy', 1, 0, GETDATE(), GETDATE(), 4, 'es', 'System');

-- Usuarios de prueba de bloqueo y reintentos
--   user_blocked : bloqueado por exceso de intentos (is_blocked = 1),
--                  sigue visible en el ABM (is_active = 1), pass: admin
--   user_deleted : dado de baja en el ABM (is_active = 0), pass: 123
--   user_1retry  : 1 intento fallido acumulado, pass: 123
--   user_2retry  : 2 intentos fallidos acumulados, pass: 123
IF NOT EXISTS (SELECT 1 FROM [dbo].[users] WHERE [user_name] = 'user_blocked')
    INSERT INTO [dbo].[users] (user_name, password_hash, is_active, is_blocked, retries_count, last_update, created_at, role_id, language, theme) VALUES
    ('user_blocked', '$2a$11$h9OQXeWvXFC29T2cytB8HemgdlZQG35mnA6bmyZMTx3RNOMahmI0G', 1, 1, 3, GETDATE(), GETDATE(), 3, 'es', 'System');

-- Renombra el usuario demo de versiones previas del seed
-- (user_inactive → user_deleted). Cambiar el user_name
-- invalida el dvh de la fila, por lo que se recalcula.
IF EXISTS (SELECT 1 FROM [dbo].[users] WHERE [user_name] = 'user_inactive')
   AND NOT EXISTS (SELECT 1 FROM [dbo].[users] WHERE [user_name] = 'user_deleted')
BEGIN
    UPDATE [dbo].[users] SET [user_name] = 'user_deleted' WHERE [user_name] = 'user_inactive';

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
    FROM [dbo].[users] u
    WHERE u.[user_name] = 'user_deleted';
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[users] WHERE [user_name] = 'user_deleted')
    INSERT INTO [dbo].[users] (user_name, password_hash, is_active, is_blocked, retries_count, last_update, created_at, role_id, language, theme) VALUES
    ('user_deleted', '$2a$11$W5VIDAKnapRa9s7EksbNresgKwgSIgse6G5eJyt2MeErQOEji5Czy', 0, 0, 0, GETDATE(), GETDATE(), 2, 'es', 'System');

IF NOT EXISTS (SELECT 1 FROM [dbo].[users] WHERE [user_name] = 'user_1retry')
    INSERT INTO [dbo].[users] (user_name, password_hash, is_active, is_blocked, retries_count, last_update, created_at, role_id, language, theme) VALUES
    ('user_1retry', '$2a$11$W5VIDAKnapRa9s7EksbNresgKwgSIgse6G5eJyt2MeErQOEji5Czy', 1, 0, 1, GETDATE(), GETDATE(), 2, 'es', 'System');

IF NOT EXISTS (SELECT 1 FROM [dbo].[users] WHERE [user_name] = 'user_2retry')
    INSERT INTO [dbo].[users] (user_name, password_hash, is_active, is_blocked, retries_count, last_update, created_at, role_id, language, theme) VALUES
    ('user_2retry', '$2a$11$W5VIDAKnapRa9s7EksbNresgKwgSIgse6G5eJyt2MeErQOEji5Czy', 1, 0, 2, GETDATE(), GETDATE(), 1, 'es', 'System');

-- =============================================
-- DVH: backfill del digito verificador
--
-- Payload de UserBE.GetDvhValues() (orden fijo, ver
-- 01 LOTE 5): id, user_name, password_hash,
-- is_active, retries_count, last_update, created_at,
-- role_id, language, theme, is_blocked.
-- Solo completa los hashes en NULL (usuarios nuevos
-- de este seed); los ya calculados por 01 no se tocan.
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
    FROM [dbo].[users] u
    WHERE u.[dvh] IS NULL;
END
GO

-- =============================================
-- INSERT: alumnos 
-- =============================================
IF NOT EXISTS (SELECT 1 FROM [dbo].[students])
BEGIN
    SET IDENTITY_INSERT [dbo].[students] ON;

    INSERT INTO [dbo].[students] ([id], [first_name], [last_name], [document], [email], [phone], [is_active], [created_at], [last_update]) VALUES
    (1, 'alumno', 'juan',        'DNI-10200301', NULL, NULL, 1, GETDATE(), GETDATE()),
    (2, 'alumno', 'matias',      'DNI-10200302', NULL, NULL, 1, GETDATE(), GETDATE()),
    (3, 'alumno', 'pedro',       'DNI-10200303', NULL, NULL, 1, GETDATE(), GETDATE()),
    (4, 'alumno', 'tomás',       'DNI-10200304', NULL, NULL, 1, GETDATE(), GETDATE()),
    (5, 'alumno', 'gerardo',     'DNI-10200305', NULL, NULL, 1, GETDATE(), GETDATE()),
    (6, 'alumno', 'lucia',       'DNI-10200306', NULL, NULL, 1, GETDATE(), GETDATE()),
    (7, 'alumno', 'silvia',      'DNI-10200307', NULL, NULL, 1, GETDATE(), GETDATE()),
    (8, 'alumno', 'romina',      'DNI-10200308', NULL, NULL, 1, GETDATE(), GETDATE()),
    (9, 'alumno', 'ana',         'DNI-10200309', NULL, NULL, 1, GETDATE(), GETDATE()),
    (10, 'alumno', 'maria',      'DNI-10200310', NULL, NULL, 1, GETDATE(), GETDATE()),
    (11, 'alumno', 'antonela',   'DNI-10200311', NULL, NULL, 1, GETDATE(), GETDATE()),
    (12, 'alumno', 'julieta',    'DNI-10200312', NULL, NULL, 1, GETDATE(), GETDATE()),
    (13, 'alumno', 'agustín',    'DNI-10200313', NULL, NULL, 1, GETDATE(), GETDATE()),
    (14, 'alumno', 'benjamín',   'DNI-10200314', NULL, NULL, 1, GETDATE(), GETDATE()),
    (15, 'alumno', 'enzo',       'DNI-10200315', NULL, NULL, 1, GETDATE(), GETDATE());

    SET IDENTITY_INSERT [dbo].[students] OFF;
END

-- =============================================
-- INSERT: seed academico
-- =============================================

-- Aulas
IF NOT EXISTS (SELECT 1 FROM [dbo].[classrooms])
BEGIN
    INSERT INTO [dbo].[classrooms] (name, capacity, is_active, created_at, last_update) VALUES
    ('Aula 101',      30, 1, GETDATE(), GETDATE()),
    ('Aula 102',      30, 1, GETDATE(), GETDATE()),
    ('Aula 201',      25, 1, GETDATE(), GETDATE()),
    ('Laboratorio 1', 20, 1, GETDATE(), GETDATE()),
    ('Aula 202',     100, 1, GETDATE(), GETDATE());
END

-- Cursos con horario
IF NOT EXISTS (SELECT 1 FROM [dbo].[courses])
BEGIN
    INSERT INTO [dbo].[courses] (name, description, start_date, end_date, classroom_id, day_of_week, start_time, end_time, is_active, created_at, last_update) VALUES
    ('Ingles A1',   'Curso de ingles para principiantes',        '2026-08-01', '2026-12-31', 1, 1, '08:00', '10:00', 1, GETDATE(), GETDATE()),
    ('Ingles B1',   'Curso de ingles nivel intermedio',          '2026-08-01', '2026-12-31', 2, 3, '10:00', '12:00', 1, GETDATE(), GETDATE()),
    ('Frances A1',  'Introduccion al frances',                   '2026-08-01', '2026-12-31', 3, 2, '14:00', '16:00', 1, GETDATE(), GETDATE()),
    ('Portugues A1','Curso de portugues para hispanohablantes',  '2026-08-01', '2026-12-31', 4, 4, '18:00', '20:00', 1, GETDATE(), GETDATE()),
    ('Italiano A1', 'Curso de italiano para principantes',       '2026-08-01', '2026-12-31', 1, 5, '09:00', '11:00', 1, GETDATE(), GETDATE());
END

-- Profesor por curso
IF NOT EXISTS (SELECT 1 FROM [dbo].[course_teachers])
BEGIN
    INSERT INTO [dbo].[course_teachers] (course_id, teacher_id, is_active, created_at)
    SELECT c.id, u.id, 1, GETDATE()
    FROM (VALUES
    	(1, 'prof_brooks'),
    	(1, 'prof_omh'),
    	(2, 'prof_conway'),
    	(3, 'prof_pareto'),
    	(4, 'prof_amdahl'),
    	(4, 'prof_kirchhoff'),
    	(5, 'prof_murphy')
    ) AS t(course_num, user_name)
    INNER JOIN [dbo].[courses] c ON c.id = t.course_num
    INNER JOIN [dbo].[users] u ON u.user_name = t.user_name;
END

-- Inscripciones
IF NOT EXISTS (SELECT 1 FROM [dbo].[course_students])
BEGIN
    INSERT INTO [dbo].[course_students] (course_id, student_id, is_active, created_at)
    SELECT c.id, s.id, 1, GETDATE()
    FROM (VALUES
    	(1, 'alumno_juan'),
    	(1, 'alumno_matias'),
    	(1, 'alumno_pedro'),
    	(1, 'alumno_tomás'),
    	(1, 'alumno_gerardo'),
    	(2, 'alumno_lucia'),
    	(2, 'alumno_silvia'),
    	(2, 'alumno_romina'),
    	(3, 'alumno_ana'),
    	(3, 'alumno_maria'),
    	(3, 'alumno_antonela'),
    	(3, 'alumno_julieta'),
    	(4, 'alumno_agustín'),
    	(4, 'alumno_benjamín'),
    	(4, 'alumno_enzo'),
    	(5, 'alumno_juan'),
    	(5, 'alumno_maria')
    ) AS e(course_num, student_name)
    INNER JOIN [dbo].[courses] c ON c.id = e.course_num
    INNER JOIN [dbo].[students] s ON (s.[first_name] + '_' + s.[last_name]) = e.student_name;
END

-- Asistencia (sesiones iniciales)
IF NOT EXISTS (SELECT 1 FROM [dbo].[attendance])
BEGIN
    INSERT INTO [dbo].[attendance] (course_id, student_id, date, is_present, created_at)
    SELECT c.id, s.id, a.date, a.is_present, GETDATE()
    FROM (VALUES
    	(1, 'alumno_juan',     '2026-08-03', 1),
    	(1, 'alumno_matias',   '2026-08-03', 1),
    	(1, 'alumno_pedro',    '2026-08-03', 0),
    	(1, 'alumno_tomás',    '2026-08-03', 1),
    	(1, 'alumno_gerardo',  '2026-08-03', 1),
    	(1, 'alumno_juan',     '2026-08-10', 1),
    	(1, 'alumno_matias',   '2026-08-10', 0),
    	(1, 'alumno_pedro',    '2026-08-10', 1),
    	(1, 'alumno_tomás',    '2026-08-10', 1),
    	(1, 'alumno_gerardo',  '2026-08-10', 1),
    	(2, 'alumno_lucia',    '2026-08-05', 1),
    	(2, 'alumno_silvia',   '2026-08-05', 1),
    	(2, 'alumno_romina',   '2026-08-05', 0),
    	(2, 'alumno_lucia',    '2026-08-12', 1),
    	(2, 'alumno_silvia',   '2026-08-12', 0),
    	(2, 'alumno_romina',   '2026-08-12', 1),
    	(3, 'alumno_ana',      '2026-08-04', 1),
    	(3, 'alumno_maria',    '2026-08-04', 1),
    	(3, 'alumno_antonela', '2026-08-04', 1),
    	(3, 'alumno_julieta',  '2026-08-04', 0),
    	(4, 'alumno_agustín',  '2026-08-06', 1),
    	(4, 'alumno_benjamín', '2026-08-06', 0),
    	(4, 'alumno_enzo',     '2026-08-06', 1),
    	(5, 'alumno_juan',     '2026-08-07', 1),
    	(5, 'alumno_maria',    '2026-08-07', 1)
    ) AS a(course_num, student_name, date, is_present)
    INNER JOIN [dbo].[courses] c ON c.id = a.course_num
    INNER JOIN [dbo].[students] s ON (s.[first_name] + '_' + s.[last_name]) = a.student_name;
END

-- Reparo de bases sembradas con la version anterior:
-- la planilla inicial del curso 5 estaba cargada sobre
-- alumno_ana, que no esta inscripta en ese curso; se
-- reasigna a alumno_maria, que si lo esta.
DELETE [dbo].[attendance]
WHERE [course_id] = 5
  AND [student_id] = 9
  AND [date] = '2026-08-07'
  AND NOT EXISTS (
        SELECT 1 FROM [dbo].[course_students] cs
        WHERE cs.[course_id] = 5 AND cs.[student_id] = 9
  );

IF NOT EXISTS (
        SELECT 1 FROM [dbo].[attendance]
        WHERE [course_id] = 5 AND [student_id] = 10 AND [date] = '2026-08-07'
)
    INSERT INTO [dbo].[attendance] (course_id, student_id, date, is_present, created_at)
    VALUES (5, 10, '2026-08-07', 1, GETDATE());

-- =============================================
-- INSERT: asistencia - sesiones semanales (ago-oct)
-- 8 fechas por curso, alineadas al dia del curso y
-- dentro del rango 2026-08-01 .. 2026-12-31.
-- Presencia deterministica (~80%) por alumno y fecha.
-- =============================================
;WITH fechas AS (
    SELECT 1 AS course_num, CAST('2026-08-17' AS DATE) AS d UNION ALL
    SELECT 1, '2026-08-24' UNION ALL
    SELECT 1, '2026-08-31' UNION ALL
    SELECT 1, '2026-09-07' UNION ALL
    SELECT 1, '2026-09-14' UNION ALL
    SELECT 1, '2026-09-21' UNION ALL
    SELECT 1, '2026-09-28' UNION ALL
    SELECT 1, '2026-10-05' UNION ALL
    SELECT 2, '2026-08-19' UNION ALL
    SELECT 2, '2026-08-26' UNION ALL
    SELECT 2, '2026-09-02' UNION ALL
    SELECT 2, '2026-09-09' UNION ALL
    SELECT 2, '2026-09-16' UNION ALL
    SELECT 2, '2026-09-23' UNION ALL
    SELECT 2, '2026-09-30' UNION ALL
    SELECT 2, '2026-10-07' UNION ALL
    SELECT 3, '2026-08-11' UNION ALL
    SELECT 3, '2026-08-18' UNION ALL
    SELECT 3, '2026-08-25' UNION ALL
    SELECT 3, '2026-09-01' UNION ALL
    SELECT 3, '2026-09-08' UNION ALL
    SELECT 3, '2026-09-15' UNION ALL
    SELECT 3, '2026-09-22' UNION ALL
    SELECT 3, '2026-09-29' UNION ALL
    SELECT 4, '2026-08-13' UNION ALL
    SELECT 4, '2026-08-20' UNION ALL
    SELECT 4, '2026-08-27' UNION ALL
    SELECT 4, '2026-09-03' UNION ALL
    SELECT 4, '2026-09-10' UNION ALL
    SELECT 4, '2026-09-17' UNION ALL
    SELECT 4, '2026-09-24' UNION ALL
    SELECT 4, '2026-10-01' UNION ALL
    SELECT 5, '2026-08-14' UNION ALL
    SELECT 5, '2026-08-21' UNION ALL
    SELECT 5, '2026-08-28' UNION ALL
    SELECT 5, '2026-09-04' UNION ALL
    SELECT 5, '2026-09-11' UNION ALL
    SELECT 5, '2026-09-18' UNION ALL
    SELECT 5, '2026-09-25' UNION ALL
    SELECT 5, '2026-10-02'
)
INSERT INTO [dbo].[attendance] (course_id, student_id, date, is_present, created_at)
SELECT cs.course_id, cs.student_id, f.d,
       CASE WHEN ((cs.student_id * 7 + cs.course_id * 3 + DATEDIFF(DAY, '2026-01-01', f.d)) % 10) < 8
            THEN 1 ELSE 0 END,
       GETDATE()
FROM fechas f
INNER JOIN [dbo].[course_students] cs
        ON cs.course_id = f.course_num AND cs.is_active = 1
WHERE NOT EXISTS (
    SELECT 1 FROM [dbo].[attendance] a
    WHERE a.course_id = cs.course_id
      AND a.student_id = cs.student_id
      AND a.date = f.d
);

-- =============================================
-- UPDATE: asistencia baja demo
-- romina (curso 2) queda con 5 de 10 planillas
-- presentes (50%): el informe de rendimiento asi
-- muestra un porcentaje claramente menor al resto
-- (el resto ronda 67% - 90%).
-- =============================================
UPDATE a
SET a.[is_present] = 0
FROM [dbo].[attendance] a
WHERE a.[course_id] = 2
  AND a.[student_id] = 8
  AND a.[date] IN ('2026-08-19', '2026-08-26', '2026-09-02', '2026-09-09');

-- =============================================
-- INSERT: evaluaciones (3 por curso)
-- Creadas por el docente del curso, en el dia del
-- curso y dentro del rango 2026-08-01 .. 2026-12-31.
-- =============================================
INSERT INTO [dbo].[evaluations] (course_id, name, date, created_by, created_at, last_update)
SELECT c.id, v.name, CAST(v.date AS DATE), u.id, GETDATE(), GETDATE()
FROM (VALUES
    (1, 'Parcial 1', '2026-09-14', 'prof_brooks'),
    (1, 'Parcial 2', '2026-10-19', 'prof_brooks'),
    (1, 'Final',      '2026-12-14', 'prof_brooks'),
    (2, 'Parcial 1', '2026-09-16', 'prof_conway'),
    (2, 'Parcial 2', '2026-10-21', 'prof_conway'),
    (2, 'Final',      '2026-12-16', 'prof_conway'),
    (3, 'Parcial 1', '2026-09-15', 'prof_pareto'),
    (3, 'Parcial 2', '2026-10-20', 'prof_pareto'),
    (3, 'Final',      '2026-12-15', 'prof_pareto'),
    (4, 'Parcial 1', '2026-09-17', 'prof_amdahl'),
    (4, 'Parcial 2', '2026-10-22', 'prof_amdahl'),
    (4, 'Final',      '2026-12-17', 'prof_amdahl'),
    (5, 'Parcial 1', '2026-09-18', 'prof_murphy'),
    (5, 'Parcial 2', '2026-10-23', 'prof_murphy'),
    (5, 'Final',      '2026-12-18', 'prof_murphy')
) AS v(course_num, name, date, teacher)
INNER JOIN [dbo].[courses] c ON c.id = v.course_num
INNER JOIN [dbo].[users] u ON u.user_name = v.teacher
WHERE NOT EXISTS (
    SELECT 1 FROM [dbo].[evaluations] e
    WHERE e.course_id = c.id
      AND e.name = v.name
);

-- =============================================
-- PERFIL: notas demo (borrado previo)
--
-- Antes de insertar, se regeneran las notas de los
-- alumnos con perfil "debil" (quedan con promedio
-- menor a 6, para que el donut de aprobados/
-- rechazados de los 5 cursos muestre la porcion
-- roja) y se quitan todas las notas de julieta
-- (curso 3, queda sin notas: muestra la leyenda
-- gris "Sin notas" y el promedio vacio en las tablas).
--
-- Se borran y se vuelven a insertar con el valor de
-- perfil (el backfill de dvh de abajo recalcula el
-- digesto de las filas nuevas, que quedan en NULL).
-- =============================================
DELETE g
FROM [dbo].[grades] g
INNER JOIN [dbo].[evaluations] e ON e.[id] = g.[evaluation_id]
WHERE (e.[course_id] = 3 AND g.[student_id] = 12)
   OR (e.[course_id] = 1 AND g.[student_id] = 3)
   OR (e.[course_id] = 2 AND g.[student_id] = 8)
   OR (e.[course_id] = 3 AND g.[student_id] = 11)
   OR (e.[course_id] = 4 AND g.[student_id] = 14)
   OR (e.[course_id] = 5 AND g.[student_id] = 10);

-- =============================================
-- INSERT: notas - una por alumno inscripto y evaluacion
-- Rango 4.00 a 10.00 (respeta ck_grades_range).
-- Perfil debil: modulo 15 -> 4.00 a 5.40 (siempre
-- promedia menos de 6). Resto: modulo 61 -> 4.00 a
-- 10.00 como hasta ahora.
-- Se omiten 4 notas (Parcial 1 de los alumnos 3 y 11,
-- Final de los 8 y 14) para mostrar alumnos con menos
-- notas que cantidad de evaluaciones en los informes.
-- julieta (curso 3) queda sin notas.
-- =============================================
INSERT INTO [dbo].[grades] (evaluation_id, student_id, grade)
SELECT e.id, cs.student_id,
       CAST(4 + ((e.id * 13 + cs.student_id * 7) %
            CASE WHEN (cs.course_id = 1 AND cs.student_id = 3)
                   OR (cs.course_id = 2 AND cs.student_id = 8)
                   OR (cs.course_id = 3 AND cs.student_id = 11)
                   OR (cs.course_id = 4 AND cs.student_id = 14)
                   OR (cs.course_id = 5 AND cs.student_id = 10)
                 THEN 15 ELSE 61 END) / 10.0 AS DECIMAL(4,2))
FROM [dbo].[evaluations] e
INNER JOIN [dbo].[course_students] cs
        ON cs.course_id = e.course_id AND cs.is_active = 1
WHERE e.name IN ('Parcial 1', 'Parcial 2', 'Final')
  AND NOT (
        (e.name = 'Parcial 1' AND cs.student_id IN (3, 11)) OR
        (e.name = 'Final'     AND cs.student_id IN (8, 14))
  )
  AND NOT (cs.course_id = 3 AND cs.student_id = 12)
  AND NOT EXISTS (
        SELECT 1 FROM [dbo].[grades] g
        WHERE g.evaluation_id = e.id
          AND g.student_id = cs.student_id
  );

-- =============================================
-- DVH: backfill del digito verificador de
-- evaluaciones y notas (columnas agregadas en la
-- v1.4.0; se omite si aun no existen).
-- Replica la serializacion canonica de
-- BLL.DVHHelperBLL: columnas menos [dvh], en orden
-- de columna, unidas por coma; fechas estilo 126
-- (sin fraccion si ms = 0); DATE convertido a
-- DATETIME; SHA2_256 sobre NVARCHAR (UTF-16LE).
-- =============================================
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

-- =============================================
-- Tickets
-- Se mantienen los 2 originales y se agregan 4 mas
-- (abiertos y cerrados, de usuarios distintos) para
-- que la grilla de Tickets tenga filas que mostrar.
-- =============================================
INSERT INTO [dbo].[tickets] ([user_id], [subject], [description], [is_closed], [created_at], [closed_at], [closed_by])
SELECT u.[id], t.[subject], t.[description], t.[is_closed],
       CAST(t.[created_at] AS DATETIME), CAST(t.[closed_at] AS DATETIME), cu.[id]
FROM (VALUES
    ('dario', 'Open Ticket',
     'This is an example of an open ticket created', 0,
     '2026-11-15T10:00:00', NULL, NULL),
    ('dario', 'Closed ticket',
     'this ticket was closed due to missing information', 1,
     '2026-11-18T16:20:00', '2026-11-19T09:30:00', 'admin'),
    ('dir_schwarzenegger', 'Problema con la planilla de asistencia',
     'El curso 2 no muestra las planillas del mes de septiembre.', 0,
     '2026-12-02T09:15:00', NULL, NULL),
    ('coord1', 'Solicitud de cambio de aula',
     'Se necesita un aula mas grande para el curso Ingles A1.', 1,
     '2026-11-28T14:30:00', '2026-12-01T10:00:00', 'dir_schwarzenegger'),
    ('prof_brooks', 'Error al cargar notas',
     'La carga del Parcial 2 del curso 1 rechaza la nota por integridad.', 0,
     '2026-12-08T18:45:00', NULL, NULL),
    ('coord3', 'Usuario bloqueado',
     'user_blocked supero los intentos permitidos y requiere desbloqueo.', 1,
     '2026-11-20T11:20:00', '2026-11-21T09:05:00', 'dir_schwarzenegger')
) AS t([user_name], [subject], [description], [is_closed], [created_at], [closed_at], [closed_by_name])
INNER JOIN [dbo].[users] u  ON u.[user_name] = t.[user_name]
LEFT  JOIN [dbo].[users] cu ON cu.[user_name] = t.[closed_by_name]
WHERE NOT EXISTS (
    SELECT 1 FROM [dbo].[tickets] x WHERE x.[subject] = t.[subject]
);

-- =============================================
-- Bitacora de actividad (Historial de Actividad)
--
-- El historial se consulta por usuario, asi que se
-- cargan sesiones completas (LOGIN / FORM_ACCESS /
-- LOGOUT) de los usuarios con los que mas se prueba:
-- admin, dario, el director, un coordinador y un
-- profesor. Fechas fijas: la carga es reproducible
-- y no se duplica al re-ejecutar el script.
-- =============================================
INSERT INTO [dbo].[activity_logs] ([user_id], [action], [form_name], [description], [created_at])
SELECT u.[id], a.[action], a.[form_name], a.[description], CAST(a.[created_at] AS DATETIME)
FROM (VALUES
    ('admin', 'LOGIN', NULL, 'admin', '2026-12-01T09:00:12'),
    ('admin', 'FORM_ACCESS', 'UserManagementForm', NULL, '2026-12-01T09:01:03'),
    ('admin', 'FORM_ACCESS', 'RoleManagementForm', NULL, '2026-12-01T09:03:44'),
    ('admin', 'FORM_ACCESS', 'IntegrityAuditForm', NULL, '2026-12-01T09:10:21'),
    ('admin', 'FORM_ACCESS', 'BackupForm', NULL, '2026-12-01T09:25:07'),
    ('admin', 'LOGOUT', NULL, 'admin', '2026-12-01T09:40:55'),
    ('admin', 'LOGIN', NULL, 'admin', '2026-12-02T08:58:31'),
    ('admin', 'FORM_ACCESS', 'StudentManagementForm', NULL, '2026-12-02T08:59:12'),
    ('admin', 'FORM_ACCESS', 'ClassroomManagementForm', NULL, '2026-12-02T09:05:40'),
    ('admin', 'FORM_ACCESS', 'TicketManagementForm', NULL, '2026-12-02T09:20:02'),
    ('admin', 'LOGOUT', NULL, 'admin', '2026-12-02T09:35:19'),
    ('admin', 'LOGIN', NULL, 'admin', '2026-12-03T10:02:44'),
    ('admin', 'FORM_ACCESS', 'PreferencesForm', NULL, '2026-12-03T10:04:10'),
    ('admin', 'FORM_ACCESS', 'AboutForm', NULL, '2026-12-03T10:15:33'),
    ('admin', 'LOGOUT', NULL, 'admin', '2026-12-03T10:30:00'),
    ('dario', 'LOGIN', NULL, 'dario', '2026-12-04T17:10:00'),
    ('dario', 'FORM_ACCESS', 'CourseManagementForm', NULL, '2026-12-04T17:12:25'),
    ('dario', 'FORM_ACCESS', 'EnrollmentManagementForm', NULL, '2026-12-04T17:18:47'),
    ('dario', 'FORM_ACCESS', 'ReportForm', NULL, '2026-12-04T17:31:09'),
    ('dario', 'FORM_ACCESS', 'PerformanceForm', NULL, '2026-12-04T17:36:52'),
    ('dario', 'LOGOUT', NULL, 'dario', '2026-12-04T17:45:30'),
    ('dario', 'LOGIN', NULL, 'dario', '2026-12-05T11:22:10'),
    ('dario', 'FORM_ACCESS', 'AttendanceForm', NULL, '2026-12-05T11:24:03'),
    ('dario', 'FORM_ACCESS', 'EvaluationForm', NULL, '2026-12-05T11:29:41'),
    ('dario', 'LOGOUT', NULL, 'dario', '2026-12-05T11:40:18'),
    ('coord1', 'LOGIN', NULL, 'coord1', '2026-12-06T14:00:00'),
    ('coord1', 'FORM_ACCESS', 'StudentManagementForm', NULL, '2026-12-06T14:02:18'),
    ('coord1', 'FORM_ACCESS', 'EnrollmentManagementForm', NULL, '2026-12-06T14:07:55'),
    ('coord1', 'LOGOUT', NULL, 'coord1', '2026-12-06T14:20:41'),
    ('coord1', 'LOGIN', NULL, 'coord1', '2026-12-07T09:15:00'),
    ('coord1', 'FORM_ACCESS', 'ClassroomManagementForm', NULL, '2026-12-07T09:17:33'),
    ('coord1', 'LOGOUT', NULL, 'coord1', '2026-12-07T09:25:12'),
    ('dir_schwarzenegger', 'LOGIN', NULL, 'dir_schwarzenegger', '2026-12-08T08:30:00'),
    ('dir_schwarzenegger', 'FORM_ACCESS', 'ReportForm', NULL, '2026-12-08T08:31:22'),
    ('dir_schwarzenegger', 'FORM_ACCESS', 'PerformanceForm', NULL, '2026-12-08T08:34:55'),
    ('dir_schwarzenegger', 'FORM_ACCESS', 'AttendanceViewForm', NULL, '2026-12-08T08:38:12'),
    ('dir_schwarzenegger', 'FORM_ACCESS', 'TicketManagementForm', NULL, '2026-12-08T08:42:30'),
    ('dir_schwarzenegger', 'LOGOUT', NULL, 'dir_schwarzenegger', '2026-12-08T08:50:00'),
    ('dir_schwarzenegger', 'LOGIN', NULL, 'dir_schwarzenegger', '2026-12-09T08:31:00'),
    ('dir_schwarzenegger', 'FORM_ACCESS', 'ReportForm', NULL, '2026-12-09T08:33:47'),
    ('dir_schwarzenegger', 'LOGOUT', NULL, 'dir_schwarzenegger', '2026-12-09T08:47:15'),
    ('prof_brooks', 'LOGIN', NULL, 'prof_brooks', '2026-12-09T18:00:00'),
    ('prof_brooks', 'FORM_ACCESS', 'EvaluationForm', NULL, '2026-12-09T18:02:44'),
    ('prof_brooks', 'FORM_ACCESS', 'AttendanceForm', NULL, '2026-12-09T18:06:19'),
    ('prof_brooks', 'LOGOUT', NULL, 'prof_brooks', '2026-12-09T18:15:00'),
    ('prof_brooks', 'LOGIN', NULL, 'prof_brooks', '2026-12-10T18:05:00'),
    ('prof_brooks', 'FORM_ACCESS', 'CourseManagementForm', NULL, '2026-12-10T18:07:26'),
    ('prof_brooks', 'LOGOUT', NULL, 'prof_brooks', '2026-12-10T18:20:05')
) AS a([user_name], [action], [form_name], [description], [created_at])
INNER JOIN [dbo].[users] u ON u.[user_name] = a.[user_name]
WHERE NOT EXISTS (
    SELECT 1 FROM [dbo].[activity_logs] l
    WHERE l.[user_id] = u.[id]
      AND l.[created_at] = CAST(a.[created_at] AS DATETIME)
);
