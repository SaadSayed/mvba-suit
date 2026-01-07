
-- Are there any bankruptcy case event records without account records?

select bce.Document, bce.CreateDate, bce.BankruptcyCase_id, bc.BankruptcyPropertyAccount_id,
       bc.BaseTax ClaimBaseTax
from BankruptcyCaseEvent bce
  join BankruptcyClaim bc
    on bce.Id = bc.BankruptcyCaseEvent_id
  join BankruptcyCase bc2
    on bce.BankruptcyCase_id = bc2.Id
  join BankruptcyTract bt
    on bc2.Id = bt.BankruptcyCase_id
  join BankruptcyPropertyAccount bpa
    on bt.Id = bpa.BankruptcyTract_id
    and bc.BankruptcyPropertyAccount_id = bpa.Id
  left join BankruptcyClaimTaxRecord bctr
    on bpa.Id = bctr.BankruptcyPropertyAccount_id
where bce.Document in ('proofofclaim', 'adminexpenseclaim')
  and bce.CreateDate < '04/05/2012'
  and bctr.BankruptcyPropertyAccount_id is null;
  
-- This should return no records

select bce.Document, bce.CreateDate, bce.BankruptcyCase_id, bc2.Id BankruptcyCase_id2, bc.BankruptcyPropertyAccount_id,
       bt.Id BankruptcyTractId, bpa.Id BankruptcyPropertyAccount_id2, bc.BaseTax ClaimBaseTax, sum(IsNull(bctr.BaseTax,0)) BaseTax
from BankruptcyCaseEvent bce
  join BankruptcyClaim bc
    on bce.Id = bc.BankruptcyCaseEvent_id
  join BankruptcyCase bc2
    on bce.BankruptcyCase_id = bc2.Id
  join BankruptcyTract bt
    on bc2.Id = bt.BankruptcyCase_id
  join BankruptcyPropertyAccount bpa
    on bt.Id = bpa.BankruptcyTract_id
    and bc.BankruptcyPropertyAccount_id = bpa.Id
  join BankruptcyClaimTaxRecord bctr
    on bpa.Id = bctr.BankruptcyPropertyAccount_id
where bce.Document in ('proofofclaim', 'adminexpenseclaim')
  and bce.CreateDate < '04/05/2012'
group by bce.Document, bce.CreateDate, bce.BankruptcyCase_id, bc2.Id, bc.BankruptcyPropertyAccount_id,
       bt.Id, bpa.Id, bc.BaseTax 
having SUM(ISNULL(bctr.BaseTax,0)) != bc.BaseTax       
order by bce.CreateDate, bce.BankruptcyCase_id, bc.BankruptcyPropertyAccount_id

-- 
-- For problem stats type 1, Statistic records rolled up by Subjurisdiction:

--drop table #StatsRolledUp

select bce.Document, bce.CreateDate, bce.BankruptcyCase_id, bc2.Id BankruptcyCase_id2, bc.BankruptcyPropertyAccount_id,
       bt.Id BankruptcyTractId, bpa.Id BankruptcyPropertyAccount_id2, bc.BaseTax ClaimBaseTax, sum(IsNull(bctr.BaseTax,0)) BaseTax
from BankruptcyCaseEvent bce
  join BankruptcyClaim bc
    on bce.Id = bc.BankruptcyCaseEvent_id
  join BankruptcyCase bc2
    on bce.BankruptcyCase_id = bc2.Id
  join BankruptcyTract bt
    on bc2.Id = bt.BankruptcyCase_id
  join BankruptcyPropertyAccount bpa
    on bt.Id = bpa.BankruptcyTract_id
    and bc.BankruptcyPropertyAccount_id = bpa.Id
  join BankruptcyClaimTaxRecord bctr
    on bpa.Id = bctr.BankruptcyPropertyAccount_id
where bce.Document in ('proofofclaim', 'adminexpenseclaim')
  and bce.CreateDate < '04/05/2012'
group by bce.Document, bce.CreateDate, bce.BankruptcyCase_id, bc2.Id, bc.BankruptcyPropertyAccount_id,
       bt.Id, bpa.Id, bc.BaseTax 
having SUM(ISNULL(bctr.BaseTax,0)) = bc.BaseTax       
order by bce.CreateDate, bce.BankruptcyCase_id, bc.BankruptcyPropertyAccount_id


