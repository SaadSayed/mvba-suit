declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='StateCourt' and column_name='TexFileId' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.StateCourt ADD
		TexFileId nvarchar(50) NULL

	exec('
	update [dbo].[StateCourt]
		set TexFileId = ''gregg:cc-ccl1''
		where Id = (
			select sc.Id 
			from StateCourt sc
			join StateCourtCounty scc on sc.Id = scc.StateCourt_id
			join County c on c.Id = scc.County_id
			where c.Name = ''gregg'' and sc.CourtNumber = ''2''
		)
	')
end