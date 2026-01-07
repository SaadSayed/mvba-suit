declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='EFileTexasCaseFilingEnvelopeServiceContact' and column_name='FirstName' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[EFileTexasCaseFilingEnvelopeServiceContact]
			ADD FirstName [nvarchar](50),
			LastName [nvarchar](50),
			Email [nvarchar](255)
end
