declare @numRows int

select @numRows = count(*)
from Defendant
where ( ServicePartyType is null )
  
if (@numRows > 0)
begin

	update Defendant
	set ServicePartyType = 'none'
	where ServicePartyType is null
end
