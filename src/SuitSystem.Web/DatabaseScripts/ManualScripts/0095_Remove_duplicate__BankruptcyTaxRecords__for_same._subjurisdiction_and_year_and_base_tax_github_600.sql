

select bc.CaseNumber, bt.AccountNumber, Subjurisdiction_id, TaxYear, IsEstimate
from BankruptcyTaxRecord btr
  join BankruptcyPropertyAccount bpa
    on bpa.id = btr.BankruptcyPropertyAccount_id
  join BankruptcyTract bt
    on bt.Id = bpa.BankruptcyTract_id
  join BankruptcyCase bc
    on bc.id = bt.BankruptcyCase_id
group by bc.CaseNumber, bt.AccountNumber, bpa.BankruptcyTract_id, btr.BankruptcyPropertyAccount_id,
         btr.Subjurisdiction_id, btr.TaxYear, btr.BaseTax, IsEstimate
having count(*) > 1
order by TaxYear desc


select btr.*
from BankruptcyTaxRecord btr
  join ( select BankruptcyPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax, IsEstimate, count(*) records
			from BankruptcyTaxRecord 
			group by BankruptcyPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax, IsEstimate
			having count(*) > 1
		) a
    on btr.BankruptcyPropertyAccount_id = a.BankruptcyPropertyAccount_id
	  and btr.Subjurisdiction_id = a.Subjurisdiction_id
	  and btr.TaxYear = a.TaxYear
	  and btr.BaseTax = a.BaseTax
	  and btr.IsEstimate = a.IsEstimate
order by btr.BankruptcyPropertyAccount_id, btr.Subjurisdiction_id, btr.TaxYear, btr.BaseTax, btr.IsEstimate

select BankruptcyPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax, IsEstimate,
        DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax, count(*) records
from BankruptcyTaxRecord 
group by BankruptcyPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax, IsEstimate,
         DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax
having count(*) > 1


select btr.*
from BankruptcyTaxRecord btr
  join ( select BankruptcyPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax, IsEstimate,
                DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax, count(*) records
		 from BankruptcyTaxRecord 
		 group by BankruptcyPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax, IsEstimate,
		          DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax
	     having count(*) > 1
		) a
    on btr.BankruptcyPropertyAccount_id = a.BankruptcyPropertyAccount_id
	  and btr.Subjurisdiction_id = a.Subjurisdiction_id
	  and btr.TaxYear = a.TaxYear
	  and btr.BaseTax = a.BaseTax
	  and btr.IsEstimate = a.IsEstimate
order by btr.BankruptcyPropertyAccount_id, btr.Subjurisdiction_id, btr.TaxYear, btr.BaseTax, btr.IsEstimate


select max(btr.Id), btr.BankruptcyPropertyAccount_id, btr.Subjurisdiction_id,
       btr.TaxYear, btr.BaseTax, btr.IsEstimate, btr.DelinquencyDate,
	   btr.InterestSinkingTax, btr.MaintenanceOperationsTax
from BankruptcyTaxRecord btr
  join ( select BankruptcyPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax, IsEstimate,
                DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax, count(*) records
		 from BankruptcyTaxRecord 
		 group by BankruptcyPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax, IsEstimate,
		          DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax
	     having count(*) > 1
		) a
    on btr.BankruptcyPropertyAccount_id = a.BankruptcyPropertyAccount_id
	  and btr.Subjurisdiction_id = a.Subjurisdiction_id
	  and btr.TaxYear = a.TaxYear
	  and btr.BaseTax = a.BaseTax
	  and btr.IsEstimate = a.IsEstimate
group by btr.BankruptcyPropertyAccount_id, btr.Subjurisdiction_id,
  btr.TaxYear, btr.BaseTax, btr.IsEstimate, btr.DelinquencyDate,
  btr.InterestSinkingTax, btr.MaintenanceOperationsTax


delete btr
from BankruptcyTaxRecord btr
  join ( select max(btr.Id) MaxId, btr.BankruptcyPropertyAccount_id, btr.Subjurisdiction_id,
				   btr.TaxYear, btr.BaseTax, btr.IsEstimate, btr.DelinquencyDate,
				   btr.InterestSinkingTax, btr.MaintenanceOperationsTax
			from BankruptcyTaxRecord btr
			  join ( select BankruptcyPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax, IsEstimate,
							DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax, count(*) records
					 from BankruptcyTaxRecord 
					 group by BankruptcyPropertyAccount_id, Subjurisdiction_id, TaxYear, BaseTax, IsEstimate,
							  DelinquencyDate, InterestSinkingTax, MaintenanceOperationsTax
					 having count(*) > 1
					) a
				on btr.BankruptcyPropertyAccount_id = a.BankruptcyPropertyAccount_id
				  and btr.Subjurisdiction_id = a.Subjurisdiction_id
				  and btr.TaxYear = a.TaxYear
				  and btr.BaseTax = a.BaseTax
				  and btr.IsEstimate = a.IsEstimate
			group by btr.BankruptcyPropertyAccount_id, btr.Subjurisdiction_id,
			  btr.TaxYear, btr.BaseTax, btr.IsEstimate, btr.DelinquencyDate,
			  btr.InterestSinkingTax, btr.MaintenanceOperationsTax
        ) a
on btr.Id = a.MaxId


select bc.CaseNumber, bt.AccountNumber, Subjurisdiction_id, TaxYear, IsEstimate
from BankruptcyTaxRecord btr
  join BankruptcyPropertyAccount bpa
    on bpa.id = btr.BankruptcyPropertyAccount_id
  join BankruptcyTract bt
    on bt.Id = bpa.BankruptcyTract_id
  join BankruptcyCase bc
    on bc.id = bt.BankruptcyCase_id
group by bc.CaseNumber, bt.AccountNumber, bpa.BankruptcyTract_id, btr.BankruptcyPropertyAccount_id,
         btr.Subjurisdiction_id, btr.TaxYear, btr.BaseTax, IsEstimate
having count(*) > 1
order by TaxYear desc
