
-- Bankruptcy Statistics rolled up by Jurisdiction

select StatisticType, CaseEventType, DocumentType, Amended, CreateDate, EventDate,
       BankruptcyCase_id, CaseNumber, Attorney_id, Operator_id,
       PropertyAccount_id, AccountNumber, 
       JurisdictionCode, StatisticProblemId,
       SUM(BaseTax) BaseTax, SUM(TotalDue) TotalDue
from BankruptcyStatistic
group by StatisticType, CaseEventType, DocumentType, Amended, CreateDate, EventDate,
       BankruptcyCase_id, CaseNumber, Attorney_id, Operator_id,
       PropertyAccount_id, AccountNumber, 
       JurisdictionCode, StatisticProblemId

-- 1419 rows
-- 4287 rows after adding historical stats
       
-- Bankruptcy Case Events including BankruptcyClaims where applicable:

select bce.Event, bce.Document, bce.CreateDate, bce.EventDate, bce.Details,
	   bce.ReferenceId, bce.CreatedBy_id, bc.BaseTax, bc.BankruptcyPropertyAccount_id,
	   bc.TotalDue, bc.Claimant_id, bc.YearsDue, bc.EstimatedYears
from BankruptcyCaseEvent bce
  left join BankruptcyClaim bc
    on bce.Id = bc.BankruptcyCaseEvent_id
where Event = 'documentcreated'
order by CreateDate, BankruptcyPropertyAccount_id

-- 1992 rows
-- 2379 rows as of 5/14/2012

-- Compare proof of claim and administrative expense records
-- between BankruptcyStatistic and BankruptcyCaseEvents.

select *
from ( select StatisticType, CaseEventType, DocumentType, Amended, CreateDate, EventDate,
			  BankruptcyCase_id, CaseNumber, Attorney_id, Operator_id,
		      PropertyAccount_id, AccountNumber, 
			  JurisdictionCode, StatisticProblemId,
			  Case StatisticProblemId when 1 then min(BaseTax) else SUM(BaseTax) end BaseTax,
			  Case StatisticProblemId when 1 then min(TotalDue) else SUM(TotalDue) end TotalDue
	   from BankruptcyStatistic
	   where DocumentType in ('proofofclaim', 'adminexpenseclaim')
	   group by StatisticType, CaseEventType, DocumentType, Amended, CreateDate, EventDate,
				BankruptcyCase_id, CaseNumber, Attorney_id, Operator_id,
				PropertyAccount_id, AccountNumber, 
				JurisdictionCode, StatisticProblemId
	   ) stat
  full join ( select bce.Event, bce.Document, bce.CreateDate, bce.EventDate, bce.Details,
					 bce.BankruptcyCase_id, bce.ReferenceId, bc.Claimant_id, bce.CreatedBy_id,
					 bc.BankruptcyPropertyAccount_id,
					 bc.BaseTax, bc.TotalDue, bc.YearsDue, bc.EstimatedYears
			  from BankruptcyCaseEvent bce
				left join BankruptcyClaim bc
					on bce.Id = bc.BankruptcyCaseEvent_id
			  where Event = 'documentcreated'
			    and Document in ('proofofclaim', 'adminexpenseclaim')
			) evt
    on stat.BankruptcyCase_id = evt.BankruptcyCase_id
    and stat.CaseEventType = evt.Event
    and stat.DocumentType = evt.Document
    and stat.PropertyAccount_id = evt.BankruptcyPropertyAccount_id
	and stat.CreateDate = evt.CreateDate
order by IsNull(stat.CreateDate, evt.CreateDate)

-- 1,321 rows in full join between BankruptcyStatistics and BankruptcyCaseEvents (w/ Claims)
-- 1,540 rows in full join between BankruptcyStatistics and BankruptcyCaseEvents (w/ Claims) as of 5/14/2012


-- BankruptcyStatistic records that do not have matching BankruptcyCaseEvent records.