-- Cases and Dates to recalculate penalty, interest, and fees due
-- Save the output to a spreadsheet called CasesToFix.xlsx, and then save the spreadsheet to CasesToFix.csv.
-- Copy the spreadsheet to the bin\debug folder (c:\Projects\mvba-suit\src\SuitSystem.Core.Tests.Integration\bin\Debug) 

select distinct BankruptcyCase_id BankruptcyCaseId, dateadd(m, datediff(m, 0, CreateDate), 0) CalcDate
from ( select bce.Document, bce.CreateDate, bce.BankruptcyCase_id, bc2.Id BankruptcyCase_id2, bc.BankruptcyPropertyAccount_id,
			  bt.Id BankruptcyTractId, bpa.Id BankruptcyPropertyAccount_id2, bc.BaseTax ClaimBaseTax, sum(IsNull(bctr.BaseTax,0)) BaseTax
	   from BankruptcyCaseEvent bce
	     join BankruptcyClaim bc
		   on bce.Id = bc.BankruptcyCaseEvent_id
		 join BankruptcyCase bc2
		   on bce.BankruptcyCase_id = bc2.Id
		 join BankruptcyTract bt
		   on bc2.Id = bt.BankruptcyCase_id
		 join BankruptcyPropertyAccount bpa
		   on bt.Id = bpa.BankruptcyTract_id
		   and bc.BankruptcyPropertyAccount_id = bpa.Id
		 join BankruptcyClaimTaxRecord bctr
		   on bpa.Id = bctr.BankruptcyPropertyAccount_id
	   where bce.Document in ('proofofclaim', 'adminexpenseclaim')
		 and bce.CreateDate < '04/05/2012'
	   group by bce.Document, bce.CreateDate, bce.BankruptcyCase_id, bc2.Id, bc.BankruptcyPropertyAccount_id,
				bt.Id, bpa.Id, bc.BaseTax 
	   having SUM(ISNULL(bctr.BaseTax,0)) = bc.BaseTax
	  ) a


-- Run the CalculateTaxForCase() method in SuitSystem.Core.Tests.Integration.TaxCalculator.BankruptcyTaxServiceTests
-- Then, import the BankruptcyTaxCalculations.csv and BankruptcyTaxCalculationsDetail.csv into the TaxCalculations
-- and TaxCalculationsDetail tables, respectively:

 
drop table [dbo].[BankruptcyTaxCalculations]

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


drop table [dbo].[BankruptcyTaxCalculationsDetail]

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

-- 501

select *
from BankruptcyTaxCalculationsDetail

-- 1,182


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
    

select bce.Document, bce.CreateDate, bce.BankruptcyCase_id, bc.BankruptcyPropertyAccount_id,
       bc.BaseTax ClaimBaseTax, btc.BaseTax, btc.TotalDue
from BankruptcyCaseEvent bce
  join BankruptcyClaim bc
    on bce.Id = bc.BankruptcyCaseEvent_id
  join BankruptcyTaxCalculations btc
    on bce.BankruptcyCase_id = btc.BankruptcyCase_id
    and bc.BankruptcyPropertyAccount_id = btc.PropertyAccount_id
where bce.Document in ('proofofclaim', 'adminexpenseclaim')
  and bce.CreateDate < '04/05/2012'  
order by bce.CreateDate, bce.BankruptcyCase_id, bc.BankruptcyPropertyAccount_id


-- Create stats where the base tax and total due roll up to match 
-- the associated BankruptcyCaseEvent and BankruptcyClaim

select bce.Id BankruptcyCaseEvent_id, bc.Id,
	   bce.Document, bce.CreateDate, bce.BankruptcyCase_id,
	   bc.BankruptcyPropertyAccount_id,
       bc.BaseTax ClaimBaseTax, sum(btc.BaseTax) ActualBaseTax,
       bc.TotalDue ClaimTotalDue, sum(btc.TotalDue) ActualTotalDue
from BankruptcyCaseEvent bce
  join BankruptcyClaim bc
    on bce.Id = bc.BankruptcyCaseEvent_id
  join BankruptcyTaxCalculations btc
    on bce.BankruptcyCase_id = btc.BankruptcyCase_id
    and bc.BankruptcyPropertyAccount_id = btc.PropertyAccount_id
