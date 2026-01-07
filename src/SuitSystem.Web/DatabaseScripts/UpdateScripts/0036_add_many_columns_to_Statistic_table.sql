
declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Statistic' and column_name='CaseControlNumber' )
  or ( Table_name='Statistic' and column_name='JurisdictionCode' )
  or ( Table_name='Statistic' and column_name='SubjurisdictionCode' )
  or ( Table_name='Statistic' and column_name='DefendantName' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
  alter table Statistic add
	CaseControlNumber [nvarchar](255),
	JurisdictionCode [nvarchar](255),
	SubjurisdictionCode [nvarchar](255),
	DefendantName [nvarchar](255),
	AccountNumber [nvarchar](255)

end