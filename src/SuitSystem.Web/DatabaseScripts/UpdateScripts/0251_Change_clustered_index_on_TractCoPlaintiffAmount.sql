

DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[TractCoPlaintiffAmount]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table TractCoPlaintiffAmount drop constraint ' + @PrimaryKeyConstraintName)

IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[TractCoPlaintiffAmount]')
                  AND name = N'IX_TractCoPlaintiffAmount_TractCoPlaintiffId'
               )
  create clustered index IX_TractCoPlaintiffAmount_TractIdCoPlaintiffId on TractCoPlaintiffAmount (TractCoPlaintiff_id)


alter table TractCoPlaintiffAmount add constraint IX_TractCoPlaintiffAmount_Id primary key (Id)
