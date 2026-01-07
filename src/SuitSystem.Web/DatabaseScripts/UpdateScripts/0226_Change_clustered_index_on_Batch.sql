

IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[BatchBatchPropertyAccount]')
             and name = 'FK_BatchBatchPropertyAccountBatchId' 
          )
alter table BatchBatchPropertyAccount drop constraint FK_BatchBatchPropertyAccountBatchId



DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[Batch]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table Batch drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Batch]')
                  AND name = N'IX_Batch_CreatedByUserId'
               )
  create clustered index IX_Batch_CreatedByUserId on [Batch] (CreatedByUser_id)
  
alter table [Batch] add constraint PK_Batch_Id primary key (Id)
  

ALTER TABLE [dbo].[BatchBatchPropertyAccount]
  WITH CHECK ADD CONSTRAINT [FK_BatchBatchPropertyAccountBatchId] FOREIGN KEY(Batch_Id)
  REFERENCES [dbo].[Batch] ([Id])

  