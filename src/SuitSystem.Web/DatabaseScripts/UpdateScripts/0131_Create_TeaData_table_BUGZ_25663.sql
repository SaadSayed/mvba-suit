IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='TeaData'
)
	begin
	CREATE TABLE [dbo].[TeaData](
		[Id] [int] NOT NULL,
		[SchoolDistrict_Id] [int] NOT NULL,
		[FiscalYearEndingDate] [datetime] NOT NULL,
		[Year] [int] NOT NULL,
		[Type] [nvarchar](255) NOT NULL,
		[Amount] [int] NOT NULL,

		PRIMARY KEY NONCLUSTERED 
		(
			[Id] ASC
		)
	) ON [PRIMARY]

	ALTER TABLE [dbo].[TeaData]  WITH CHECK ADD  CONSTRAINT [FK_TeaDataSchoolDistrictId] FOREIGN KEY([SchoolDistrict_Id])
	REFERENCES [dbo].[SchoolDistrict] ([Id])

	ALTER TABLE [dbo].[TeaData] CHECK CONSTRAINT [FK_TeaDataSchoolDistrictId]

end
