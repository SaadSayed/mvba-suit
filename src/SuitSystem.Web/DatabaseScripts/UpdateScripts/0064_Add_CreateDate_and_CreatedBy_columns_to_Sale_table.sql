
declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Sale' and column_name='CreateDate' )
  
if (@numRows = 0)
begin
  
	alter table Sale add
		CreateDate [datetime] NOT NULL DEFAULT '11/18/2011',
		CreatedBy_id [int] NOT NULL DEFAULT 7027


exec('  Update Sale set CreatedBy_id = Owner_id
  from Sale s, WorkingSet ws where s.Id = ws.ReferenceId');
end
