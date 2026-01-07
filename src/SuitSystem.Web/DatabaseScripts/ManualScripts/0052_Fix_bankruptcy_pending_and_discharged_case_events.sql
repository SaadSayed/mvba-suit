-- FogBugz case 61679
-- Reverting Bankruptcy Pending to Bankruptcy Filed or Bankruptcy Reinstated
-- Reverting Bankruptcy Discharged to Debtor Discharged

select *
from BankruptcyCaseEvent
where Event = 'statuschanged'
  and Details in ('Bankruptcy Pending', 'Bankruptcy Discharged')
order by CreateDate

-- If the bankruptcy file date is different than the event's event date, then change 
-- the details from Bankruptcy Pending to Bankruptcy Reinstated

select bc.CaseNumber, bce.CreateDate, bc.DateFiled, bce.EventDate, bce.Event, bce.Document, bce.Details
from BankruptcyCaseEvent bce
  join BankruptcyCase bc 
    on bce.BankruptcyCase_id = bc.Id
where bce.Event = 'statuschanged'
  and Details = 'Bankruptcy Pending'
  and bc.DateFiled != bce.EventDate

-- 16 pending -> reinstated

-- If the bankruptcy file date is the same as the event's event date, then change 
-- the details from Bankruptcy Pending to Bankruptcy Filed

select bc.CaseNumber, bce.CreateDate, bc.DateFiled, bce.EventDate, bce.Event, bce.Document, bce.Details
from BankruptcyCaseEvent bce
  join BankruptcyCase bc 
    on bce.BankruptcyCase_id = bc.Id
where Details = 'Bankruptcy Pending'
  and bce.Event = 'statuschanged'
  and bc.DateFiled = bce.EventDate

-- 193 pending -> filed

update bce
set bce.Details = 'Bankruptcy Reinstated'
from BankruptcyCaseEvent bce
join BankruptcyCase bc 
  on bce.BankruptcyCase_id = bc.Id
where bce.Event = 'statuschanged'
  and bce.Details = 'Bankruptcy Pending'
  and bc.DateFiled != bce.EventDate

-- Should be 16 events (matching query above)


update bce
set Details = 'Bankruptcy Filed'
from BankruptcyCaseEvent bce
  join BankruptcyCase bc 
	on bce.BankruptcyCase_id = bc.Id
where bce.Event = 'statuschanged'
  and bce.Details = 'Bankruptcy Pending'
  and bc.DateFiled = bce.EventDate

-- Should be 193 events (matching query above)


select bc.CaseNumber, bce.CreateDate, bc.DateFiled, bce.EventDate, bce.Event, bce.Document, bce.Details
from BankruptcyCaseEvent bce
  join BankruptcyCase bc 
    on bce.BankruptcyCase_id = bc.Id
where bce.Event = 'statuschanged'
  and bce.Details = 'Bankruptcy Pending'

-- none as expected

select *
from BankruptcyCaseEvent bce
where bce.Event = 'statuschanged'
  and bce.Details = 'Bankruptcy Reinstated'
  and bce.CreateDate >= '10/13/2018'
order by bce.CreateDate desc

-- 16 as expected

select *
from BankruptcyCaseEvent bce
where bce.Event = 'statuschanged'
  and bce.Details = 'Bankruptcy Filed'
  and bce.CreateDate >= '10/13/2018'
order by bce.CreateDate desc

-- 193 as expected


-- Change all Bankruptcy Discharged events to Debtor Discharged

select *
from BankruptcyCaseEvent
where Event = 'statuschanged'
  and Details = 'Bankruptcy Discharged'
order by CreateDate

-- 96 bankruptcy discharged -> debtor discharged

update BankruptcyCaseEvent
set Details = 'Debtor Discharged'
where Event = 'statuschanged'
  and Details = 'Bankruptcy Discharged'

-- Should update 96 events (matching query above)


select *
from BankruptcyCaseEvent bce
where bce.Event = 'statuschanged'
  and bce.Details = 'Debtor Discharged'
  and bce.CreateDate >= '10/13/2018'
order by bce.CreateDate desc



-- Confirm that there are no longer any Bankruptcy Pending or Bankruptcy Discharged events

select *
from BankruptcyCaseEvent
where Event = 'statuschanged'
  and Details in ('Bankruptcy Pending', 'Bankruptcy Discharged')
order by CreateDate


select *
from BankruptcyCaseEvent
where Event = 'statuschanged'
  and Details in ('Bankruptcy Filed', 'Bankruptcy Reinstated', 'Debtor Discharged')
  and CreateDate >= '10/13/2018'
order by CreateDate

-- 305 = 16 reinstated + 193 filed + 96 debtor discharged
