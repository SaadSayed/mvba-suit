
select cast(DelinquencyDate as time) Date, count(*) TractTaxRecords
from TractTaxRecord
WHERE cast(DelinquencyDate as time) > '00:00'
group by cast(DelinquencyDate as time)


UPDATE TractTaxRecord 
SET DelinquencyDate = cast(DelinquencyDate as date) 
WHERE cast(DelinquencyDate as time) > '00:00'


select cast(DelinquencyDate as time) Date, count(*) TractTaxRecords
from TractTaxRecord
WHERE cast(DelinquencyDate as time) > '00:00'
group by cast(DelinquencyDate as time)
