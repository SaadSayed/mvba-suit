declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Batch' and column_name='Owner_id' )
  
if (@numRows = 0)
begin
  
	ALTER TABLE dbo.[Batch] ADD
		Owner_id int NULL
	exec('update Batch set Owner_id = CreatedByUser_id');

	ALTER TABLE [dbo].[Batch]
	  WITH CHECK ADD CONSTRAINT [FK_BatchOwnerId] FOREIGN KEY([Owner_Id])
	  REFERENCES [dbo].[User] ([Id])

end