where bce.Document in ('proofofclaim', 'adminexpenseclaim')
  and bce.CreateDate < '04/05/2012'  
group by bce.Id, bc.Id, bce.Document, bce.CreateDate,
		 bce.BankruptcyCase_id, bc.BankruptcyPropertyAccount_id,
		 bc.BaseTax, bc.TotalDue
having bc.BaseTax = SUM(btc.BaseTax)
  and bc.TotalDue = SUM(btc.TotalDue)       
order by bce.CreateDate, bce.BankruptcyCase_id, bc.BankruptcyPropertyAccount_id


select bce.Id BankruptcyCaseEvent_id, bc.Id BankruptcyClaim_id
into #StatsToBeCreated
from BankruptcyCaseEvent bce
  join BankruptcyClaim bc
    on bce.Id = bc.BankruptcyCaseEvent_id
  join BankruptcyTaxCalculations btc
    on bce.BankruptcyCase_id = btc.BankruptcyCase_id
    and bc.BankruptcyPropertyAccount_id = btc.PropertyAccount_id
where bce.Document in ('proofofclaim', 'adminexpenseclaim')
  and bce.CreateDate < '04/05/2012'  
group by bce.Id, bc.Id, bce.Document, bce.CreateDate,
		 bce.BankruptcyCase_id, bc.BankruptcyPropertyAccount_id,
		 bc.BaseTax, bc.TotalDue
having bc.BaseTax = SUM(btc.BaseTax)
  and bc.TotalDue = SUM(btc.TotalDue)       
order by bce.CreateDate, bce.BankruptcyCase_id, bc.BankruptcyPropertyAccount_id  


-- Query to update the base tax and total due amounts:

select *
from #StatsToBeCreated

-- 216

insert into BankruptcyStatisticProblem
( Id, Description)
values ( 404, 'Historical Statistics for claims added on 6/6/2012' )

insert into BankruptcyStatistic
( Id, BaseTax, CaseEventType, CreateDate, DocumentType, Amended,
  EventDate, StatisticType, TotalDue, BankruptcyCase_id, 
  Attorney_id, Operator_id, PropertyAccount_id, Subjurisdiction_id,
  CaseNumber, JurisdictionCode, SubjurisdictionCode, AccountNumber,
  StatisticProblemId )
select 10000 + row_number() over (order by bce.CreateDate, bce.BankruptcyCase_id, bc.BankruptcyPropertyAccount_id) Id,
	   btc.BaseTax, bce.Event CaseEventType, bce.CreateDate,
	   bce.Document DocumentType,
	   case when bce.Details = 'Amended' then 1 else null end Amended,
	   null EventDate, 'documentgenerated' StatisticType,
	   btc.TotalDue, bce.BankruptcyCase_id, bc2.SigningAttorney_id Attorney_id,
       bce.CreatedBy_id Operator_id,
       bc.BankruptcyPropertyAccount_id PropertyAccount_id,
       Subjurisdiction_id, bc2.CaseNumber, j.JurisdictionCode,
       s.SubjurisdictionCode, bpa.AccountNumber, 404 StatisticProblemId
from BankruptcyCaseEvent bce
  join BankruptcyClaim bc
    on bce.Id = bc.BankruptcyCaseEvent_id
  join #StatsToBeCreated stbc
    on bce.Id = stbc.BankruptcyCaseEvent_id
    and bc.Id = stbc.BankruptcyClaim_id 
  join BankruptcyTaxCalculations btc
    on bce.BankruptcyCase_id = btc.BankruptcyCase_id
    and bc.BankruptcyPropertyAccount_id = btc.PropertyAccount_id
  join BankruptcyCase bc2
    on btc.BankruptcyCase_id = bc2.Id
  join BankruptcyTract bt
    on bc2.Id = bt.BankruptcyCase_id
  join BankruptcyPropertyAccount bpa
    on bt.Id = bpa.BankruptcyTract_id
    and btc.PropertyAccount_id = bpa.Id
  join Jurisdiction j
    on bpa.Jurisdiction_id = j.Id
  join Subjurisdiction s
    on btc.Subjurisdiction_id = s.Id  
order by bce.CreateDate, bce.BankruptcyCase_id, bc.BankruptcyPropertyAccount_id



    
select StatisticProblemId, count(*)
from BankruptcyStatistic
group by StatisticProblemId
order by StatisticProblemId

