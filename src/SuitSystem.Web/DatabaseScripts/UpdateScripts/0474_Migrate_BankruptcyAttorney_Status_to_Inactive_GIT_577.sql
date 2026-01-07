declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='BankruptcyAttorney' and column_name='Status' )
  
-- print @numRows  

if (@numRows = 1)
begin
	UPDATE BankruptcyAttorney
	SET Inactive = CASE 
		WHEN [Status] = 'inactive' THEN 1
		ELSE 0
	END;

	ALTER TABLE dbo.BankruptcyAttorney
		DROP COLUMN [Status]
end