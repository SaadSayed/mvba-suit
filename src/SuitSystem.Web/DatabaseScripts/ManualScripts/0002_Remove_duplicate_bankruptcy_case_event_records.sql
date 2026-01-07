

select COUNT(*)
from BankruptcyCaseEvent

-- 6433 rows

-- Duplicate BankruptcyCaseEvents:

select Event, Document, CreateDate, EventDate, Details, ReferenceId, BankruptcyCase_id, CreatedBy_id
from BankruptcyCaseEvent
group by Event, Document, CreateDate, EventDate, Details, ReferenceId, BankruptcyCase_id, CreatedBy_id
having COUNT(*) > 1

-- 45 Documents Created (all Notice of Bankruptcy Filings), 2 Property Deactivateds, 1 Property Removed, 1 Property Reactivated 

-- Let's look at the Notice of Bankruptcy Filings:

select COUNT(*) events, SUM(statRecs) statRecs
from ( select Event, Document, CreateDate, EventDate, Details, ReferenceId,
			  BankruptcyCase_id, CreatedBy_id, COUNT(*) statRecs
	   from BankruptcyCaseEvent
	   where Event = 'documentcreated'
	   group by Event, Document, CreateDate, EventDate, Details,
				ReferenceId, BankruptcyCase_id, CreatedBy_id
	   having COUNT(*) > 1
     ) a
     
-- 45 events duplicated across 683 entries

-- Check for duplicate Bankruptcy Claims

select bce.Event, bce.Document, bce.CreateDate, bce.EventDate, bce.Details,
	   bce.ReferenceId, bce.CreatedBy_id, bc.BaseTax, bc.BankruptcyPropertyAccount_id,
	   bc.TotalDue, bc.Claimant_id, bc.YearsDue, bc.EstimatedYears, COUNT(*)      
from BankruptcyCaseEvent bce
  join BankruptcyClaim bc
    on bce.Id = bc.BankruptcyCaseEvent_id
group by bce.Event, bce.Document, bce.CreateDate, bce.EventDate, bce.Details,
	   bce.ReferenceId, bce.CreatedBy_id, bc.BaseTax, bc.BankruptcyPropertyAccount_id,
	   bc.TotalDue, bc.Claimant_id, bc.YearsDue, bc.EstimatedYears
having COUNT(*) > 1

-- There should not be any. 

-- No records
-- Good! That means we don't have to worry about deleting duplicate 
-- BankruptcyClaim records.

select min(Id) FirstId, Event, Document, CreateDate, EventDate, Details, ReferenceId, BankruptcyCase_id, CreatedBy_id
from BankruptcyCaseEvent
group by Event, Document, CreateDate, EventDate, Details, ReferenceId, BankruptcyCase_id, CreatedBy_id

-- 5791 distinct BankruptcyCaseEvents

delete bce
from BankruptcyCaseEvent bce
  left join ( select min(Id) FirstId
			  from BankruptcyCaseEvent
			  group by Event, Document, CreateDate, EventDate, Details,
					   ReferenceId, BankruptcyCase_id, CreatedBy_id
			 ) a
    on bce.Id = a.FirstId
where a.FirstId is null 

-- 642 rows  


select COUNT(*)
from BankruptcyCaseEvent

-- should match the 5791 distinct bankruptcy case event records 
-- 5791, yay! 

-- Verify that there are not any duplicated BankruptcyCaseEvents:

select Event, Document, CreateDate, EventDate, Details, ReferenceId, BankruptcyCase_id, CreatedBy_id
from BankruptcyCaseEvent
group by Event, Document, CreateDate, EventDate, Details, ReferenceId, BankruptcyCase_id, CreatedBy_id
having COUNT(*) > 1

-- Should return no records