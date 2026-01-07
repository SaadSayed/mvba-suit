
IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='BankruptcyAttorney' and column_name='ParticipantTypeIsUncertain'
)
begin
	ALTER TABLE dbo.BankruptcyAttorney ADD
		ParticipantTypeIsUncertain bit NULL
end		
