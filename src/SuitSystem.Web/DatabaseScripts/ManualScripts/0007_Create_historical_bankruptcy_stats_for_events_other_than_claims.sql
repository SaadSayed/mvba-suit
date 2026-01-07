
select Document, COUNT(*)
from BankruptcyCaseEvent
where Event = 'documentcreated'
  and Document not in ('proofofclaim', 'adminexpenseclaim', 'noticeofbankruptcyfiling')
group by Document

-- Bankruptcy Statistics rolled up by Jurisdiction

select StatisticType, CaseEventType, DocumentType, Amended, CreateDate, EventDate,
       BankruptcyCase_id, CaseNumber, Attorney_id, Operator_id,       
       JurisdictionCode, StatisticProblemId, COUNT(*) Properties,
       SUM(BaseTax) BaseTax, SUM(TotalDue) TotalDue
from BankruptcyStatistic
where CaseEventType = 'documentcreated'
  and DocumentType not in ('proofofclaim', 'adminexpenseclaim', 'noticeofbankruptcyfiling')
group by StatisticType, CaseEventType, DocumentType, Amended, CreateDate, EventDate,
       BankruptcyCase_id, CaseNumber, Attorney_id, Operator_id,
       JurisdictionCode, StatisticProblemId

-- 223 rows, 1,136 after inserts
       
-- Bankruptcy Case Events including Claimant where applicable:

select bce.Event, bce.Document, bce.CreateDate, bce.EventDate, bce.Details,
	   bce.ReferenceId, bce.CreatedBy_id, c.Jurisdiction_id
from BankruptcyCaseEvent bce
  left join Claimant c
    on bce.ReferenceId = c.Id
where Event = 'documentcreated'
  and Document not in ('proofofclaim', 'adminexpenseclaim', 'noticeofbankruptcyfiling')
order by CreateDate

-- 888 rows

select a.*, b.*
from ( select bce.*, c.Jurisdiction_id
	   from BankruptcyCaseEvent bce
	     left join Claimant c
		   on bce.ReferenceId = c.Id
	   where Event = 'documentcreated'
	     and Document not in ('proofofclaim', 'adminexpenseclaim', 'noticeofbankruptcyfiling')
	 ) a
  full join ( select bs.CaseEventType, bs.DocumentType, bs.CreateDate, bs.EventDate, bs.BankruptcyCase_id, j.Id Jurisdiction_id, COUNT(*) properties
			  from BankruptcyStatistic bs
			    join Jurisdiction j
				  on bs.JurisdictionCode = j.JurisdictionCode
			  where CaseEventType = 'documentcreated'
				and DocumentType not in ('proofofclaim', 'adminexpenseclaim', 'noticeofbankruptcyfiling')
			  group by bs.CaseEventType, bs.DocumentType, bs.CreateDate, bs.EventDate, bs.BankruptcyCase_id, j.Id
			) b 
  on a.Event = b.CaseEventType
  and a.Document = b.DocumentType
  and a.CreateDate = b.CreateDate
  and a.BankruptcyCase_id = b.BankruptcyCase_id  
  and ( a.Jurisdiction_id = b.Jurisdiction_id
    or a.Jurisdiction_id is null )
order by IsNull(a.CreateDate, b.CreateDate), IsNull(a.BankruptcyCase_id, b.BankruptcyCase_id)

-- 893 rows

-- Bankruptcy Case Events that match up to Bankruptcy Statistics:

select a.*, b.*
from ( select bce.*, c.Jurisdiction_id
	   from BankruptcyCaseEvent bce
	     left join Claimant c
		   on bce.ReferenceId = c.Id
	   where Event = 'documentcreated'
	     and Document not in ('proofofclaim', 'adminexpenseclaim', 'noticeofbankruptcyfiling')
	 ) a
  join ( select bs.CaseEventType, bs.DocumentType, bs.CreateDate, bs.EventDate, bs.BankruptcyCase_id, j.Id Jurisdiction_id, COUNT(*) properties
			  from BankruptcyStatistic bs
			    join Jurisdiction j
				  on bs.JurisdictionCode = j.JurisdictionCode
			  where CaseEventType = 'documentcreated'
				and DocumentType not in ('proofofclaim', 'adminexpenseclaim', 'noticeofbankruptcyfiling')
			  group by bs.CaseEventType, bs.DocumentType, bs.CreateDate, bs.EventDate, bs.BankruptcyCase_id, j.Id
			) b 
  on a.Event = b.CaseEventType
  and a.Document = b.DocumentType
  and a.CreateDate = b.CreateDate
  and a.BankruptcyCase_id = b.BankruptcyCase_id  
  and ( a.Jurisdiction_id = b.Jurisdiction_id
    or a.Jurisdiction_id is null )
