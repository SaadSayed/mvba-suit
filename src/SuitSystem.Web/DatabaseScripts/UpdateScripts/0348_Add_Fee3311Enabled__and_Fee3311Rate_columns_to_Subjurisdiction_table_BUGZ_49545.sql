declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Subjurisdiction' and column_name='Fee3311Enabled' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[Subjurisdiction] ADD 
		Fee3311Rate [decimal](19, 5) NOT NULL DEFAULT 0.15 WITH VALUES,
		Fee3311Enabled [bit] NOT NULL DEFAULT 1 WITH VALUES

	exec('update Subjurisdiction
set Fee3311Enabled = 0
from Subjurisdiction s 
join Jurisdiction j on j.Id = s.Jurisdiction_id
join County c on j.County_id = c.id
where c.name = ''milam''')

	exec('update Subjurisdiction set Fee3311Enabled = 1 from Subjurisdiction where ContractShortName=''Rock ISD''')
end