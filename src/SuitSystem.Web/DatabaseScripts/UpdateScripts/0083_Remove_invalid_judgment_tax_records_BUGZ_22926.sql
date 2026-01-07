-- remove judgment tax records where the delinquency date is > than the judgment date

delete jtr
from JudgmentTaxRecord jtr
join TractPropertyAccount tpr on jtr.TractPropertyAccount_id = tpr.id
left join TractTaxRecord ttr on ttr.TractPropertyAccount_id = tpr.id and jtr.TaxYear = ttr.TaxYear and jtr.Subjurisdiction_id = ttr.Subjurisdiction_id
join Tract t on t.Id = tpr.Tract_id
join [Case] c on c.id = t.Case_id
where (c.JudgmentDate < ttr.DelinquencyDate or 
	(ttr.DelinquencyDate is null
	 and CONVERT(DateTime, '2/1/' + cast(jtr.TaxYear+1 as Varchar)) > c.judgmentdate)
	)
