DECLARE @TableName NVARCHAR(MAX)
DECLARE @ConstraintName NVARCHAR(MAX)
DECLARE @ViewName varchar(MAX)
DECLARE Constraints CURSOR FOR
 SELECT TABLE_NAME, CONSTRAINT_NAME FROM INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE

OPEN Constraints

FETCH NEXT FROM Constraints INTO @TableName, @ConstraintName

WHILE @@FETCH_STATUS = 0
BEGIN
 EXEC('ALTER TABLE [' + @TableName + '] DROP CONSTRAINT [' + @ConstraintName + ']')
 FETCH NEXT FROM Constraints INTO @TableName, @ConstraintName
END

CLOSE Constraints
DEALLOCATE Constraints

DECLARE Views CURSOR FOR 
	SELECT [name] FROM sys.objects WHERE type = 'v'
OPEN Views
FETCH NEXT FROM Views INTO @ViewName
WHILE @@FETCH_STATUS = 0
BEGIN
	EXEC('DROP VIEW ' + @ViewName)
    FETCH NEXT FROM Views INTO @ViewName
END
CLOSE Views
DEALLOCATE Views

DECLARE Tables CURSOR FOR
 SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES

OPEN Tables
FETCH NEXT FROM Tables INTO @TableName

WHILE @@FETCH_STATUS = 0
BEGIN
 EXEC('DROP TABLE [' + @TableName + ']')
 FETCH NEXT FROM Tables INTO @TableName
END

CLOSE Tables
DEALLOCATE Tables


/* Drop all views */
DECLARE @name VARCHAR(128)
DECLARE @SQL VARCHAR(254)

SELECT @name = (SELECT TOP 1 [name] FROM sysobjects WHERE [type] = 'V' AND category = 0 ORDER BY [name])

WHILE @name IS NOT NULL
BEGIN
    SELECT @SQL = 'DROP VIEW [dbo].[' + RTRIM(@name) +']'
    EXEC (@SQL)
    PRINT 'Dropped View: ' + @name
    SELECT @name = (SELECT TOP 1 [name] FROM sysobjects WHERE [type] = 'V' AND category = 0 AND [name] > @name ORDER BY [name])
END


/* Drop all non-system stored procs */
SELECT @name = (SELECT TOP 1 [name] FROM sysobjects WHERE [type] = 'P' AND category = 0 ORDER BY [name])

WHILE @name is not null
BEGIN
    SELECT @SQL = 'DROP PROCEDURE [dbo].[' + RTRIM(@name) +']'
    EXEC (@SQL)
    PRINT 'Dropped Procedure: ' + @name
    SELECT @name = (SELECT TOP 1 [name] FROM sysobjects WHERE [type] = 'P' AND category = 0 AND [name] > @name ORDER BY [name])
END
