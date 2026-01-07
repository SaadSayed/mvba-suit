

select *
into AccountConversion.dbo.OldBankruptcyCase
from BankruptcyCase


select obc.Id, obc.CaseNumber, obc.DateFiled, convert(varchar(25), bc.CreateDate, 21) CurrentCreateDate, convert(varchar(25), obc.CreateDate, 21) OriginalCreateDate,
       bc.CreatedBy_Id CurrentCreatedBy_Id, obc.CreatedBy_Id OriginalCreatedBy_id,
	   bc.SigningAttorney_id CurrentSigningAttorney_Id, obc.SigningAttorney_id OriginalSigningAttorney_id
from AccountConversion.dbo.OldBankruptcyCase obc
  join BankruptcyCase bc
    on obc.Id = bc.Id
where obc.CreateDate != bc.CreateDate
  or obc.CreatedBy_id != bc.CreatedBy_id
  or obc.SigningAttorney_id != bc.SigningAttorney_id
order by Id
