declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='EFileTexasCaseFilingEnvelope' and column_name='MessageId' )
  
if (@numRows = 0)
begin
  
	alter table [EFileTexasCaseFilingEnvelope] add
		MessageId [nvarchar](255) null;
end