order by IsNull(a.CreateDate, b.CreateDate), IsNull(a.BankruptcyCase_id, b.BankruptcyCase_id)

-- 218 Bankruptcy Case Event / Bankruptcy Stat records match up, 751 after inserts


-- Bankruptcy Statistics without associated Bankruptcy Case Events:

select b.*
from ( select bce.*, c.Jurisdiction_id
	   from BankruptcyCaseEvent bce
	     left join Claimant c
		   on bce.ReferenceId = c.Id
	   where Event = 'documentcreated'
	     and Document not in ('proofofclaim', 'adminexpenseclaim', 'noticeofbankruptcyfiling')
	 ) a
  right join ( select bs.CaseEventType, bs.DocumentType, bs.CreateDate, bs.EventDate, bs.BankruptcyCase_id, j.Id Jurisdiction_id, COUNT(*) properties
			  from BankruptcyStatistic bs
			    join Jurisdiction j
				  on bs.JurisdictionCode = j.JurisdictionCode
			  where CaseEventType = 'documentcreated'
				and DocumentType not in ('proofofclaim', 'adminexpenseclaim', 'noticeofbankruptcyfiling')
			  group by bs.CaseEventType, bs.DocumentType, bs.CreateDate, bs.EventDate, bs.BankruptcyCase_id, j.Id
			) b 
  on a.Event = b.CaseEventType
  and a.Document = b.DocumentType
  and a.CreateDate = b.CreateDate
  and a.BankruptcyCase_id = b.BankruptcyCase_id
  and ( a.Jurisdiction_id = b.Jurisdiction_id
    or a.Jurisdiction_id is null )
where a.Event is null  
order by b.CreateDate, b.BankruptcyCase_id

-- 5, these need to be investigated in the future:

-- CaseEventType	DocumentType	CreateDate	EventDate	BankruptcyCase_id	Jurisdiction_id	properties
-- documentcreated	noticeofappearance	2012-06-05 14:50:12.000	2012-06-05 14:50:12.000	15698693	9017	2
-- documentcreated	noticeofappearance	2012-06-05 14:50:12.000	2012-06-05 14:50:12.000	15698693	9023	2
-- documentcreated	noticeofappearance	2012-06-05 14:50:12.000	2012-06-05 14:50:12.000	15698693	9073	4
-- documentcreated	noticeofappearance	2012-06-05 14:50:12.000	2012-06-05 14:50:12.000	15698693	9077	2
-- documentcreated	noticeofappearance	2012-06-05 14:50:12.000	2012-06-05 14:50:12.000	15698693	9086	4

-- Bankruptcy Case Events without associated Bankruptcy Statistics:

drop table #MissingStats

select a.Id, a.Event, a.Document, a.CreateDate,
	   a.EventDate, a.Details, a.ReferenceId, a.BankruptcyCase_id, a.CreatedBy_id, a.Jurisdiction_id
into #MissingStats	   
from ( select bce.*, c.Jurisdiction_id
	   from BankruptcyCaseEvent bce
	     left join Claimant c
		   on bce.ReferenceId = c.Id
	   where Event = 'documentcreated'
	     and Document not in ('proofofclaim', 'adminexpenseclaim', 'noticeofbankruptcyfiling')
	 ) a
  left join ( select bs.CaseEventType, bs.DocumentType, bs.CreateDate, bs.EventDate, bs.BankruptcyCase_id, j.Id Jurisdiction_id, COUNT(*) properties
			  from BankruptcyStatistic bs
			    join Jurisdiction j
				  on bs.JurisdictionCode = j.JurisdictionCode
			  where CaseEventType = 'documentcreated'
				and DocumentType not in ('proofofclaim', 'adminexpenseclaim', 'noticeofbankruptcyfiling')
			  group by bs.CaseEventType, bs.DocumentType, bs.CreateDate, bs.EventDate, bs.BankruptcyCase_id, j.Id
			) b 
  on a.Event = b.CaseEventType
  and a.Document = b.DocumentType
  and a.CreateDate = b.CreateDate
  and a.BankruptcyCase_id = b.BankruptcyCase_id  
  and ( a.Jurisdiction_id = b.Jurisdiction_id
    or a.Jurisdiction_id is null )    
