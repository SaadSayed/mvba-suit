declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Participant' and column_name='CustomParticipantType' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[Participant]
			ADD CustomParticipantType nvarchar(255) NULL

	update Participant
	set ParticipantType = 'U.S. Trustee' where ParticipantType = 'U. S. Trustee'

	exec('update Participant 
	set CustomParticipantType = ParticipantType 
	where ParticipantType != ''Debtor'' and ParticipantType != ''debtor'' 
	and ParticipantType != ''Trustee'' and ParticipantType != ''trustee'' 
	and ParticipantType != ''U.S. Trustee'' and ParticipantType != ''ustrustee''
	and ParticipantType != ''Claims Agent''
	')
	
	exec('update Participant 
	set ParticipantType = ''custom''
	where CustomParticipantType is not null
	')
end