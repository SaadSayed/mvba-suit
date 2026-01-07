declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Case' and column_name='CaseAlert' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.[Case] ADD
		CaseAlert nvarchar(1000) NULL
end