where b.CaseEventType is null
order by a.CreateDate, a.BankruptcyCase_id
  
-- 670 rows, 137 after inserts

-- Bankruptcy Case Events for notices of appearance on or after 5/6/2012:

drop table #MissingStatsDetail

select 'Notice of Appearance after 5/6/2012' Reason, 'false' Explained, Id, Event, Document, CreateDate,
	   EventDate, Details, ReferenceId, BankruptcyCase_id, CreatedBy_id, Jurisdiction_id
into #MissingStatsDetail
from #MissingStats
where Document = 'noticeofappearance'
  and CreateDate >= '05/06/2012'
  
-- 126 are for notices of appearance on or after 5/6/2012 (these need to be investigated)


-- Bankruptcy case events for notices of appearance before 5/6/2012 (the day we started collecting stats on notices of appearance):

insert into #MissingStatsDetail
( Reason, Explained, Id, Event, Document, CreateDate, EventDate, Details,
  ReferenceId, BankruptcyCase_id, CreatedBy_id, Jurisdiction_id )
select 'Historical Notice of Appearance' Reason, 'true' Explained, Id, Event, Document, CreateDate,
	   EventDate, Details, ReferenceId, BankruptcyCase_id, CreatedBy_id, Jurisdiction_id
from #MissingStats
where Document = 'noticeofappearance'
  and CreateDate < '05/06/2012'

-- 521 are for notices of appearance before 5/6/2012
--   0 after inserts


-- Historical records for objection to plan before 4/5/2012 (before we started collecting statistics):

insert into #MissingStatsDetail
( Reason, Explained, Id, Event, Document, CreateDate, EventDate, Details,
  ReferenceId, BankruptcyCase_id, CreatedBy_id, Jurisdiction_id )
select 'Historical Objection to Plan' Reason, 'true' Explained, Id, Event, Document, CreateDate,
	   EventDate, Details, ReferenceId, BankruptcyCase_id, CreatedBy_id, Jurisdiction_id
from #MissingStats
where Document != 'noticeofappearance'
  and CreateDate < '04/05/2012'

-- 7 are historical records for objection to plans (chapter 12 and 13) before we started collecting stats on 4/5/2012
-- 0 after inserts

-- Bankruptcy Case Events without associated Bankruptcy Statistic records because there are no tax records (see FogBugz case 23342)

drop table #BadCases

select distinct BankruptcyCase_Id, Jurisdiction_id
into #BadCases
from #MissingStats
where Document != 'noticeofappearance'
  and CreateDate >= '04/05/2012'
  
-- 16 rows, 11 after insert  


insert into #MissingStatsDetail
( Reason, Explained, Id, Event, Document, CreateDate, EventDate, Details,
  ReferenceId, BankruptcyCase_id, CreatedBy_id, Jurisdiction_id )
select 'No Tax Records' Reason, 'true' Explained, a.Id, a.Event, a.Document, a.CreateDate,
	   a.EventDate, a.Details, a.ReferenceId, a.BankruptcyCase_id, a.CreatedBy_id, a.Jurisdiction_id
from #MissingStats a
  join ( select distinct bc.Id BankruptcyCase_id, bpa.Jurisdiction_id
		 from BankruptcyCase bc
		   join BankruptcyTract bt
		     on bc.Id = bt.BankruptcyCase_id
		   join BankruptcyPropertyAccount bpa
			 on bt.Id = bpa.BankruptcyTract_id
		   join #BadCases b
			 on bc.Id = b.BankruptcyCase_id
			 and bpa.Jurisdiction_id = b.Jurisdiction_id
		   left join BankruptcyTaxRecord btr
		     on bpa.Id = btr.BankruptcyPropertyAccount_id
		 where btr.BankruptcyPropertyAccount_id is null    
         ) notax    
    on a.BankruptcyCase_id = notax.BankruptcyCase_id
    and a.Jurisdiction_id = notax.Jurisdiction_id
