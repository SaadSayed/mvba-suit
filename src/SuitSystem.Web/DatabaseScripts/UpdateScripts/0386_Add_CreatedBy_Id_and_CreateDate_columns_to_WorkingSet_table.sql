declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='WorkingSet' and column_name='CreatedBy_Id' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].WorkingSet
			ADD [CreatedBy_Id] [int] NULL

	ALTER TABLE [dbo].WorkingSet
			ADD [SharedBy_Id] [int] NULL

	ALTER TABLE [dbo].WorkingSet
			ADD [CreateDate] [datetime] NULL

	ALTER TABLE [dbo].WorkingSet
			ADD [SharedDate] [datetime] NULL

	ALTER TABLE [dbo].WorkingSet
			ADD [Comment] nvarchar(1000) NULL

exec('update WorkingSet set CreatedBy_Id = Owner_Id');
exec('update WorkingSet set CreateDate = cast(GETDATE() as date)');
end