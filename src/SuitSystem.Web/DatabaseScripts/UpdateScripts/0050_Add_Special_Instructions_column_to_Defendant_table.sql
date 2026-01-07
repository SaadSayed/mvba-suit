declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Defendant' and column_name='SpecialInstructions' )
  
-- print @numRows  

if (@numRows = 0)
begin

	ALTER TABLE dbo.Defendant ADD
		SpecialInstructions nvarchar(4000) NULL
	
end
