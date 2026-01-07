
select Id, Description
into BankruptcyStatisticProblem
from StatisticProblem
where 1 = 2

insert into BankruptcyStatisticProblem
(Id, Description)
values ( 1, 'Incorrectly reports rolled up base tax and total due numbers across all subjurisdictions (problem 1)')

insert into BankruptcyStatisticProblem
(Id, Description)
values ( 2, 'Incorrectly includes tax records in proof of claim or admin expense claim (problem 2)')

insert into BankruptcyStatisticProblem
( Id, Description )
values ( 3, 'Incorrectly reports rolled up base tax and total due numbers across all subjurisdictions (problem 1) and incorrectly includes tax records in proof of claim or admin expense claim (problem 2)')

insert into BankruptcyStatisticProblem
( Id, Description )
values (101, 'Corrected base tax and total due numbers that were rolled up across all subjurisdictions (problem 1 fixed)')

insert into BankruptcyStatisticProblem
( Id, Description )
values (103, 'Corrected base tax and total due numbers that were rolled up across all subjurisdictions (problem 1 fixed), but still incorrectly includes tax records in proof of claim or admin expense claim (problem 2)')

insert into BankruptcyStatisticProblem
( Id, Description )
values (202, 'Corrected to exclude tax records in proof of claim or admin expense claim not applicable (problem 2 fixed)')

insert into BankruptcyStatisticProblem
( Id, Description )
values (303, 'Corrected base tax and total due numbers that were rolled up across all subjurisdictions (problem 1 fixed) and corrected to exclude tax records in proof of claim or admin expense claim not applicable (problem 2 fixed)')

update BankruptcyStatistic
  set StatisticProblemId = 2
where DocumentType in ('proofofclaim', 'adminexpenseclaim')
  and StatisticProblemId is null

update BankruptcyStatistic
  set StatisticProblemId = 3
where DocumentType in ('proofofclaim', 'adminexpenseclaim')
  and StatisticProblemId = 1