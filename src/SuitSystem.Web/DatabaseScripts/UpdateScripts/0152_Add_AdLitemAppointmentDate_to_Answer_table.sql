declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Answer' and column_name='AdLitemAppointmentDate' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[Answer]
			ADD AdLitemAppointmentDate [datetime]
end