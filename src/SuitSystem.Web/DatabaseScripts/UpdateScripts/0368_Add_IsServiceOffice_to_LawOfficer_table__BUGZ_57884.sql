declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='LawOfficer' and column_name='IsServiceOfficer' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[LawOfficer]
			ADD IsServiceOfficer [bit] NOT NULL
			DEFAULT 1 WITH VALUES
end