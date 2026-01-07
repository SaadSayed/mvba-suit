declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='User' and column_name='CanImpersonatePermissions' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[User]
			ADD CanImpersonatePermissions [bit] NOT NULL
			DEFAULT 0 WITH VALUES	
end