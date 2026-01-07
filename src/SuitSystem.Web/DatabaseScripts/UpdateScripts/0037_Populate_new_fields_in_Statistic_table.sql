

declare @expectedColumnCount int,
		@actualColumnCount int,		
		@expectedRowsWithValues int,
		@actualRowsWithValues int

set @expectedColumnCount = 9

select @actualColumnCount = count(*)
	from Information_SCHEMA.columns
	where ( Table_name='Statistic' and column_name='CaseControlNumber' )
	  or ( Table_name='Statistic' and column_name='JurisdictionCode' )
	  or ( Table_name='Statistic' and column_name='SubjurisdictionCode' )
	  or ( Table_name='Statistic' and column_name='AccountNumber' )
	  or ( Table_name='Statistic' and column_name='DefendantName' )
	  or ( Table_name='Statistic' and column_name='Case_id' )
	  or ( Table_name='Statistic' and column_name='Subjurisdiction_id' )
	  or ( Table_name='Statistic' and column_name='PropertyAccount_id' )
	  or ( Table_name='Statistic' and column_name='Defendant_id' ) 
	  
	  
set @expectedRowsWithValues = 0

select @actualRowsWithValues = count(*)
from Statistic
where CaseControlNumber is not null
  or JurisdictionCode is not null
  or SubjurisdictionCode is not null
  or AccountNumber is not null
  or DefendantName is not null	
  
--print @expectedColumnCount
--print @actualColumnCount
--print @expectedRowsWithValues
--print @actualRowsWithValues

IF ( (@actualColumnCount = @expectedColumnCount)
  and (@actualRowsWithValues = @expectedRowsWithValues) )
begin

	update s
	set s.CaseControlNumber = c.ControlNumber,
		s.JurisdictionCode = j.JurisdictionCode,
		s.SubjurisdictionCode = su.SubjurisdictionCode,
		s.AccountNumber = tpa.AccountNumber,
		s.DefendantName = d.Name
	from Statistic s
	  left join [Case] c
		on s.Case_Id = c.Id
	  left join Subjurisdiction su
		on s.Subjurisdiction_id = su.Id
	  left join Jurisdiction j
		on su.Jurisdiction_id = j.Id
	  left join TractPropertyAccount tpa
		on s.PropertyAccount_id = tpa.Id
	  left join Defendant d
	    on s.Defendant_id = d.Id
    
end
    
