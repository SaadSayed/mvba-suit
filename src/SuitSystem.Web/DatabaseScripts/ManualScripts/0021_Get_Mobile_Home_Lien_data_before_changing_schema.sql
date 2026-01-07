
select c.ControlNumber, t.AccountNumber, t.MobileHomeLien, t.RecordedLienYears
from Tract t
  join [Case] c 
    on t.Case_id = c.Id
where IsNull(t.MobileHomeLien, 0) != 0
  or t.RecordedLienYears is not null