declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='CommonDefendant' and column_name='SpecialInstructions' )
  
-- print @numRows  

if (@numRows = 0)
begin

	ALTER TABLE dbo.CommonDefendant ADD
		SpecialInstructions nvarchar(4000) NULL
	
end
