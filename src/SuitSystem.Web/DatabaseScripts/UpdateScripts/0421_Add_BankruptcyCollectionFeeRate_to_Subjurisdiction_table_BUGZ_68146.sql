declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Subjurisdiction' and column_name='BankruptcyCollectionFeeRate' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table Subjurisdiction add
		[BankruptcyCollectionFeeRate] [decimal](19, 5) NOT NULL default(.15)

	exec('update subjurisdiction set BankruptcyCollectionFeeRate = 0 where PenaltyAndInterestRateName = ''NC''')
end