select stat.*
from ( select StatisticType, CaseEventType, DocumentType, Amended, CreateDate, EventDate,
			  BankruptcyCase_id, CaseNumber, Attorney_id, Operator_id,
		      PropertyAccount_id, AccountNumber, 
			  JurisdictionCode, StatisticProblemId,
			  Case StatisticProblemId when 1 then min(BaseTax) else SUM(BaseTax) end BaseTax,
			  Case StatisticProblemId when 1 then min(TotalDue) else SUM(TotalDue) end TotalDue
	   from BankruptcyStatistic
	   where DocumentType in ('proofofclaim', 'adminexpenseclaim')
	   group by StatisticType, CaseEventType, DocumentType, Amended, CreateDate, EventDate,
				BankruptcyCase_id, CaseNumber, Attorney_id, Operator_id,
				PropertyAccount_id, AccountNumber, 
				JurisdictionCode, StatisticProblemId
	   ) stat
  full join ( select bce.Event, bce.Document, bce.CreateDate, bce.EventDate, bce.Details,
					 bce.BankruptcyCase_id, bce.ReferenceId, bc.Claimant_id, bce.CreatedBy_id,
					 bc.BankruptcyPropertyAccount_id,
					 bc.BaseTax, bc.TotalDue, bc.YearsDue, bc.EstimatedYears
			  from BankruptcyCaseEvent bce
				left join BankruptcyClaim bc
					on bce.Id = bc.BankruptcyCaseEvent_id
			  where Event = 'documentcreated'
			    and Document in ('proofofclaim', 'adminexpenseclaim')
			) evt
    on stat.BankruptcyCase_id = evt.BankruptcyCase_id
    and stat.CaseEventType = evt.Event
    and stat.DocumentType = evt.Document
    and stat.PropertyAccount_id = evt.BankruptcyPropertyAccount_id
	and stat.CreateDate = evt.CreateDate
where evt.BankruptcyCase_id is null	
order by stat.CreateDate

-- 3 stat records (suspect these are Problem 2 stats)
-- Still 3 stat records as of 5/14/2012

-- Problem 2: Statistics are being generated for accounts in a proof of claim
--			  and administrative expense claim even if the tax years make the
--			  accounts not part of the claim. (See FogBugz case 22927.)

select evt.*
from ( select StatisticType, CaseEventType, DocumentType, Amended, CreateDate, EventDate,
			  BankruptcyCase_id, CaseNumber, Attorney_id, Operator_id,
		      PropertyAccount_id, AccountNumber, 
			  JurisdictionCode, StatisticProblemId,
			  Case StatisticProblemId when 1 then min(BaseTax) else SUM(BaseTax) end BaseTax,
			  Case StatisticProblemId when 1 then min(TotalDue) else SUM(TotalDue) end TotalDue
	   from BankruptcyStatistic
	   where DocumentType in ('proofofclaim', 'adminexpenseclaim')
	   group by StatisticType, CaseEventType, DocumentType, Amended, CreateDate, EventDate,
				BankruptcyCase_id, CaseNumber, Attorney_id, Operator_id,
				PropertyAccount_id, AccountNumber, 
				JurisdictionCode, StatisticProblemId
	   ) stat
  full join ( select bce.Event, bce.Document, bce.CreateDate, bce.EventDate, bce.Details,
					 bce.BankruptcyCase_id, bce.ReferenceId, bc.Claimant_id, bce.CreatedBy_id,
					 bc.BankruptcyPropertyAccount_id,
					 bc.BaseTax, bc.TotalDue, bc.YearsDue, bc.EstimatedYears
			  from BankruptcyCaseEvent bce
				left join BankruptcyClaim bc
					on bce.Id = bc.BankruptcyCaseEvent_id
			  where Event = 'documentcreated'
			    and Document in ('proofofclaim', 'adminexpenseclaim')
			) evt
    on stat.BankruptcyCase_id = evt.BankruptcyCase_id
    and stat.CaseEventType = evt.Event
    and stat.DocumentType = evt.Document
    and stat.PropertyAccount_id = evt.BankruptcyPropertyAccount_id
	and stat.CreateDate = evt.CreateDate
where stat.BankruptcyCase_id is null	
order by evt.CreateDate desc

-- 218 rows (events from before releasing stats)
--   2 rows after adding historical stats

select MIN(CreateDate)
from BankruptcyStatistic


