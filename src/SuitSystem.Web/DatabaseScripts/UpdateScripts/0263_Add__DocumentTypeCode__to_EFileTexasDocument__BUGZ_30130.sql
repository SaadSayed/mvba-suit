declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='EFileTexasDocument' and column_name='DocumentTypeCode' )
  
if (@numRows = 0)
begin
  
	alter table [EFileTexasDocument] add
		DocumentTypeCode [nvarchar](50) NULL ;
end