
declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Judgment' and column_name='CreateDate' )
  
if (@numRows = 0)
begin
  
	alter table Judgment add
		CreateDate [datetime] NOT NULL DEFAULT '12/13/2012',
		CreatedBy_id [int] NOT NULL DEFAULT 7027


exec('  Update Judgment set CreatedBy_id = Owner_id
  from Judgment s, WorkingSet ws where s.Id = ws.ReferenceId');
end
