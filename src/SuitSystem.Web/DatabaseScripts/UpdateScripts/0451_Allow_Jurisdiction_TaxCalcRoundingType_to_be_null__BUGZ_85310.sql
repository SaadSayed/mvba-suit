declare @str varchar(10)

select @str = IS_NULLABLE 
from INFORMATION_SCHEMA.COLUMNS 
where TABLE_SCHEMA='dbo' 
      AND TABLE_NAME='Jurisdiction' 
      AND COLUMN_NAME='TaxCalcRoundingType'
  
-- print @str  

if (@str = 'NO')
begin
  
	 ALTER TABLE Jurisdiction ALTER COLUMN TaxCalcRoundingType nvarchar(25) NULL
end