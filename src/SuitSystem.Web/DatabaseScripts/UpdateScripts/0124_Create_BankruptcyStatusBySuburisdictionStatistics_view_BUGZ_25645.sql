
if not exists ( select 1 from INFORMATION_SCHEMA.VIEWS where TABLE_NAME = 'vw_BankruptcyStatusBySubjurisdictionStatistics')
begin

exec ('
create view dbo.vw_BankruptcyStatusBySubjurisdictionStatistics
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
		details.Jurisdiction_Id,
		details.Subjurisdiction_Id
from BankruptcyCaseEvent bce
join (
	   select bc.Id as BankruptcyCase_Id,
			  bc.CaseNumber,
			  bc.Status,
			  bpa.Id as PropertyAccount_Id,
			  bpa.AccountNumber,
			  bpa.Jurisdiction_id,
			  IsNull(baseTaxes.BaseTax,0) as BaseTax,
			  IsNull(totalDues.TotalDue,0) as TotalDue,
			  IsNull(baseTaxes.Subjurisdiction_id,totalDues.Subjurisdiction_id) as Subjurisdiction_Id
	   from BankruptcyCase bc
  	     join BankruptcyTract bt
  	       on bc.Id = bt.BankruptcyCase_id
	     join BankruptcyPropertyAccount bpa
	       on bpa.BankruptcyTract_id = bt.Id
	     left join (
					 select bpa.Id as BankruptcyPropertyAccount_Id,
		  				    btr.Subjurisdiction_id,
					        SUM( case when j.BaseTaxType = ''maint/interest''
						              then IsNull(btr.MaintenanceOperationsTax, 0) + IsNull(btr.InterestSinkingTax, 0)
						              else IsNull(btr.BaseTax,0) end) BaseTax
		             from BankruptcyPropertyAccount bpa
		               join Jurisdiction j
						 on bpa.Jurisdiction_id = j.Id
					   join BankruptcyTaxRecord btr
						 on bpa.Id = btr.BankruptcyPropertyAccount_id
					 group by bpa.Id, btr.Subjurisdiction_id
				  ) baseTaxes
			on baseTaxes.BankruptcyPropertyAccount_Id = bpa.id
		left join (
					select bpa.Id as BankruptcyPropertyAccount_Id,
						   bctr.Subjurisdiction_id,
							SUM(IsNull(bctr.TotalDue,0)) TotalDue
					from BankruptcyPropertyAccount bpa
						join BankruptcyClaimTaxRecord bctr
						on bpa.Id = bctr.BankruptcyPropertyAccount_id
					group by bpa.Id,  bctr.Subjurisdiction_id
				  ) totalDues
		  on totalDues.BankruptcyPropertyAccount_Id = bpa.id
		where bt.Inactive = 0 
		and (basetaxes.Subjurisdiction_id is not null or totaldues.Subjurisdiction_id is not null)
		and (basetaxes.Subjurisdiction_id is null or totaldues.Subjurisdiction_id is null or 
		     basetaxes.Subjurisdiction_id = totaldues.Subjurisdiction_id)
	) details
  on bce.BankruptcyCase_id = details.BankruptcyCase_Id
where bce.Event = ''statuschanged''
')

end
