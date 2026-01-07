
declare @expectedConstraintCount int,
		@actualConstraintCount int		

set @expectedConstraintCount = 4

select @actualConstraintCount = count(*)
from INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
where table_name = 'Statistic' 
  and ( constraint_name = 'FK_StatisticCaseId'
     or constraint_name = 'FK_StatisticSubjurisdictionId'
     or constraint_name = 'FK_StatisticPropertyAccountId'
     or constraint_name = 'FK_StatisticDefendantId'
       )
  
print @expectedConstraintCount
print @actualConstraintCount

if (@actualConstraintCount = @expectedConstraintCount)
begin

	alter table Statistic drop constraint FK_StatisticCaseId
	
	alter table Statistic drop constraint FK_StatisticSubjurisdictionId
	
	alter table Statistic drop constraint FK_StatisticPropertyAccountId

	alter table Statistic drop constraint FK_StatisticDefendantId

end
