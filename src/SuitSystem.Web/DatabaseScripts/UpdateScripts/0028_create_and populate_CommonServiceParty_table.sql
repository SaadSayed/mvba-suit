IF not EXISTS (
	select * from information_schema.columns
	where table_name = 'CommonServiceParty'
)
begin
	-- field names and lengths match those of Defendant

	CREATE TABLE [dbo].[CommonServiceParty](
		[Id] [int] NOT NULL,
 	    [Description] [nvarchar] (50) NOT NULL,
		[ServiceParty] [nvarchar](2000) NULL,
		[ServicePartyType] [nvarchar](255) NULL,
		[ServiceAddressCareOf] [nvarchar](255) NULL,
		[ServiceAddressStreet] [nvarchar](1000) NULL,
		[ServiceAddressCounty] [nvarchar](255) NULL,
		[ServiceAddressCity] [nvarchar](255) NULL,
		[ServiceAddressState] [nvarchar](255) NULL,
		[ServiceAddressZipCode] [nvarchar](255) NULL,
		[ServiceAddressZipPlus] [nvarchar](255) NULL,
	)
end

IF not EXISTS (
	select * from CommonServiceParty
)
begin

	insert into CommonServiceParty 
		select 1,'C.T. Corporation System','C.T. Corporation System','registered agent',
		NULL, '350 N. St. Paul St., Suite 2900', 'Dallas', 'Dallas', 'tx', '75201', '4240'

	insert into CommonServiceParty 
		select 2,'Corporation Service Company','Corporation Service Company DBA CSC-Lawyers Incorporating Service Company','registered agent',
		NULL, '211 E. 7th Street, Suite 620', 'Travis', 'Austin', 'tx', '78701', '3218'

	insert into CommonServiceParty 
		select 3,'Lexis Document Services','Lexis Document Services, Inc.','registered agent',
		NULL, '701 Brazos St., Suite 1050', 'Travis', 'Austin', 'tx', '78701', '3232'

	insert into CommonServiceParty 
		select 4,'National Registered Agents','National Registered Agents, Inc.','registered agent',
		NULL, '16055 Space Center, Suite 235', 'Harris', 'Houston', 'tx', '77062', '6212'
end
