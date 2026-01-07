-- these appear to have been created by a race condition due to a double-click

IF exists (
	select * 
	from BankruptcyCase
	where id = 21079114 and CaseNumber = '05-15596'
)
begin

	delete from BankruptcyCaseEvent where BankruptcyCase_id = 21079114
	delete from Participant where BankruptcyCase_id = 21079114
	delete from BankruptcyAttorney where BankruptcyCase_id = 21079114
	delete from BankruptcyCase where ID = 21079114

end

IF exists (
	select * 
	from BankruptcyCase
	where id = 19618651 and CaseNumber = '11-40591'
)
begin

	delete from BankruptcyCaseEvent where BankruptcyCase_id = 19618651
	delete from Participant where BankruptcyCase_id = 19618651
	delete from BankruptcyAttorney where BankruptcyCase_id = 19618651
	delete from BankruptcyCase where ID = 19618651

end
