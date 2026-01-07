
-- Are there any stat records without account records?

select *
from BankruptcyStatistic bs
  left join BankruptcyPropertyAccount bpa
    on bs.PropertyAccount_id = bpa.Id
where bpa.Id is null    

-- This should return no records

-- This is a list of property accounts with stats without tax records

select distinct bs.PropertyAccount_id
from BankruptcyStatistic bs
  left join BankruptcyPropertyAccount bpa
    on bs.PropertyAccount_id = bpa.Id
  left join BankruptcyTaxRecord btr
    on bpa.Id = btr.BankruptcyPropertyAccount_id
where bpa.Id is null
  or btr.BankruptcyPropertyAccount_id is null
    
-- This should return no records
    

-- For problem stats type 1, Statistic records rolled up by Subjurisdiction:


--drop table #StatsRolledUp

select CaseEventType, DocumentType, StatisticType, Amended, CreateDate, EventDate,
		 BankruptcyCase_Id, CaseNumber, Subjurisdiction_id, SubjurisdictionCode, 
         Attorney_id, Operator_id, COUNT(*) Properties, MAX(BaseTax) BaseTax,
         MAX(TotalDue) TotalDue
into #StatsRolledUp	   
from BankruptcyStatistic a
where StatisticProblemId in (1, 3)
group by CaseEventType, DocumentType, StatisticType, Amended, CreateDate, EventDate,
		 BankruptcyCase_Id, CaseNumber, Subjurisdiction_id, SubjurisdictionCode, 
         Attorney_id, Operator_id
         
         
select *
from #StatsRolledUp

-- 677 rows

-- For problem stat records, find stats rolled up by Case_id and Subjurisdiction_id that do not match the 
-- base tax sum for the subjurisdictions included in the case. In other words, stats we can not fix base
-- tax and total due amounts using this technique.

--drop table #StatsRolledUpDontMatch

select b.*, c.BaseTax ActualBaseTax
into #StatsRolledUpDontMatch
from #StatsRolledUp b
  left join ( select bc.Id BankruptcyCase_id, btr.Subjurisdiction_id, SUM(BaseTax) BaseTax
			  from BankruptcyCase bc
	            join BankruptcyTract bt
                  on bc.Id = bt.BankruptcyCase_id
                join BankruptcyPropertyAccount bpa
                  on bt.Id = bpa.BankruptcyTract_id
		        left join BankruptcyTaxRecord btr
			      on btr.BankruptcyPropertyAccount_id = bpa.Id
			  group by bc.Id, btr.Subjurisdiction_id
  			 ) c
		on b.BankruptcyCase_id = c.BankruptcyCase_Id
		  and b.Subjurisdiction_id = c.Subjurisdiction_id
where IsNull(b.BaseTax, 0) != IsNull(c.BaseTax, 0)


select *
from #StatsRolledUpDontMatch

-- 11 don't match up

select b.*, c.BaseTax ActualBaseTax
into #StatsRolledUpMatch
from #StatsRolledUp b
  left join ( select bc.Id BankruptcyCase_id, btr.Subjurisdiction_id, SUM(BaseTax) BaseTax
			  from BankruptcyCase bc
	            join BankruptcyTract bt
                  on bc.Id = bt.BankruptcyCase_id
                join BankruptcyPropertyAccount bpa
                  on bt.Id = bpa.BankruptcyTract_id
		        left join BankruptcyTaxRecord btr
			      on btr.BankruptcyPropertyAccount_id = bpa.Id
			  group by bc.Id, btr.Subjurisdiction_id
  			 ) c
		on b.BankruptcyCase_id = c.BankruptcyCase_Id
		  and b.Subjurisdiction_id = c.Subjurisdiction_id
where IsNull(b.BaseTax, 0) = IsNull(c.BaseTax, 0)

-- 666 match up.


-- Cases and Dates to recalculate penalty, interest, and fees due
-- Save the output to a spreadsheet called CasesToFix.xlsx, and then save the spreadsheet to CasesToFix.csv.
-- Copy the spreadsheet to the bin\debug folder (c:\Projects\mvba-suit\src\SuitSystem.Core.Tests.Integration\bin\Debug) 

