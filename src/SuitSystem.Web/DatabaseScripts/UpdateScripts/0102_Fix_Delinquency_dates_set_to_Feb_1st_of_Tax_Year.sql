
update TractTaxRecord
  set DelinquencyDate = DATEADD(day, 1 - 1, DateAdd(month, 2 - 1, DateAdd(year, TaxYear + 1 - 1900, 0)))
where DelinquencyDate  = DATEADD(day, 1 - 1, DateAdd(month, 2 - 1, DateAdd(year, TaxYear - 1900, 0)))  