IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='SaleCase'
)
begin
CREATE TABLE [dbo].[SaleCase](
	[Id] [int] NOT NULL,
	[Sale_id] [int] NOT NULL,
	[Case_id] [int] NOT NULL,
	[DisplayOrderNumber] [int] NULL
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

ALTER TABLE [dbo].[SaleCase]  WITH CHECK ADD  CONSTRAINT [FK_SaleCaseSaleId] FOREIGN KEY([Sale_id])
REFERENCES [dbo].[Sale] ([Id])

ALTER TABLE [dbo].[SaleCase] CHECK CONSTRAINT [FK_SaleCaseSaleId]

ALTER TABLE [dbo].[SaleCase]  WITH CHECK ADD  CONSTRAINT [FK_SaleCaseCaseId] FOREIGN KEY([Case_id])
REFERENCES [dbo].[Case] ([Id])

ALTER TABLE [dbo].[SaleCase] CHECK CONSTRAINT [FK_SaleCaseCaseId]

end
