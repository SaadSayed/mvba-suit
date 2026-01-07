
IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='BankruptcyStatistic' and column_name='StatisticProblemId'
)
begin
	ALTER TABLE dbo.BankruptcyStatistic ADD
		StatisticProblemId int NULL

	exec('update BankruptcyStatistic set StatisticProblemId = 1 where StatisticProblemId is null')
end		
