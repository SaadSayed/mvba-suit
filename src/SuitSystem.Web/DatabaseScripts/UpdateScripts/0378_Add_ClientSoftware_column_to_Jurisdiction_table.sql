declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='ClientSoftware' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.Jurisdiction ADD
		ClientSoftware nvarchar(50) NULL
	exec('update Jurisdiction 
	      set ClientSoftware = ''trueautomation''
		  where [Key] in (
		  ''L007C2'',
		  ''L014'',
		  ''L021'',
		  ''L022'',
		  ''L025AD'',
		  ''L027AD'',
		  ''L029AD'',
		  ''L037AD'',
		  ''L046'',
		  ''L050'',
		  ''L109'',
		  ''L109AD'',
		  ''L133S1'',
		  ''L166'',
		  ''L176'',
		  ''L176S1'',
		  ''L193'',
		  ''L193S1'',
		  ''L193S2'',
		  ''L209AD'',
		  ''L221AD'',
		  ''L233S1''
		  ) ')	
	exec('update Jurisdiction 
	      set ClientSoftware = ''gds''
		  where [Key] in (
		  ''L047'',
		  ''L072'',
		  ''L092S1'',
		  ''L092S2''
		  ) ')
	exec('update Jurisdiction 
	      set ClientSoftware = ''swdata''
		  where [Key] in (
		  ''L030'',
		  ''L077AD'',
		  ''L102'',
		  ''L102AD'',
		  ''L165AD'',
		  ''L195AD'',
		  ''L200'',
		  ''L215''
		  ) ')
end