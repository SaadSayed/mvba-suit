IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='JurisdictionBTotalsBucketPriority'
)
begin
	CREATE TABLE [dbo].[JurisdictionBTotalsBucketPriority](
		[Id] [int] NOT NULL,
		[BTotalsBucketType] [nvarchar](255) NOT NULL,
		[DisplayOrderNumber] [int] NULL,
		[Jurisdiction_id] [int] NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

end