select distinct BankruptcyCase_id [BankruptcyCaseId], dateadd(m, datediff(m, 0, IsNull(EventDate, CreateDate)), 0) CalcDate
from #StatsRolledUpMatch
order by BankruptcyCase_id, CalcDate

-- Run the CalculateTaxForCase() method in SuitSystem.Core.Tests.Integration.TaxCalculator.BankruptcyTaxServiceTests
-- Then, import the BankruptcyTaxCalculations.csv and BankruptcyTaxCalculationsDetail.csv into the TaxCalculations
-- and TaxCalculationsDetail tables, respectively:

 
-- drop table [dbo].[BankruptcyTaxCalculations]

CREATE TABLE [dbo].[BankruptcyTaxCalculations](
	[BankruptcyCase_id] [int] NULL,
	[PropertyAccount_id] [int] NULL,
	[Subjurisdiction_id] [int] NULL,
	[CalcDate] [date] NULL,
	[BaseTax] [decimal](38, 2) NULL,
	[TotalDue] [decimal](38, 2) NULL,
	[BaseTaxPerTaxRecords] [decimal] (38,2) NULL,
	[TotalDuePerTaxRecords] [decimal](38,2) NULL
	
) ON [PRIMARY]

go

create index BankruptcyTaxCalculationIndex 
on BankruptcyTaxCalculations (BankruptcyCase_id, PropertyAccount_id, Subjurisdiction_id, CalcDate)

go


-- drop table [dbo].[BankruptcyTaxCalculationsDetail]

CREATE TABLE [dbo].[BankruptcyTaxCalculationsDetail](
	[BankruptcyCase_id] [int] NULL,
	[PropertyAccount_id] [int] NULL,
	[Subjurisdiction_id] [int] NULL,
	[CalcDate] [date] NULL,
	[TaxYear] [int] NULL,
	[BaseTax] [decimal](38, 2) NULL,
	[TotalDue] [decimal](38, 2) NULL
) ON [PRIMARY]

go

-- Use the SQL Import/Export Wizard to populate the BankruptcyTaxCalculations
-- and BankrutpcyTaxCalculationDetails tables from the csv files generated
-- by the tests.

select *
from BankruptcyTaxCalculations

-- 1,498

select *
from BankruptcyTaxCalculationsDetail

-- 3,220


update a
  set a.BaseTaxPerTaxRecords = b.BaseTax,
      a.TotalDuePerTaxRecords = b.TotalDue 
from BankruptcyTaxCalculations a
  join ( select BankruptcyCase_id, PropertyAccount_id, Subjurisdiction_id, CalcDate, sum(BaseTax) BaseTax, sum(TotalDue) TotalDue
		 from BankruptcyTaxCalculationsDetail
		 group by BankruptcyCase_id, PropertyAccount_id, Subjurisdiction_id, CalcDate
		 ) b
    on a.BankruptcyCase_id = b.BankruptcyCase_id
    and a.PropertyAccount_id = b.PropertyAccount_id
    and a.Subjurisdiction_id = b.Subjurisdiction_id
    and a.CalcDate = b.CalcDate
    

-- How many records have different base tax values from the underlying tax records?
-- These are from the use of BankruptcyClaimTaxRecords instead of BankruptcyTaxRecords
    
select *
from TaxCalculations
where BaseTax != BaseTaxPerTaxRecords

-- 0

-- How many records have different total due values from the underlying tax records?
-- These are from the use of BankruptcyClaimTaxRecords instead of BankruptcyTaxRecords

select *
from TaxCalculations
where BaseTax = BaseTaxPerTaxRecords
  and TotalDue != TotalDuePerTaxRecords
  
-- 82

-- Query to update the base tax and total due amounts:


select *
from #StatsRolledUpMatch b

-- drop table #StatsToBeUpdated

