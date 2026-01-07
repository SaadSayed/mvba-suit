declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='TaxCalcRoundingType' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.Jurisdiction ADD
		TaxCalcRoundingType nvarchar(25) default 'Away from Zero'  Not Null,
		TaxCalcCombinePenaltyAndInterest bit default 0  Not Null,
		TaxCalcRoundMoisFeesSeparately bit default 0  Not Null
end