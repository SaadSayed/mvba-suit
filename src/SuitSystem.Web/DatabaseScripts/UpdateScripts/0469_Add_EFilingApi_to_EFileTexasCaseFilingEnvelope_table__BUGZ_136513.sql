declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='EFileTexasCaseFilingEnvelope' and column_name='EFilingApi' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[EFileTexasCaseFilingEnvelope]
			ADD EFilingApi [nvarchar](50) 

	-- historical submissions
	exec('update EfileTExasCaseFilingEnvelope
	      set EFilingApi = ''efiletexas''
		  where FilingEnvelopeId is not null
		  ')

	-- we switched on these 3 counties starting 2024-02-13
	exec('update EfileTExasCaseFilingEnvelope
	      set EFilingApi = ''uslegalpro''
		  where id in (
		    select e.Id
  		    from EFileTexasCaseFilingEnvelope e
		    join [case] c on e.Case_id = c.Id
		    join [county] co on c.FilingCounty_id = co.Id
		    where (co.Name = ''Bell'' or co.Name = ''Cherokee'' or co.Name = ''Midland'')
		    and DateSent >= ''2024-02-13''
		)')

	-- extracted from efile*.json files in efilecache logs
	exec('update EfileTExasCaseFilingEnvelope
	      set EFilingApi = ''uslegalpro''
		  where id in (
			select e.Id
			from EFileTexasDocument d
			join EFileTexasDocumentFiling f on d.EFileTexasDocumentFiling_id = f.Id
			join EFileTexasCaseFilingEnvelope e on f.EFileTexasCaseFilingEnvelope_id = e.Id
			where d.id in (204427263, 204427266, 204427267, 204664530, 204664531, 204664532, 204664533, 204664534, 204890776, 204890778, 204890802, 204890805, 204890809, 204890827, 204890837, 204890839, 204890841, 204890843, 204890845, 204890849)
		  )')
end