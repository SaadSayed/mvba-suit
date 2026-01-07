declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='TractPropertyAccount' and column_name='OldAccountNumber' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[TractPropertyAccount]
			ADD OldAccountNumber nvarchar(255) NULL

	ALTER TABLE [dbo].[TractPropertyAccount]
		ADD OldGeoNumber nvarchar(255) NULL

	ALTER TABLE [dbo].[TractPropertyAccount]
		ADD [MigrationStatus] nvarchar(255) NULL

  
	ALTER TABLE [dbo].[BankruptcyPropertyAccount]
			ADD OldAccountNumber nvarchar(255) NULL

	ALTER TABLE [dbo].[BankruptcyPropertyAccount]
		ADD OldGeoNumber nvarchar(255) NULL

    ALTER TABLE [dbo].[BankruptcyPropertyAccount]
		ADD [MigrationStatus] nvarchar(255) NULL

end