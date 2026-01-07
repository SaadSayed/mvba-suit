declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Attorney' and column_name='IsLitigationAttorney' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[Attorney]
			ADD IsLitigationAttorney [bit] NOT NULL DEFAULT 0 WITH VALUES
	exec('update [Attorney] set IsLitigationAttorney = 1 where [Name] = ''Matthew Tepper''')
end