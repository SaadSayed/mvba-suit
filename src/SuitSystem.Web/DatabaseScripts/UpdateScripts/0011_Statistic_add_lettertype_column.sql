

IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='Statistic' and column_name='LetterType'
)
begin
	ALTER TABLE dbo.Statistic ADD
		LetterType nvarchar(255) NULL
end		
