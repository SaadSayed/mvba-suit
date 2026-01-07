declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='CommonDefendant' and column_name='Capacity' )
  or ( Table_name='CommonDefendant' and column_name='LienReference' )
  
-- print @numRows  

if (@numRows = 0)
begin

	ALTER TABLE dbo.CommonDefendant ADD
		Capacity nvarchar(255) NULL,
		LienReference nvarchar(4000) NULL
	
end
