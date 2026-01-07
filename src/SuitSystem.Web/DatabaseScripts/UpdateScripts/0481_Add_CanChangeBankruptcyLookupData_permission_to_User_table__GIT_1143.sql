declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='User' and column_name='CanChangeBankruptcyLookupData' )

-- print @numRows  

    if (@numRows = 0)
begin

ALTER TABLE [dbo].[User]
    ADD CanChangeBankruptcyLookupData [bit] NOT NULL
    DEFAULT 0 WITH VALUES

    exec('update [user] set CanChangeBankruptcyLookupData = 1 where loginname = ''jparsons''')
    exec('update [user] set CanChangeLookupData = 0 where loginname = ''jparsons''')
end