
select Id, DelinquencyDate, CAST(DelinquencyDate as time) DelinquencyTime, Cast(DelinquencyDate as date) DelinquencyDateOnly
from TractTaxRecord
where CAST(delinquencyDate as time) != '00:00:00'

update TractTaxRecord
set DelinquencyDate = Cast(DelinquencyDate as date) 
where CAST(delinquencyDate as time) != '00:00:00'


select Id, DelinquencyDate, CAST(DelinquencyDate as time) DelinquencyTime, Cast(DelinquencyDate as date) DelinquencyDateOnly
from BankruptcyTaxRecord
where CAST(delinquencyDate as time) != '00:00:00'

update BankruptcyTaxRecord
set DelinquencyDate = Cast(DelinquencyDate as date) 
where CAST(delinquencyDate as time) != '00:00:00'
