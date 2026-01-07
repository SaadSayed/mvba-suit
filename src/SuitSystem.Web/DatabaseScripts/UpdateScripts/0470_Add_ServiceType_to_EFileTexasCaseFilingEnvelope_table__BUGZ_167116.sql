declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='EFileTexasCaseFilingEnvelope' and column_name='ServiceType' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[EFileTexasCaseFilingEnvelope]
			ADD ServiceType [nvarchar](50) 

	-- historical submissions
	exec('update EfileTExasCaseFilingEnvelope
	      set ServiceType = ''efile-and-serve''
		  ')

end