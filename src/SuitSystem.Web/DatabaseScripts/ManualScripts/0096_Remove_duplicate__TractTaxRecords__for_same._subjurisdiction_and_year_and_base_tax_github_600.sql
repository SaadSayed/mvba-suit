

select c.ControlNumber, t.AccountNumber, ttr.Subjurisdiction_id, ttr.TaxYear
from TractTaxRecord ttr
  join TractPropertyAccount tpa
    on ttr.TractPropertyAccount_id = tpa.id
  join Tract t
    on tpa.Tract_id = t.Id
  join [Case] c
    on t.Case_id = c.id
group by c.ControlNumber, t.AccountNumber, tpa.Tract_id, ttr.TractPropertyAccount_id,
         ttr.Subjurisdiction_id, ttr.TaxYear, ttr.BaseTax
having count(*) > 1
order by ttr.TaxYear desc


select ttr.*
from TractTaxRecord ttr
  join ( select TractPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax,
                CancelIndicator, DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax,
				PaidIndicator, IsMobileHome, count(*) records
			from TractTaxRecord 
			group by TractPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax,
			         CancelIndicator, DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax,
				     PaidIndicator, IsMobileHome
			having count(*) > 1
		) a
    on ttr.TractPropertyAccount_id = a.TractPropertyAccount_id
	  and ttr.Subjurisdiction_id = a.Subjurisdiction_id
	  and ttr.TaxYear = a.TaxYear
	  and ttr.BaseTax = a.BaseTax
	  and ttr.CancelIndicator = a.CancelIndicator
	  and ttr.DelinquencyDate = a.DelinquencyDate
	  and ttr.InterestSinkingTax = a.InterestSinkingTax
	  and ttr.MaintenanceOperationsTax = a.MaintenanceOperationsTax
	  and ttr.PaidIndicator = a.PaidIndicator
	  and ttr.IsMobileHome = a.IsMobileHome
order by ttr.TractPropertyAccount_id, ttr.Subjurisdiction_id, ttr.TaxYear, ttr.BaseTax

select TractPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax
        DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax, count(*) records
from TractTaxRecord 
group by TractPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax,
         DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax
having count(*) > 1


select ttr.*
from TractTaxRecord ttr
  join ( select TractPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax,
                CancelIndicator, DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax,
				PaidIndicator, IsMobileHome, count(*) records
			from TractTaxRecord 
			group by TractPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax,
			         CancelIndicator, DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax,
				     PaidIndicator, IsMobileHome
			having count(*) > 1
		) a
    on ttr.TractPropertyAccount_id = a.TractPropertyAccount_id
	  and ttr.Subjurisdiction_id = a.Subjurisdiction_id
	  and ttr.TaxYear = a.TaxYear
	  and ttr.BaseTax = a.BaseTax
order by ttr.TractPropertyAccount_id, ttr.Subjurisdiction_id, ttr.TaxYear, ttr.BaseTax


select max(ttr.Id), ttr.TractPropertyAccount_id, ttr.Subjurisdiction_id,
       ttr.TaxYear, ttr.BaseTax, ttr.CancelIndicator, ttr.DelinquencyDate,
	   ttr.InterestSinkingTax, ttr.MaintenanceOperationsTax,
	   ttr.PaidIndicator, ttr.IsMobileHome
from TractTaxRecord ttr
  join ( select TractPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax,
                CancelIndicator, DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax,
				PaidIndicator, IsMobileHome, count(*) records
			from TractTaxRecord 
			group by TractPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax,
			         CancelIndicator, DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax,
				     PaidIndicator, IsMobileHome
			having count(*) > 1
		) a
    on ttr.TractPropertyAccount_id = a.TractPropertyAccount_id
	  and ttr.Subjurisdiction_id = a.Subjurisdiction_id
	  and ttr.TaxYear = a.TaxYear
	  and ttr.BaseTax = a.BaseTax
	  and ttr.CancelIndicator = a.CancelIndicator
	  and ttr.DelinquencyDate = a.DelinquencyDate
	  and ttr.InterestSinkingTax = a.InterestSinkingTax
	  and ttr.MaintenanceOperationsTax = a.MaintenanceOperationsTax
	  and ttr.PaidIndicator = a.PaidIndicator
	  and ttr.IsMobileHome = a.IsMobileHome
group by ttr.TractPropertyAccount_id, ttr.Subjurisdiction_id,
  ttr.TaxYear, ttr.BaseTax, ttr.CancelIndicator, ttr.DelinquencyDate,
  ttr.InterestSinkingTax, ttr.MaintenanceOperationsTax,
  ttr.PaidIndicator, ttr.IsMobileHome

-- Repeat the following statement until it returns no rows updated. (Should take 11 runs.)

delete ttr
from TractTaxRecord ttr
  join ( select max(ttr.Id) MaxId, ttr.TractPropertyAccount_id, ttr.Subjurisdiction_id,
				   ttr.TaxYear, ttr.BaseTax, ttr.CancelIndicator, ttr.DelinquencyDate,
				   ttr.InterestSinkingTax, ttr.MaintenanceOperationsTax,
				   ttr.PaidIndicator, ttr.IsMobileHome
			from TractTaxRecord ttr
			  join ( select TractPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax,
							CancelIndicator, DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax,
							PaidIndicator, IsMobileHome, count(*) records
						from TractTaxRecord 
						group by TractPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax,
								 CancelIndicator, DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax,
								 PaidIndicator, IsMobileHome
						having count(*) > 1
					) a
				on ttr.TractPropertyAccount_id = a.TractPropertyAccount_id
				  and ttr.Subjurisdiction_id = a.Subjurisdiction_id
				  and ttr.TaxYear = a.TaxYear
				  and ttr.BaseTax = a.BaseTax
				  and ttr.CancelIndicator = a.CancelIndicator
				  and ttr.DelinquencyDate = a.DelinquencyDate
				  and ttr.InterestSinkingTax = a.InterestSinkingTax
				  and ttr.MaintenanceOperationsTax = a.MaintenanceOperationsTax
				  and ttr.PaidIndicator = a.PaidIndicator
				  and ttr.IsMobileHome = a.IsMobileHome
			group by ttr.TractPropertyAccount_id, ttr.Subjurisdiction_id,
			  ttr.TaxYear, ttr.BaseTax, ttr.CancelIndicator, ttr.DelinquencyDate,
			  ttr.InterestSinkingTax, ttr.MaintenanceOperationsTax,
			  ttr.PaidIndicator, ttr.IsMobileHome
        ) a
on ttr.Id = a.MaxId


select c.ControlNumber, t.AccountNumber, ttr.Subjurisdiction_id, ttr.TaxYear
from TractTaxRecord ttr
  join TractPropertyAccount tpa
    on ttr.TractPropertyAccount_id = tpa.id
  join Tract t
    on tpa.Tract_id = t.Id
  join [Case] c
    on t.Case_id = c.id
group by c.ControlNumber, t.AccountNumber, tpa.Tract_id, ttr.TractPropertyAccount_id,
         ttr.Subjurisdiction_id, ttr.TaxYear, ttr.BaseTax
having count(*) > 1
order by ttr.TaxYear desc
