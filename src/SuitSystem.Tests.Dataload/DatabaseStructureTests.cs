using System;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Tests.Dataload
{
	[UsedImplicitly]
	public class DatabaseStructureTests
	{
		[TestFixture]
		public class When_checking_for_missing_foreign_key_indexes : DataloadTestBase
		{
			[Test][Retry(2)]
			public void Should_not_find_any()
			{
				var repository = IoCUtility.GetInstance<IRepository>();
				var missingIndexes = repository.ExecuteRawSqlQuery(new TablesWithForeignKeysMissingIndexesRawSqlQuery()).ToList();

				if (!missingIndexes.Any())
				{
					return;
				}
				var sb = new StringBuilder();
				foreach (var record in missingIndexes)
				{
					var tableName = record["TableName"];
					var columnName = record["ColumnName"];
					var index = "IF NOT EXISTS (SELECT name FROM sysindexes WHERE name = 'IX_" + tableName + "_" + columnName + "') CREATE INDEX [IX_" + tableName + "_" + columnName + "] ON [dbo].[" + tableName + "] ([" + columnName + "])";
					sb.AppendLine(index);
				}
				Console.Error.WriteLine(sb);
				Assert.Fail(missingIndexes.Count+" table(s) are missing foreign key indexes...");
			}

			private class TablesWithForeignKeysMissingIndexesRawSqlQuery : IRawSqlQuery
			{
				public string SqlQuery => Script;
			}

			private const string Script = @"/*

https://stackoverflow.com/questions/1406119/how-can-i-find-unindexed-foreign-keys-in-sql-server

Description:
    This script outputs a table with all the current database un-indexed foreign keys.

    The table has three columns ( TableName , ColumnName, ForeignKeyName ) 
    TableName: The table containing the un-indexed foreign key
    ColumnName: The foreign key column that’s not indexed 
    ForeignKeyName: Name of foreign key witch column doesn’t have an index 
    */
DECLARE 
    @TableName varchar(255),
    @ColumnName varchar(255),
    @ForeignKeyName sysname

SET NOCOUNT ON
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED

DECLARE FKColumns_cursor CURSOR Fast_Forward FOR
SELECT  cu.TABLE_NAME, cu.COLUMN_NAME, cu.CONSTRAINT_NAME
FROM    INFORMATION_SCHEMA.TABLE_CONSTRAINTS ic 
    INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE cu ON ic.CONSTRAINT_NAME = cu.CONSTRAINT_NAME
WHERE   ic.CONSTRAINT_TYPE = 'FOREIGN KEY'

IF OBJECT_ID('tempdb..#temp1') IS NOT NULL DROP TABLE #temp1

CREATE TABLE #temp1(    
    TableName varchar(255),
    ColumnName varchar(255),
    ForeignKeyName sysname
)

OPEN FKColumns_cursor  
FETCH NEXT FROM FKColumns_cursor INTO @TableName, @ColumnName, @ForeignKeyName

WHILE @@FETCH_STATUS = 0  
BEGIN

    IF ( SELECT COUNT(*)
    FROM    sysobjects o    
        INNER JOIN sysindexes x ON x.id = o.id
        INNER JOIN  syscolumns c ON o.id = c.id 
        INNER JOIN sysindexkeys xk ON c.colid = xk.colid AND o.id = xk.id AND x.indid = xk.indid
    WHERE   o.type in ('U')
        AND xk.keyno <= x.keycnt
        AND permissions(o.id, c.name) <> 0
        AND (x.status&32) = 0
        AND o.name = @TableName
        AND c.name = @ColumnName
    ) = 0
    BEGIN
        INSERT INTO #temp1 SELECT @TableName, @ColumnName, @ForeignKeyName
    END


    FETCH NEXT FROM FKColumns_cursor INTO @TableName, @ColumnName, @ForeignKeyName
END  
CLOSE FKColumns_cursor  
DEALLOCATE FKColumns_cursor 

SELECT * FROM #temp1 ORDER BY TableName
";
		}

	}
}
