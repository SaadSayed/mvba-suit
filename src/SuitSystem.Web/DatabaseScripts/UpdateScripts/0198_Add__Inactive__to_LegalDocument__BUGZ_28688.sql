declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='LegalDocument' and column_name='Inactive' )
  
if (@numRows = 0)
begin
  
	alter table [LegalDocument] add
		Inactive [bit] not null default 0;
end