select y.Id
into #StatsToBeUpdated
from BankruptcyTaxCalculations x
  join ( select s.*
		 from BankruptcyStatistic s
		   join #StatsRolledUpMatch b
		     on s.CaseEventType = b.CaseEventType
			 and s.DocumentType = b.DocumentType
			 and s.BankruptcyCase_id = b.BankruptcyCase_id
			 and s.Subjurisdiction_id = b.Subjurisdiction_id
			 and s.CreateDate = b.CreateDate
			 and s.Attorney_id = b.Attorney_id
			 and s.Operator_id = b.Operator_id
		 where s.StatisticProblemId in (1, 3)
		) y
    on x.BankruptcyCase_id = y.BankruptcyCase_id
	and x.PropertyAccount_id = y.PropertyAccount_id
	and x.Subjurisdiction_id = y.Subjurisdiction_id
	and x.CalcDate = dateadd(m, datediff(m, 0, IsNull(y.EventDate, y.CreateDate)), 0)
    
-- 2,575

select *
from #StatsToBeUpdated

-- drop table #StatsCanBeUpdated

select s.*
into #StatsCanBeUpdated
from BankruptcyStatistic s  
  join #StatsRolledUpMatch b
    on s.CaseEventType = b.CaseEventType
    and s.DocumentType = b.DocumentType
    and s.BankruptcyCase_id = b.BankruptcyCase_id
    and s.Subjurisdiction_id = b.Subjurisdiction_id
    and s.CreateDate = b.CreateDate
    and s.Attorney_id = b.Attorney_id
    and s.Operator_id = b.Operator_id    
where s.StatisticProblemId in (1, 3)

--  2,575

select y.*
from #StatsToBeUpdated x
  right join #StatsCanBeUpdated y 
  on x.Id = y.Id
where x.Id is null

-- no rows can be updated that are not in the list to update. Great!

select s.*
from BankruptcyStatistic s
  left join #StatsToBeUpdated u
    on s.Id = u.Id
where s.StatisticProblemId in (1, 3)
  and u.Id is null
  
-- 33 rows can not be updated

-- These are records that we did not pass through the CalculateTaxForCase()
-- because the base tax amounts in the stat record did not match those
-- in the BankruptcyTaxRecords.

select *
from #StatsRolledUpDontMatch a
  right join ( select s.*
			   from BankruptcyStatistic s
				 left join #StatsToBeUpdated u
				   on s.Id = u.Id
			   where s.StatisticProblemId in (1, 3)
				  and u.Id is null
			 ) b
  on a.CaseEventType = b.CaseEventType
  and a.DocumentType = b.DocumentType
  and a.StatisticType = b.StatisticType
  and a.CreateDate = b.CreateDate
  and a.BankruptcyCase_id = b.BankruptcyCase_id
  and a.Subjurisdiction_id = b.Subjurisdiction_id
  and a.Attorney_id = b.Attorney_id
  and a.Operator_id = b.Operator_id
where a.CaseEventType is null  

select count(*)
from BankruptcyStatistic 
where StatisticProblemId in (1, 3)

-- 2,608 total stats with problem ids

-- 33 / 2,608 = 1.20% can not be updated automatically


-- Verify that TaxCalculations, rolled up by Subjurisdiction, match
-- the Statistic's BaseTax value to the rolled up BaseTax value or
-- the rolled up BaseTaxPerTaxRecords AND match the Statistic's TotalDue
-- value to the rolled up TotalDue value or the rolled up
-- TotalDuePerTaxRecords value.

-- This query joins the BankruptcyStatistics to the BankruptcyTaxCalcultions
-- to ensure that all 2575 records to be updated are represented

select bs.Id, bs.CaseEventType, bs.DocumentType, bs.StatisticType, 
	   bs.BankruptcyCase_id,
	   bs.PropertyAccount_id, bs.Subjurisdiction_id, bs.StatisticProblemId,
	   bs.CreateDate, bs.EventDate,
	   tc.CalcDate, bs.BaseTax, tc.BaseTax, tc.BaseTaxPerTaxRecords,
	   bs.TotalDue, tc.TotalDue, tc.TotalDuePerTaxRecords
