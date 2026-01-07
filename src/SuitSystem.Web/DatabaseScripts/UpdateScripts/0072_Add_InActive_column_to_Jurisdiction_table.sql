declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='Inactive' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table Jurisdiction add
		[Inactive] [bit]  DEFAULT 0

	exec('update Jurisdiction set Inactive = 0')

	exec('update Jurisdiction set Inactive = 1 where EnterpriseId In (12, 301, 253, 293,
300,
324,
327,
306,
10,
290,
291,
389,
295,
537,
959,
979)')
end