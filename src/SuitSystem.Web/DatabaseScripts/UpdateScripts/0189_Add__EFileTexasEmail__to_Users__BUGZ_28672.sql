declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='User' and column_name='EFileTexasEmail' )
  
if (@numRows = 0)
begin
  
	alter table [User] add
		EFileTexasEmail [nvarchar](255) null;
end
