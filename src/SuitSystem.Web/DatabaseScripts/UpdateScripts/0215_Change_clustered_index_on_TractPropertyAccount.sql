

if exists ( select * from sys.foreign_keys
            where parent_object_id = object_id(N'[dbo].[TractTaxRecord]')
              and name = 'FK_TractTaxRecordTractPropertyAccountId' 
           )
  alter table TractTaxRecord drop constraint FK_TractTaxRecordTractPropertyAccountId


if exists( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[JudgmentTaxRecord]')
             and name = 'FK_JudgmentTaxRecordTractPropertyAccountId' 
          )
  alter table JudgmentTaxRecord drop constraint FK_JudgmentTaxRecordTractPropertyAccountId
  

DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[TractPropertyAccount]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table TractPropertyAccount drop constraint ' + @PrimaryKeyConstraintName)

IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[TractPropertyAccount]')
                  AND name = N'IX_TractPropertyAccount_TractId'
               )
  create clustered index IX_TractPropertyAccount_TractId on TractPropertyAccount (Tract_id)


alter table TractPropertyAccount add constraint PK_TractPropertyAccount_Id primary key (Id)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[TractPropertyAccount]')
                  AND name = N'IX_TractPropertyAccount_EnterpriseId'
               )
  create nonclustered index IX_TractPropertyAccount_EnterpriseId on TractPropertyAccount (EnterpriseId)


ALTER TABLE [dbo].[TractTaxRecord]
  WITH CHECK ADD CONSTRAINT [FK_TractTaxRecordTractPropertyAccountId] FOREIGN KEY([TractPropertyAccount_id])
  REFERENCES [dbo].[TractPropertyAccount] ([Id])


ALTER TABLE [dbo].[JudgmentTaxRecord]
  WITH CHECK ADD CONSTRAINT [FK_JudgmentTaxRecordTractPropertyAccountId] FOREIGN KEY([TractPropertyAccount_id])
  REFERENCES [dbo].[TractPropertyAccount] ([Id])
