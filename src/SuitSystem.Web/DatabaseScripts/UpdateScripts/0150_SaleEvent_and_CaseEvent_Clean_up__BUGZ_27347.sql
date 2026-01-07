Delete from SaleEvent where document = 'salerecord';
Delete from SaleEvent where document = 'noticeofsale' and ReferenceId is not null;
Delete from SaleEvent where document = 'bidsheet' and ReferenceId is not null;
Delete from SaleEvent where document = 'bidderacknowledgment' and ReferenceId is not null;
Delete from SaleEvent where document = 'noticeofsalecoverletter' and ReferenceId is null;
Delete from SaleEvent where document = 'orderofsale' and ReferenceId is null;

delete SaleEvent
from SaleEvent 
  join ( select [event], document, ReferenceId, Sale_id, CreatedBy_id, Details, CreateDate, EventDate, min(id) id, count(*) rowscount
		 from SaleEvent 
		 where document != 'none' 
		 group by [event], document, ReferenceId, Sale_id, CreatedBy_id, Details, CreateDate, EventDate
		 having count(*) > 1
		) dupEvents
  on IsNull(SaleEvent.ReferenceId,-1) = IsNull(dupEvents.ReferenceId, -1)
	and SaleEvent.Sale_id = dupEvents.Sale_id
	and SaleEvent.CreatedBy_id = dupEvents.CreatedBy_id
	and IsNull(SaleEvent.Details, 'null') = IsNull(dupEvents.Details, 'null')
	and SaleEvent.CreateDate = dupEvents.CreateDate
	and SaleEvent.EventDate = dupEvents.EventDate
	and SaleEvent.document = dupEvents.document
	and SaleEvent.[Event] = dupEvents.[Event]
where SaleEvent.id != dupEvents.id;

delete CaseEvent
from CaseEvent 
  join ( select [event], document, ReferenceId, Case_id, CreatedBy_id, Details, CreateDate, EventDate, min(id) id, count(*) rowscount
		 from CaseEvent 
		 where document != 'none' 
		 group by [event], document, ReferenceId, Case_id, CreatedBy_id, Details, CreateDate, EventDate
		 having count(*) > 1
		) dupEvents
  on CaseEvent.ReferenceId = dupEvents.ReferenceId
	and CaseEvent.Case_id = dupEvents.Case_id
	and CaseEvent.CreatedBy_id = dupEvents.CreatedBy_id
	and CaseEvent.Details = dupEvents.Details
	and CaseEvent.CreateDate = dupEvents.CreateDate
	and CaseEvent.EventDate = dupEvents.EventDate
	and CaseEvent.document = dupEvents.document
	and CaseEvent.[Event] = dupEvents.[Event]
where CaseEvent.id != dupEvents.id;

delete from saleevent 
where document in ('sheriffsreturn', 'sheriffsdeed') 
  and ReferenceId is NULL 
  and Details is NULL;

delete se
from saleevent se 
  join [case] c 
    on se.details = c.causenumber   
where se.document = 'sheriffsdeed'
  and se.referenceid = c.id;
  

delete se
from saleevent se 
  join [tract] t 
    on se.details = t.accountnumber   
where se.document = 'sheriffsreturn'
  and se.referenceid = t.id;  