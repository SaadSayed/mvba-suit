

select bs.StatisticProblemId, bsp.Description, COUNT(*)
from BankruptcyStatistic bs
  join BankruptcyStatisticProblem bsp
    on bs.StatisticProblemId = bsp.Id
group by StatisticProblemId, bsp.Description
order by StatisticProblemId

-- Make sure we do not have any duplicate bankruptcy statistic records.

select BaseTax, CaseEventType, CreateDate, DocumentType, Amended, EventDate, StatisticType,
	   TotalDue, BankruptcyCase_id, Attorney_id, Operator_id, PropertyAccount_id,
	   Subjurisdiction_id, CaseNumber, JurisdictionCode, SubjurisdictionCode, AccountNumber,
	   StatisticProblemId,
       COUNT(*)
from BankruptcyStatistic
group by BaseTax, CaseEventType, CreateDate, DocumentType, Amended, EventDate, StatisticType,
	   TotalDue, BankruptcyCase_id, Attorney_id, Operator_id, PropertyAccount_id,
	   Subjurisdiction_id, CaseNumber, JurisdictionCode, SubjurisdictionCode, AccountNumber,
	   StatisticProblemId
having COUNT(*) > 1
order by CreateDate

-- This should return no results.

select CaseEventType, DocumentType, CreateDate, BankruptcyCase_id, StatisticProblemId, COUNT(*) StatRecs
from BankruptcyStatistic
where StatisticProblemId in (1, 2, 3)
group by CaseEventType, DocumentType, CreateDate, BankruptcyCase_id, StatisticProblemId
order by CaseEventType, DocumentType, CreateDate, BankruptcyCase_id, StatisticProblemId

select *
from BankruptcyStatistic
where StatisticProblemId = 1


select CaseEventType, DocumentType, StatisticType, Amended, CreateDate, EventDate,
		 BankruptcyCase_Id, CaseNumber, JurisdictionCode,
		 Subjurisdiction_id, SubjurisdictionCode, 
         Attorney_id, Operator_id, COUNT(*) Properties, MAX(BaseTax) BaseTax,
         MAX(TotalDue) TotalDue
--into #StatsRolledUp	   
from BankruptcyStatistic a
where StatisticProblemId in (1, 3)
group by CaseEventType, DocumentType, StatisticType, Amended, CreateDate, EventDate,
		 BankruptcyCase_Id, CaseNumber, JurisdictionCode,
		 Subjurisdiction_id, SubjurisdictionCode, 
         Attorney_id, Operator_id
         
select JurisdictionCode, ContractSortName
from Jurisdiction
where JurisdictionCode = 'L037'