from BankruptcyStatistic bs
  join ( select BankruptcyCase_id, Subjurisdiction_id, CalcDate,
			    sum(BaseTax) BaseTax, sum(TotalDue) TotalDue,
          	    sum(BaseTaxPerTaxRecords) BaseTaxPerTaxRecords,
	            sum(TotalDuePerTaxRecords) TotalDuePerTaxRecords
         from BankruptcyTaxCalculations
         group by BankruptcyCase_id, Subjurisdiction_id, CalcDate ) tc
    on bs.BankruptcyCase_id = tc.BankruptcyCase_id
      and bs.Subjurisdiction_id = tc.Subjurisdiction_id
      and dateadd(m, datediff(m, 0, IsNull(bs.EventDate, bs.CreateDate)), 0) = tc.CalcDate
    join #StatsToBeUpdated u
      on bs.Id = u.Id

-- Same query, but showing the BankruptcyTaxCalculation records that have different
-- base tax or total due than the BankruptcyStatistic records when rolled up by
-- Subjurisdiction.

select bs.Id, bs.CaseEventType, bs.DocumentType, bs.StatisticType, 
	   bs.BankruptcyCase_id,
	   bs.PropertyAccount_id, bs.Subjurisdiction_id, bs.StatisticProblemId,
	   bs.CreateDate, bs.EventDate,
	   tc.CalcDate, bs.BaseTax, tc.BaseTax, tc.BaseTaxPerTaxRecords,
	   bs.TotalDue, tc.TotalDue, tc.TotalDuePerTaxRecords
from BankruptcyStatistic bs
  join ( select BankruptcyCase_id, Subjurisdiction_id, CalcDate,
			    sum(BaseTax) BaseTax, sum(TotalDue) TotalDue,
          	    sum(BaseTaxPerTaxRecords) BaseTaxPerTaxRecords,
	            sum(TotalDuePerTaxRecords) TotalDuePerTaxRecords
         from BankruptcyTaxCalculations
         group by BankruptcyCase_id, Subjurisdiction_id, CalcDate ) tc
    on bs.BankruptcyCase_id = tc.BankruptcyCase_id
      and bs.Subjurisdiction_id = tc.Subjurisdiction_id
      and dateadd(m, datediff(m, 0, IsNull(bs.EventDate, bs.CreateDate)), 0) = tc.CalcDate
    join #StatsToBeUpdated u
      on bs.Id = u.Id
where bs.BaseTax != tc.BaseTax
  and bs.BaseTax != tc.BaseTaxPerTaxRecords
  and bs.TotalDue != tc.TotalDue
  and bs.TotalDue != tc.TotalDuePerTaxRecords  

-- Select statement that will be used for the update

select s.Id, s.CaseEventType, s.DocumentType, s.StatisticType, 
	   s.BankruptcyCase_id, s.PropertyAccount_id, s.Subjurisdiction_id,
	   s.StatisticProblemId, s.CreateDate, s.EventDate,
	   tc.BaseTax as UpdatedBaseTax, tc.TotalDue as UpdatedTotalDue,
	   tc.CalcDate, s.BaseTax, tc.BaseTax, tc.TotalDue, s.TotalDue
from BankruptcyStatistic s
  join BankruptcyTaxCalculations tc
    on s.BankruptcyCase_id = tc.BankruptcyCase_id
    and s.PropertyAccount_id = tc.PropertyAccount_id
    and s.Subjurisdiction_id = tc.Subjurisdiction_id
    and dateadd(m, datediff(m, 0, IsNull(s.EventDate, s.CreateDate)), 0) = tc.CalcDate
  join #StatsToBeUpdated u
    on s.Id = u.Id

-- 2,575


update s
  set s.BaseTax = tc.BaseTax,
      s.TotalDue = tc.TotalDue,
      s.StatisticProblemId = s.StatisticProblemId + 100
from BankruptcyStatistic s   
  join BankruptcyTaxCalculations tc
    on s.BankruptcyCase_id = tc.BankruptcyCase_id
    and s.PropertyAccount_id = tc.PropertyAccount_id
    and s.Subjurisdiction_id = tc.Subjurisdiction_id
    and dateadd(m, datediff(m, 0, IsNull(s.EventDate, s.CreateDate)), 0) = tc.CalcDate
  join #StatsToBeUpdated u
    on s.Id = u.Id
    
select StatisticProblemId, count(*)
from BankruptcyStatistic
group by StatisticProblemId
order by StatisticProblemId
