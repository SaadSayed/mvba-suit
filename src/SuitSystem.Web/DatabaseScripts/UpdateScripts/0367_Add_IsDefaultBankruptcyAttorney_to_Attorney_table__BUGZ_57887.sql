declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Attorney' and column_name='IsDefaultBankruptcyAttorney' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[Attorney]
			ADD IsDefaultBankruptcyAttorney [bit] NOT NULL
			DEFAULT 0 WITH VALUES

	exec('
	update [dbo].[Attorney]
		set IsDefaultBankruptcyAttorney = 1
		where LoginName in (
				''tleday''
			)
	')

	-- make Tara LeDay default for all but Southern District of Texas
	exec('
		update BankruptcyCase
		set SigningAttorney_id = 105923818
		where Id in
		(
			select bc.Id
			from BankruptcyCase bc
			join BankruptcyCourt c on bc.Court_id = c.Id
			where c.State != ''tx'' or c.District != ''Southern''
		)
	')
end