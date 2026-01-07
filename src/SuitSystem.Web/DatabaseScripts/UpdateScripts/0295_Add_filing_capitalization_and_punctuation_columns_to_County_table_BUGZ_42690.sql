declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='County' and column_name='CapitalizePartyNamesAndAddressesWhenFiling' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table County add
		[CapitalizePartyNamesAndAddressesWhenFiling] [bit] NOT NULL default(0)

	alter table County add
		[RemovePunctuationFromPartyNamesAndAddressesWhenFiling] [bit] NOT NULL default(0)

	exec('update County set CapitalizePartyNamesAndAddressesWhenFiling = 1 where Name = ''bowie''');
	exec('update County set RemovePunctuationFromPartyNamesAndAddressesWhenFiling = 1 where Name = ''bowie''');
end