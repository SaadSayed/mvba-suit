declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='EFileTexasCaseFilingEnvelope' and column_name='SigningAttorney_id' )
  
-- print @numRows  

if (@numRows = 0)
begin  
	ALTER TABLE dbo.[EFileTexasCaseFilingEnvelope] ADD SigningAttorney_id int NULL;
	exec('update e
			set e.SigningAttorney_id = fc.SigningAttorney_id				
			from ( select c.Id Case_id, c.SigningAttorney_id
					from [Case] c
				  ) fc
			 join EFileTexasCaseFilingEnvelope e
		       on e.Case_Id = fc.Case_id')  
end
