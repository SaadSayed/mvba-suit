

if exists ( select * from sys.foreign_keys
            where parent_object_id = object_id(N'[dbo].[TractCoPlaintiffAmount]')
              and name = 'FK_TractCoPlaintiffAmountTractCoPlaintiffId' 
           )
  alter table TractCoPlaintiffAmount drop constraint FK_TractCoPlaintiffAmountTractCoPlaintiffId


DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[TractCoPlaintiff]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table TractCoPlaintiff drop constraint ' + @PrimaryKeyConstraintName)

IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[TractCoPlaintiff]')
                  AND name = N'IX_TractCoPlaintiff_TractId_Id'
               )
  create clustered index IX_TractCoPlaintiff_TractId_Id on TractCoPlaintiff (Tract_id, Id)

alter table TractCoPlaintiff add constraint IX_TractCoPlaintiff_Id primary key (Id)


ALTER TABLE [dbo].[TractCoPlaintiffAmount]
  WITH CHECK ADD CONSTRAINT [FK_TractCoPlaintiffAmountTractCoPlaintiffId] FOREIGN KEY([TractCoPlaintiff_id])
  REFERENCES [dbo].[TractCoPlaintiff] ([Id])
