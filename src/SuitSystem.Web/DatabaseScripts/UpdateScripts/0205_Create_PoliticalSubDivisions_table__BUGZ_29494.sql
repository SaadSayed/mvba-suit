IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='PoliticalSubdivision'
)
begin
	CREATE TABLE [dbo].[PoliticalSubdivision](
		[Id] [int] NOT NULL,
		[County_id] [int] NOT NULL,
		[Code] [nvarchar](50) NOT NULL,
		[Name] [nvarchar](255) NOT NULL,
		[ShortName] [nvarchar](255) NOT NULL,
		[Inactive] [bit] NOT NULL default 0,
		[PoliticalSubdivisionType] [nvarchar](50) NOT NULL,
		[NameFormatType] [nvarchar](50) NOT NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[PoliticalSubdivision]  WITH CHECK ADD  CONSTRAINT [FK_PoliticalSubdivisionCountyId] FOREIGN KEY([County_id])
	REFERENCES [dbo].[County] ([Id])
end

/*IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='PoliticalSubdivision'
)
begin
	declare @numRows int
	Select @numRows = count(*) from PoliticalSubdivision;
	if (@numRows = 0)
	begin
		create table #PoliticalSubdivisions ( 
			[Id] [int],
			[County] [nvarchar](255) NOT NULL,
			[CountyName] [nvarchar](255) NOT NULL,
			[CountyNo] [nvarchar](255) NOT NULL,
			[EntityCode] [nvarchar](255) NOT NULL,
			[Code] [nvarchar](50) NOT NULL,
			[EntityName] [nvarchar](255) NOT NULL,
			[EntityShortName] [nvarchar](255) NOT NULL,	
			[Type] [nvarchar](50) NOT NULL,
			[PoliticalSubdivisionType] [nvarchar](50) NOT NULL,
			[NameFormat] [nvarchar](50) NOT NULL,
			[NameFormatType] [nvarchar](50) NOT NULL
		);

		bulk insert #PoliticalSubdivisions from '\\build-sql\Data\PoliticalSubdivisions.csv' with (Fieldterminator = ',', FirstRow=2);

		Insert into PoliticalSubdivision (Id, County_id, Code, Name, ShortName, PoliticalSubdivisionType, NameFormatType) 
		Select ps.Id, c.Id, ps.Code, ps.EntityName, ps.EntityShortName, ps.PoliticalSubdivisionType, ps.NameFormatType from County c, #PoliticalSubdivisions ps where lower(c.name) = ps.CountyName;
	end
end */