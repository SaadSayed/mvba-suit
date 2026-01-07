insert into StatisticProblem
	select 4, 'incorrectly reports rolled up base tax and total due numbers across all subjurisdictions'

update Statistic
set StatisticProblemId = 4
where StatisticProblemId is null
