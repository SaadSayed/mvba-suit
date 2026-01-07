declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Hold' and column_name='IsDataload' )
  
-- print @numRows  

if (@numRows = 0)
begin
	ALTER TABLE [dbo].[Hold]
			ADD IsDataload [bit] NOT NULL DEFAULT 0 WITH VALUES
	
	exec('update [Hold] set IsDataload = 1 where ReportingOnly = 0 and HoldCode is not null')
end