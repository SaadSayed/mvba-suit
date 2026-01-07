

declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='BankruptcyPropertyAccount' and column_name='Fee3311LetterSent' )
  
-- print @numRows  

if (@numRows > 0)
begin  
ALTER TABLE dbo.BankruptcyPropertyAccount
	DROP COLUMN Fee3311LetterSent
end