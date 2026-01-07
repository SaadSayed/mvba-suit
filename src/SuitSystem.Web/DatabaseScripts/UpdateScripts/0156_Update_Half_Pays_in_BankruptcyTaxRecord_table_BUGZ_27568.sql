update bankruptcyTaxRecord
set delinquencyDate = convert(datetime, '07/01/' + cast((taxYear + 1) as varchar), 101)
where PaidIndicator = 'Half'
  and DelinquencyDate = convert(datetime, '02/01/' + cast((taxYear + 1) as varchar), 101)
