IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='SaleEvent'
)
begin
CREATE TABLE [dbo].[SaleEvent](
	[Id] [int] NOT NULL,
	[Event] [nvarchar](255) NULL,
	[Document] [nvarchar](255) NULL,
	[CreateDate] [datetime] NULL,
	[EventDate] [datetime] NULL,
	[Details] [nvarchar](4000) NULL,
	[ReferenceId] [int] NULL,
	[Sale_id] [int] NULL,
	[CreatedBy_id] [int] NULL
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

ALTER TABLE [dbo].[SaleEvent]  WITH CHECK ADD  CONSTRAINT [FK_SaleEventSaleId] FOREIGN KEY([Sale_id])
REFERENCES [dbo].[Sale] ([Id])

ALTER TABLE [dbo].[SaleEvent] CHECK CONSTRAINT [FK_SaleEventSaleId]

ALTER TABLE [dbo].[SaleEvent]  WITH CHECK ADD  CONSTRAINT [FK_SaleEventCreatedById] FOREIGN KEY([CreatedBy_id])
REFERENCES [dbo].[User] ([Id])

ALTER TABLE [dbo].[SaleEvent] CHECK CONSTRAINT [FK_SaleEventCreatedById]

end
