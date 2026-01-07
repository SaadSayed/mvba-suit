
-- Are there any stat records without account records?

select *
from BankruptcyStatistic
where PropertyAccount_id is null

select *
from ( select BankruptcyCase_id, PropertyAccount_id, EventDate, CreateDate, SUM(IsNull(BaseTax,0)) BaseTax, SUM(IsNull(TotalDue,0)) TotalDue
	   from ( select BankruptcyCase_id, PropertyAccount_id, EventDate, CreateDate, Subjurisdiction_id, BaseTax, TotalDue
			  from BankruptcyStatistic			  
		      group by BankruptcyCase_id, PropertyAccount_id, EventDate, CreateDate, Subjurisdiction_id, BaseTax, TotalDue
	         ) a	  
	   group by BankruptcyCase_id, PropertyAccount_id, EventDate, CreateDate
	   ) b
  left join ( select bpa.Id PropertyAccount_id, bpa.AccountNumber, btr.Subjurisdiction_id, SUM(BaseTax) BaseTax
		 from BankruptcyPropertyAccount bpa
		   left join BankruptcyTaxRecord btr
			 on btr.BankruptcyPropertyAccount_id = bpa.Id
		 group by bpa.Id, bpa.AccountNumber, btr.Subjurisdiction_id ) c
	on b.PropertyAccount_id = c.PropertyAccount_id
where c.PropertyAccount_id is null

-- This should return no records

select COUNT(*)
from BankruptcyStatistic

-- 9,043

-- 13,611 for second pass - 6/6/2012

-- We have duplicated statistic records because we generate stats for all documents for each document created.
-- Fixed on April 27, 2012 in commit 31e63db0e2, but not rolled out as of 5/2/2012

select BaseTax, CaseEventType, CreateDate, DocumentType, Amended, EventDate, StatisticType, TotalDue, BankruptcyCase_id, 
       Attorney_id, Operator_id, PropertyAccount_id, Subjurisdiction_id, CaseNumber, JurisdictionCode, SubjurisdictionCode,
       AccountNumber, COUNT(*) dups
from BankruptcyStatistic
group by BaseTax, CaseEventType, CreateDate, DocumentType, Amended, EventDate, StatisticType, TotalDue, BankruptcyCase_id, 
       Attorney_id, Operator_id, PropertyAccount_id, Subjurisdiction_id, CaseNumber, JurisdictionCode, SubjurisdictionCode,
       AccountNumber
having COUNT(*) > 1;


select MIN(Id) FirstId, BaseTax, CaseEventType, CreateDate, DocumentType, Amended, EventDate, StatisticType, TotalDue, BankruptcyCase_id, 
       Attorney_id, Operator_id, PropertyAccount_id, Subjurisdiction_id, CaseNumber, JurisdictionCode, SubjurisdictionCode,
       AccountNumber, MIN(Id) FirstId, COUNT(*) dups
from BankruptcyStatistic
group by BaseTax, CaseEventType, CreateDate, DocumentType, Amended, EventDate, StatisticType, TotalDue, BankruptcyCase_id, 
       Attorney_id, Operator_id, PropertyAccount_id, Subjurisdiction_id, CaseNumber, JurisdictionCode, SubjurisdictionCode,
       AccountNumber

-- 3823 distinct bankruptcy stat records

-- 6470 for second pass

-- Delete the duplicate bankruptcy stat records:

delete bs
from BankruptcyStatistic bs
  left join ( select MIN(Id) Id
		      from BankruptcyStatistic
		      group by BaseTax, CaseEventType, CreateDate, DocumentType, Amended, EventDate, StatisticType, TotalDue, BankruptcyCase_id, 
		 	   	       Attorney_id, Operator_id, PropertyAccount_id, Subjurisdiction_id, CaseNumber, JurisdictionCode, SubjurisdictionCode,
		 		       AccountNumber
	    ) a
  on bs.Id = a.Id
where a.Id is null

-- 5520 rows deleted

-- 7141 rows deleted second pass


select COUNT(*)
from BankruptcyStatistic

-- should match the 3823 distinct bankruptcy stat records 

-- 3823, yay!

-- 6470 for second pass, yay!


select BaseTax, CaseEventType, CreateDate, DocumentType, Amended, EventDate, StatisticType, TotalDue, BankruptcyCase_id, 
       Attorney_id, Operator_id, PropertyAccount_id, Subjurisdiction_id, CaseNumber, JurisdictionCode, SubjurisdictionCode,
       AccountNumber, COUNT(*) dups
from BankruptcyStatistic
group by BaseTax, CaseEventType, CreateDate, DocumentType, Amended, EventDate, StatisticType, TotalDue, BankruptcyCase_id, 
       Attorney_id, Operator_id, PropertyAccount_id, Subjurisdiction_id, CaseNumber, JurisdictionCode, SubjurisdictionCode,
       AccountNumber
having COUNT(*) > 1;

-- Should no longer return any results