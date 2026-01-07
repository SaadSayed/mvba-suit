declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Tract' and column_name='MobileHomeLien' )
  
if (@numRows = 0)
begin
  
	alter table [Tract] add
		MobileHomeLien [bit] default 0,
		RecordedLienYears [nvarchar](255) null;
end