where a.Document != 'noticeofappearance'
  and a.CreateDate >= '04/05/2012'

-- 5 are due to property accounts not having tax records (see FogBugz case 23342)
-- 0 after inserts

-- Make sure that there are no 

select Id, COUNT(*)
from #MissingStatsDetail
group by Id
having COUNT(*) > 1

-- none

select COUNT(*)
from #MissingStatsDetail

-- Total stats accounted: 659
-- After inserts: 126


insert into #MissingStatsDetail
( Reason, Explained, Id, Event, Document, CreateDate, EventDate, Details,
  ReferenceId, BankruptcyCase_id, CreatedBy_id, Jurisdiction_id )
select 'Unknown' Reason, 'false' Explained, a.Id, a.Event, a.Document, a.CreateDate,
	   a.EventDate, a.Details, a.ReferenceId, a.BankruptcyCase_id, a.CreatedBy_id, a.Jurisdiction_id
from #MissingStats a
  left join #MissingStatsDetail b
    on a.Id = b.Id
where b.Id is null

--  11 unknown need to be investigated.

select *
from #MissingStatsDetail
where Explained = 'false'

-- 137 rows

-- After adding historical stats, 1 bankruptcy case event without a stat record.


select distinct BankruptcyCase_id BankruptcyCaseId, dateadd(m, datediff(m, 0, CreateDate), 0) CalcDate
from #MissingStatsDetail
where Explained = 'true'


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

-- 2,758

select *
from BankruptcyTaxCalculationsDetail

-- 5,740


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


drop table #StatsToBeCreated

select Id BankruptcyCaseEvent_Id
into #StatsToBeCreated
from #MissingStatsDetail
where Explained = 'true'

select *
from #StatsToBeCreated

insert into BankruptcyStatisticProblem
( Id, Description)
values ( 505, 'Historical Statistics for events not claims added on 6/6/2012' )


insert into BankruptcyStatistic
( Id, BaseTax, CaseEventType, CreateDate, DocumentType, Amended,
  EventDate, StatisticType, TotalDue, BankruptcyCase_id, 
  Attorney_id, Operator_id, PropertyAccount_id, Subjurisdiction_id,
  CaseNumber, JurisdictionCode, SubjurisdictionCode, AccountNumber,
  StatisticProblemId )    
select 20000 + row_number() over (order by CreateDate, BankruptcyCase_id, PropertyAccount_id) Id,
BaseTax, CaseEventType, CreateDate, DocumentType, Amended,
  EventDate, StatisticType, TotalDue, BankruptcyCase_id, 
  Attorney_id, Operator_id, PropertyAccount_id, Subjurisdiction_id,
  CaseNumber, JurisdictionCode, SubjurisdictionCode, AccountNumber,
  StatisticProblemId
from ( select distinct
	   IsNull(btc.BaseTaxPerTaxRecords,0) BaseTax, a.Event CaseEventType, a.CreateDate,
	   a.Document DocumentType,
	   case when a.Details = 'Amended' then 1 else null end Amended,
	   null EventDate, 'documentgenerated' StatisticType,
	   IsNull(btc.TotalDuePerTaxRecords, 0) TotalDue, a.BankruptcyCase_id, bc.SigningAttorney_id Attorney_id,
       a.CreatedBy_id Operator_id,
       bpa.id PropertyAccount_id,
       Subjurisdiction_id, bc.CaseNumber, j.JurisdictionCode,
       s.SubjurisdictionCode, bpa.AccountNumber, 505 StatisticProblemId
from #MissingStatsDetail a
  join #StatsToBeCreated stbc
    on a.Id = stbc.BankruptcyCaseEvent_id
  join BankruptcyCase bc
    on a.BankruptcyCase_id = bc.Id
  join BankruptcyTract bt
    on bc.Id = bt.BankruptcyCase_id  
  left join BankruptcyPropertyAccount bpa
    on bt.Id = bpa.BankruptcyTract_id
    and a.Jurisdiction_id = bpa.Jurisdiction_id
  left join BankruptcyTaxCalculations btc
    on a.BankruptcyCase_id = btc.BankruptcyCase_id
    and bpa.Id = btc.PropertyAccount_id
  join Jurisdiction j
    on a.Jurisdiction_id = j.Id
  left join Subjurisdiction s
    on btc.Subjurisdiction_id = s.Id
    ) a
