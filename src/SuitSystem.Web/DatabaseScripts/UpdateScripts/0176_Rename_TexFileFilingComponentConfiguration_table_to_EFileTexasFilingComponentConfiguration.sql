IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='TexFileFilingComponentConfiguration'
)
begin

	exec sp_rename 'TexFileFilingComponentConfiguration', 'EFileTexasFilingComponentConfiguration'

end


IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='EFileTexasFilingComponentConfiguration' and column_name='TexFileFilingCodeConfiguration_id'
)
begin
	EXEC sp_rename 'dbo.EFileTexasFilingComponentConfiguration.TexFileFilingCodeConfiguration_id', 'EFileTexasFilingCodeConfiguration_id', 'COLUMN' 
end
