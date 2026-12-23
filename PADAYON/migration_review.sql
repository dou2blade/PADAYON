BEGIN TRANSACTION;
ALTER TABLE [CourseOfferings] DROP CONSTRAINT [FK_CourseOfferings_Courses_ProgramCode_CourseCode];

ALTER TABLE [CoursePrerequisites] DROP CONSTRAINT [FK_CoursePrerequisites_Courses_PrerequisiteProgramCode_PrerequisiteCourseCode];

ALTER TABLE [CoursePrerequisites] DROP CONSTRAINT [FK_CoursePrerequisites_Courses_ProgramCode_CourseCode];

ALTER TABLE [StudentCourseStatuses] DROP CONSTRAINT [FK_StudentCourseStatuses_Courses_ProgramCode_CourseCode];

DROP INDEX [IX_CourseOfferings_ProgramCode_CourseCode_AcademicYear_Semester] ON [CourseOfferings];

DROP INDEX [IX_CoursePrerequisites_PrerequisiteProgramCode_PrerequisiteCourseCode] ON [CoursePrerequisites];

DROP INDEX [IX_StudentCourseStatuses_ProgramCode_CourseCode] ON [StudentCourseStatuses];

ALTER TABLE [Courses] DROP CONSTRAINT [PK_Courses];

ALTER TABLE [CoursePrerequisites] DROP CONSTRAINT [PK_CoursePrerequisites];

ALTER TABLE [StudentCourseStatuses] DROP CONSTRAINT [PK_StudentCourseStatuses];

DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[StudentCourseStatuses]') AND [c].[name] = N'CourseCode');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [StudentCourseStatuses] DROP CONSTRAINT ' + @var + ';');
ALTER TABLE [StudentCourseStatuses] ALTER COLUMN [CourseCode] nvarchar(20) NOT NULL;

DECLARE @var1 nvarchar(max);
SELECT @var1 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[StudentCourseStatuses]') AND [c].[name] = N'ProgramCode');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [StudentCourseStatuses] DROP CONSTRAINT ' + @var1 + ';');
ALTER TABLE [StudentCourseStatuses] ALTER COLUMN [ProgramCode] nvarchar(10) NOT NULL;

DECLARE @var2 nvarchar(max);
SELECT @var2 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Courses]') AND [c].[name] = N'CourseCode');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Courses] DROP CONSTRAINT ' + @var2 + ';');
ALTER TABLE [Courses] ALTER COLUMN [CourseCode] nvarchar(20) NOT NULL;

DECLARE @var3 nvarchar(max);
SELECT @var3 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Courses]') AND [c].[name] = N'ProgramCode');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Courses] DROP CONSTRAINT ' + @var3 + ';');
ALTER TABLE [Courses] ALTER COLUMN [ProgramCode] nvarchar(10) NOT NULL;

DECLARE @var4 nvarchar(max);
SELECT @var4 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CoursePrerequisites]') AND [c].[name] = N'PrerequisiteCourseCode');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [CoursePrerequisites] DROP CONSTRAINT ' + @var4 + ';');
ALTER TABLE [CoursePrerequisites] ALTER COLUMN [PrerequisiteCourseCode] nvarchar(20) NOT NULL;

DECLARE @var5 nvarchar(max);
SELECT @var5 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CoursePrerequisites]') AND [c].[name] = N'PrerequisiteProgramCode');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [CoursePrerequisites] DROP CONSTRAINT ' + @var5 + ';');
ALTER TABLE [CoursePrerequisites] ALTER COLUMN [PrerequisiteProgramCode] nvarchar(10) NOT NULL;

DECLARE @var6 nvarchar(max);
SELECT @var6 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CoursePrerequisites]') AND [c].[name] = N'CourseCode');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [CoursePrerequisites] DROP CONSTRAINT ' + @var6 + ';');
ALTER TABLE [CoursePrerequisites] ALTER COLUMN [CourseCode] nvarchar(20) NOT NULL;

DECLARE @var7 nvarchar(max);
SELECT @var7 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CoursePrerequisites]') AND [c].[name] = N'ProgramCode');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [CoursePrerequisites] DROP CONSTRAINT ' + @var7 + ';');
ALTER TABLE [CoursePrerequisites] ALTER COLUMN [ProgramCode] nvarchar(10) NOT NULL;

DECLARE @var8 nvarchar(max);
SELECT @var8 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CourseOfferings]') AND [c].[name] = N'ProgramCode');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [CourseOfferings] DROP CONSTRAINT ' + @var8 + ';');
ALTER TABLE [CourseOfferings] ALTER COLUMN [ProgramCode] nvarchar(10) NOT NULL;

DECLARE @var9 nvarchar(max);
SELECT @var9 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CourseOfferings]') AND [c].[name] = N'CourseCode');
IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [CourseOfferings] DROP CONSTRAINT ' + @var9 + ';');
ALTER TABLE [CourseOfferings] ALTER COLUMN [CourseCode] nvarchar(20) NOT NULL;

ALTER TABLE [Courses] ADD CONSTRAINT [PK_Courses] PRIMARY KEY ([ProgramCode], [CourseCode]);

ALTER TABLE [CoursePrerequisites] ADD CONSTRAINT [PK_CoursePrerequisites] PRIMARY KEY ([ProgramCode], [CourseCode], [PrerequisiteProgramCode], [PrerequisiteCourseCode]);

ALTER TABLE [StudentCourseStatuses] ADD CONSTRAINT [PK_StudentCourseStatuses] PRIMARY KEY NONCLUSTERED ([UserId], [ProgramCode], [CourseCode]);

ALTER TABLE [CourseOfferings] ADD CONSTRAINT [FK_CourseOfferings_Courses_ProgramCode_CourseCode] FOREIGN KEY ([ProgramCode], [CourseCode]) REFERENCES [Courses] ([ProgramCode], [CourseCode]) ON DELETE NO ACTION;

ALTER TABLE [CoursePrerequisites] ADD CONSTRAINT [FK_CoursePrerequisites_Courses_PrerequisiteProgramCode_PrerequisiteCourseCode] FOREIGN KEY ([PrerequisiteProgramCode], [PrerequisiteCourseCode]) REFERENCES [Courses] ([ProgramCode], [CourseCode]) ON DELETE NO ACTION;

ALTER TABLE [CoursePrerequisites] ADD CONSTRAINT [FK_CoursePrerequisites_Courses_ProgramCode_CourseCode] FOREIGN KEY ([ProgramCode], [CourseCode]) REFERENCES [Courses] ([ProgramCode], [CourseCode]) ON DELETE NO ACTION;

ALTER TABLE [StudentCourseStatuses] ADD CONSTRAINT [FK_StudentCourseStatuses_Courses_ProgramCode_CourseCode] FOREIGN KEY ([ProgramCode], [CourseCode]) REFERENCES [Courses] ([ProgramCode], [CourseCode]) ON DELETE NO ACTION;

CREATE UNIQUE INDEX [IX_CourseOfferings_ProgramCode_CourseCode_AcademicYear_Semester] ON [CourseOfferings] ([ProgramCode], [CourseCode], [AcademicYear], [Semester]);

CREATE INDEX [IX_CoursePrerequisites_PrerequisiteProgramCode_PrerequisiteCourseCode] ON [CoursePrerequisites] ([PrerequisiteProgramCode], [PrerequisiteCourseCode]);

CREATE INDEX [IX_StudentCourseStatuses_ProgramCode_CourseCode] ON [StudentCourseStatuses] ([ProgramCode], [CourseCode]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261222191736_ConfigureCourseCodeLengthsAndStudentStatusKey', N'10.0.0');

COMMIT;
GO

