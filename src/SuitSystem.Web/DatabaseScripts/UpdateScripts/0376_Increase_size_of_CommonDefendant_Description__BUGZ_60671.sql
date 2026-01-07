declare @length int

select @length = character_maximum_length
  from information_schema.columns  
 where table_name = 'CommonDefendant' and COLUMN_NAME = 'Description'

-- print @length  

if (@length = 50)
begin
  
	ALTER TABLE CommonDefendant ALTER COLUMN Description VARCHAR (255) NOT NULL;
end