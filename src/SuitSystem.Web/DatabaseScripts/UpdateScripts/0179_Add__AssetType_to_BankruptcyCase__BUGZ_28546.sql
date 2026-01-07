declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='BankruptcyCase' and column_name='AssetType' )
  
if (@numRows = 0)
begin
  
	alter table BankruptcyCase add
		AssetType [nvarchar](50) NOT NULL DEFAULT 'unknownasset';
end
