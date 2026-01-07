IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='SaleTract'
)
begin
CREATE TABLE [dbo].[SaleTract](
	[Id] [int] NOT NULL,
	[Sale_id] [int] NOT NULL,
	[Tract_id] [int] NOT NULL,
	[Status] [nvarchar](255) NOT NULL,
	[MinimumBid] [decimal](19, 5) NULL	
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]


ALTER TABLE [dbo].[SaleTract]  WITH CHECK ADD  CONSTRAINT [FK_SaleTractSaleId] FOREIGN KEY([Sale_id])
REFERENCES [dbo].[Sale] ([Id])

ALTER TABLE [dbo].[SaleTract] CHECK CONSTRAINT [FK_SaleTractSaleId]

ALTER TABLE [dbo].[SaleTract]  WITH CHECK ADD  CONSTRAINT [FK_SaleTractTractId] FOREIGN KEY([Tract_id])
REFERENCES [dbo].[Tract] ([Id])

ALTER TABLE [dbo].[SaleTract] CHECK CONSTRAINT [FK_SaleTractTractId]

end

