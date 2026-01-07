declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='PhoneNumber' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table Jurisdiction add
		[PhoneNumber] [nvarchar](255) NULL,
		[PhoneExtension] [nvarchar](255) NULL
end