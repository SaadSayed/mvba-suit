IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='Newspaper' and column_name='CareOf'
)
begin

ALTER TABLE dbo.Newspaper ADD
	PublicationDay nvarchar(255) NULL,
	ContactName nvarchar(255) NULL,
	Email nvarchar(255) NULL,
	CareOf nvarchar(255) NULL,
	Street nvarchar(1000) NULL,
	City nvarchar(255) NULL,
	[State] nvarchar(255) NULL,
	ZipCode nvarchar(255) NULL,
	ZipPlus nvarchar(255) NULL,
	PhoneNumber nvarchar(255) NULL,
	PhoneExtension nvarchar(255) NULL,	
	FaxNumber nvarchar(255) NULL,
	FaxExtension nvarchar(255) NULL
end
