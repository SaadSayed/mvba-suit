insert into StatisticProblem
	select 1, 'incorrectly reports rolled up base tax and total due numbers across all accounts at the account level'

insert into StatisticProblem
	select 2, 'incorrectly uses create date instead of event date for calculations'

insert into StatisticProblem
	select 3, 'Both problem 1 and problem 2'

update Statistic
set StatisticProblemId = 1
where StatisticProblemId is null

update Statistic
set StatisticProblemId = 3
where DocumentType = 'none' and
(Year(CreateDate) <> YEAR(EventDate) OR
 Year(CreateDate) = YEAR(EventDate) AND
 MONTH(CreateDate) <> MONTH(EventDate))
