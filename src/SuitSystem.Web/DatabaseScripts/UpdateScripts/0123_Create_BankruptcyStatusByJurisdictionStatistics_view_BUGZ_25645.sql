
if not exists ( select 1 from INFORMATION_SCHEMA.VIEWS where TABLE_NAME = 'vw_BankruptcyStatusByJurisdictionStatistics')
begin

exec ('
create view dbo.vw_BankruptcyStatusByJurisdictionStatistics
as
select  bce.Event as EventType, 
		bce.CreateDate, 
		bce.EventDate, 
		bce.Details, 
		bce.BankruptcyCase_id,
		details.CaseNumber,
		details.Status,
		details.AccountNumber, 
		details.BaseTax,
		details.TotalDue,
		details.Jurisdiction_Id        
from BankruptcyCaseEvent bce
join (
	   select bc.Id as BankruptcyCase_Id,
			  bc.CaseNumber,
			  bc.Status,
			  bpa.Id as PropertyAccount_Id,
			  bpa.AccountNumber,
			  bpa.Jurisdiction_id,
			  IsNull(baseTaxes.BaseTax,0) as BaseTax,
			  IsNull(totalDues.TotalDue,0) as TotalDue
	   from BankruptcyCase bc
  	     join BankruptcyTract bt
  	       on bc.Id = bt.BankruptcyCase_id
	     join BankruptcyPropertyAccount bpa
	       on bpa.BankruptcyTract_id = bt.Id
	     left join (
					 select btr.BankruptcyPropertyAccount_Id,
							SUM( case when j.BaseTaxType = ''maint/interest''
						              then IsNull(btr.MaintenanceOperationsTax, 0) + IsNull(btr.InterestSinkingTax, 0)
						              else IsNull(btr.BaseTax,0) end) BaseTax
		             from BankruptcyTaxRecord btr
		               join BankruptcyPropertyAccount bpa
		                 on btr.BankruptcyPropertyAccount_id = bpa.Id
		               join Jurisdiction j
						 on bpa.Jurisdiction_id = j.Id					 
					 group by btr.BankruptcyPropertyAccount_Id
				  ) baseTaxes
			on baseTaxes.BankruptcyPropertyAccount_Id = bpa.id
		left join (
					select bctr.BankruptcyPropertyAccount_id,
   						   SUM(IsNull(bctr.TotalDue,0)) TotalDue
					from BankruptcyClaimTaxRecord bctr
					group by bctr.BankruptcyPropertyAccount_id
				  ) totalDues
		  on totalDues.BankruptcyPropertyAccount_Id = bpa.id
		where bt.Inactive = 0
	) details
  on bce.BankruptcyCase_id = details.BankruptcyCase_Id
where bce.Event = ''statuschanged''
')

end