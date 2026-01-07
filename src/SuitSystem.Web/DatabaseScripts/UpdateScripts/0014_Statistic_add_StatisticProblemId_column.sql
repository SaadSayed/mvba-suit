
IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='Statistic' and column_name='StatisticProblemId'
)
begin
	ALTER TABLE dbo.Statistic ADD
		StatisticProblemId int NULL
end		