select *
from ( select StatisticType, CaseEventType, DocumentType, Amended, CreateDate, EventDate,
			  BankruptcyCase_id, CaseNumber, Attorney_id, Operator_id,
		      PropertyAccount_id, AccountNumber, 
			  JurisdictionCode, StatisticProblemId,
			  Case StatisticProblemId when 1 then min(BaseTax) else SUM(BaseTax) end BaseTax,
			  Case StatisticProblemId when 1 then min(TotalDue) else SUM(TotalDue) end TotalDue
	   from BankruptcyStatistic
	   where DocumentType in ('proofofclaim', 'adminexpenseclaim')
	   group by StatisticType, CaseEventType, DocumentType, Amended, CreateDate, EventDate,
				BankruptcyCase_id, CaseNumber, Attorney_id, Operator_id,
				PropertyAccount_id, AccountNumber, 
				JurisdictionCode, StatisticProblemId
	   ) stat
  join ( select bce.Event, bce.Document, bce.CreateDate, bce.EventDate, bce.Details,
  				bce.BankruptcyCase_id, bce.ReferenceId, bc.Claimant_id, bce.CreatedBy_id,
				bc.BankruptcyPropertyAccount_id,
				bc.BaseTax, bc.TotalDue, bc.YearsDue, bc.EstimatedYears
		 from BankruptcyCaseEvent bce
		   left join BankruptcyClaim bc
		     on bce.Id = bc.BankruptcyCaseEvent_id
		 where Event = 'documentcreated'
		   and Document in ('proofofclaim', 'adminexpenseclaim')
		) evt
    on stat.BankruptcyCase_id = evt.BankruptcyCase_id
    and stat.CaseEventType = evt.Event
    and stat.DocumentType = evt.Document
    and stat.PropertyAccount_id = evt.BankruptcyPropertyAccount_id
	and stat.CreateDate = evt.CreateDate
	
-- 1100 match up

--   218 rows (events from before releasing stats)
-- 1,100 match up
--     3 stat records (suspect these are Problem 5 stats)
-- 1,321 total

-- 1,321 rows in full join between BankruptcyStatistics and BankruptcyCaseEvents (w/ Claims) 


-- After adding historical stats and cleaning up known issues:

-- 1535 match up

--     3 rows (events from before releasing stats)
-- 1,535 match up
--     2 stat records (suspect these are Problem 5 stats)
-- 1,540 total

-- 1,540 rows in full join between BankruptcyStatistics and BankruptcyCaseEvents (w/ Claims) 

select stat.BankruptcyCase_id, stat.CaseEventType,
	   stat.DocumentType, stat.PropertyAccount_id,
	   stat.CreateDate, stat.StatisticProblemId,
	   stat.BaseTax, evt.BaseTax, stat.TotalDue, evt.TotalDue
from ( select StatisticType, CaseEventType, DocumentType, Amended, CreateDate, EventDate,
			  BankruptcyCase_id, CaseNumber, Attorney_id, Operator_id,
		      PropertyAccount_id, AccountNumber, 
			  JurisdictionCode, StatisticProblemId,
			  Case StatisticProblemId when 1 then min(BaseTax) else SUM(BaseTax) end BaseTax,
			  Case StatisticProblemId when 1 then min(TotalDue) else SUM(TotalDue) end TotalDue
	   from BankruptcyStatistic
	   where DocumentType in ('proofofclaim', 'adminexpenseclaim')
	   group by StatisticType, CaseEventType, DocumentType, Amended, CreateDate, EventDate,
				BankruptcyCase_id, CaseNumber, Attorney_id, Operator_id,
				PropertyAccount_id, AccountNumber, 
				JurisdictionCode, StatisticProblemId
	   ) stat
  join ( select bce.Event, bce.Document, bce.CreateDate, bce.EventDate, bce.Details,
  				bce.BankruptcyCase_id, bce.ReferenceId, bc.Claimant_id, bce.CreatedBy_id,
				bc.BankruptcyPropertyAccount_id,
				bc.BaseTax, bc.TotalDue, bc.YearsDue, bc.EstimatedYears
		 from BankruptcyCaseEvent bce
		   left join BankruptcyClaim bc
		     on bce.Id = bc.BankruptcyCaseEvent_id
		 where Event = 'documentcreated'
		   and Document in ('proofofclaim', 'adminexpenseclaim')
		) evt
    on stat.BankruptcyCase_id = evt.BankruptcyCase_id
    and stat.CaseEventType = evt.Event
    and stat.DocumentType = evt.Document
    and stat.PropertyAccount_id = evt.BankruptcyPropertyAccount_id
	and stat.CreateDate = evt.CreateDate
where ( stat.BaseTax != evt.BaseTax
     or stat.TotalDue != evt.TotalDue
      )
  --and IsNull(stat.StatisticProblemId, 0) in (1, 101)      
  --and IsNull(stat.StatisticProblemId, 0) not in (1, 101)
  
-- 6 don't match up after fixing BankruptcyStatistic problems 1 and 2
--  (vs 622 after removing duplicates (vs 894 before fixing anything))

-- After adding historical stats, 6 still don't match up - 5/15/2012.