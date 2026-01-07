IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='CommonDefendantFile'
)
begin
	CREATE TABLE [dbo].[CommonDefendantFile](
	[Id] [int] NOT NULL,
	[CommonDefendant_id] [int] NOT NULL,
	[FileName] [varchar](255) NOT NULL,
	[Description] [nvarchar](1000) NULL,
	[CreateDate] [datetime] NOT NULL,
	[CreatedBy_id] [int] NOT NULL,
	[UpdateDate] [datetime] NULL,
	[UpdatedBy_id] [int] NULL
) ON [PRIMARY]

	ALTER TABLE [dbo].[CommonDefendant] WITH CHECK ADD CONSTRAINT [PK_CommonDefendantId] PRIMARY KEY([Id])

	ALTER TABLE [dbo].[CommonDefendantFile]  WITH CHECK ADD  CONSTRAINT [FK_CommonDefendantFileCommonDefendantId] FOREIGN KEY([CommonDefendant_id])
	REFERENCES [dbo].[CommonDefendant] ([Id])

	ALTER TABLE [dbo].[CommonDefendantFile] CHECK CONSTRAINT [FK_CommonDefendantFileCommonDefendantId]

	ALTER TABLE [dbo].[CommonDefendantFile]  WITH CHECK ADD  CONSTRAINT [FK_CommonDefendantFileCreatedById] FOREIGN KEY([CreatedBy_id])
	REFERENCES [dbo].[User] ([Id])

	ALTER TABLE [dbo].[CommonDefendantFile] CHECK CONSTRAINT [FK_CommonDefendantFileCreatedById]

	ALTER TABLE [dbo].[CommonDefendantFile]  WITH CHECK ADD  CONSTRAINT [FK_CommonDefendantFileUpdatedById] FOREIGN KEY([UpdatedBy_id])
	REFERENCES [dbo].[User] ([Id])

	ALTER TABLE [dbo].[CommonDefendantFile] CHECK CONSTRAINT [FK_CommonDefendantFileUpdatedById]
end