order by CreateDate, BankruptcyCase_id, PropertyAccount_id

-- 2821 inserted

insert into BankruptcyStatisticProblem
( Id, Description)
values ( 506, 'Historical Statistics for events not claims without property accounts added on 6/6/2012' )

insert into BankruptcyStatistic
( Id, BaseTax, CaseEventType, CreateDate, DocumentType, Amended,
  EventDate, StatisticType, TotalDue, BankruptcyCase_id, 
  Attorney_id, Operator_id, PropertyAccount_id, Subjurisdiction_id,
  CaseNumber, JurisdictionCode, SubjurisdictionCode, AccountNumber,
  StatisticProblemId ) 
select 30000 + row_number() over (order by CreateDate, BankruptcyCase_id) Id,
	   BaseTax, CaseEventType, CreateDate, DocumentType, Amended,
	   EventDate, StatisticType, TotalDue, BankruptcyCase_id, 
	   Attorney_id, Operator_id, PropertyAccount_id, Subjurisdiction_id,
	   CaseNumber, JurisdictionCode, SubjurisdictionCode, AccountNumber,
	   StatisticProblemId
from ( select distinct 0 BaseTax, bce.Event CaseEventType, bce.CreateDate,
			  bce.Document DocumentType,
			  case when bce.Details = 'Amended' then 1 else null end Amended,
			  null EventDate, 'documentgenerated' StatisticType,
			  0 TotalDue, bce.BankruptcyCase_id, bc.SigningAttorney_id Attorney_id,
			  bce.CreatedBy_id Operator_id,
			  bpa.id PropertyAccount_id,
			  null Subjurisdiction_id, bc.CaseNumber, j.JurisdictionCode JurisdictionCode,
			  null SubjurisdictionCode, null AccountNumber, 506 StatisticProblemId
	   from BankruptcyCaseEvent bce
	     join Claimant c
	       on bce.ReferenceId = c.Id
	     join #StatsToBeCreated stbc
	       on bce.Id = stbc.BankruptcyCaseEvent_id
	     join Jurisdiction j
	       on c.Jurisdiction_id = j.Id
	     join BankruptcyCase bc
	       on bce.BankruptcyCase_id = bc.Id
	     left join BankruptcyTract bt
	       on bc.Id = bt.BankruptcyCase_id  
	     left join BankruptcyPropertyAccount bpa  
	       on bt.Id = bpa.BankruptcyTract_id
	       and c.Jurisdiction_id = bpa.Jurisdiction_id
	   where bpa.Id is null
	  ) a
order by CreateDate, BankruptcyCase_id

-- 380 rows
  
select a.*, b.*
from ( select bce.*, c.Jurisdiction_id
	   from BankruptcyCaseEvent bce
	     join Claimant c
		   on bce.ReferenceId = c.Id
	   where Event = 'documentcreated'
	     and Document not in ('proofofclaim', 'adminexpenseclaim', 'noticeofbankruptcyfiling')
	 ) a
  full join ( select bs.CaseEventType, bs.DocumentType, bs.CreateDate, bs.EventDate, bs.BankruptcyCase_id, j.Id Jurisdiction_id, COUNT(*) properties
			  from BankruptcyStatistic bs
			    join Jurisdiction j
				  on bs.JurisdictionCode = j.JurisdictionCode
			  where CaseEventType = 'documentcreated'
				and DocumentType not in ('proofofclaim', 'adminexpenseclaim', 'noticeofbankruptcyfiling')
			  group by bs.CaseEventType, bs.DocumentType, bs.CreateDate, bs.EventDate, bs.BankruptcyCase_id, j.Id
			) b 
  on a.Event = b.CaseEventType
  and a.Document = b.DocumentType
  and a.CreateDate = b.CreateDate
  and a.BankruptcyCase_id = b.BankruptcyCase_id
  and a.Jurisdiction_id = b.Jurisdiction_id
where a.Event is null
  or b.CaseEventType is null

-- This returns 142 records yet to be reconciled.


select bs.StatisticProblemId, bsp.Description, COUNT(*)
from BankruptcyStatistic bs
  join BankruptcyStatisticProblem bsp
    on bs.StatisticProblemId = bsp.Id
group by StatisticProblemId, bsp.Description
order by StatisticProblemId