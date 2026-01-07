insert into StatisticProblem
	select 1100, 'Added missing Cause Number from Case'

update s
set s.CauseNumber = c.CauseNumber, StatisticProblemId = 1100
from Statistic s
join [Case] c on c.Id = s.Case_id
where s.CaseEventType = 'suitfiled'
and s.CauseNumber is null and c.CauseNumber is not null
