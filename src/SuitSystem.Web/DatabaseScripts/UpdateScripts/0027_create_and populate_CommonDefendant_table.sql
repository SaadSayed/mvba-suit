IF not EXISTS (
	select * from information_schema.columns
	where table_name = 'CommonDefendant'
)
begin
	-- field names and lengths match those of Defendant

	CREATE TABLE [dbo].[CommonDefendant](
		[Id] [int] NOT NULL,
 	    [Description] [nvarchar] (50) NOT NULL,
	    [Alias] [nvarchar](2000) NULL,
		[DefendantType] [nvarchar](255) NULL,
		[Information] [nvarchar](4000) NULL,
		[ServiceType] [nvarchar](255) NULL,
		[SecretaryOfStateType] [nvarchar](255) NULL,
		[ServiceParty] [nvarchar](2000) NULL,
		[ServicePartyType] [nvarchar](255) NULL,
		[Name] [nvarchar](2000) NOT NULL,
		[ServiceAddressCareOf] [nvarchar](255) NULL,
		[ServiceAddressStreet] [nvarchar](1000) NULL,
		[ServiceAddressCounty] [nvarchar](255) NULL,
		[ServiceAddressCity] [nvarchar](255) NULL,
		[ServiceAddressState] [nvarchar](255) NULL,
		[ServiceAddressZipCode] [nvarchar](255) NULL,
		[ServiceAddressZipPlus] [nvarchar](255) NULL,
		[MailingAddressCareOf] [nvarchar](255) NULL,
		[MailingAddressStreet] [nvarchar](1000) NULL,
		[MailingAddressCity] [nvarchar](255) NULL,
		[MailingAddressState] [nvarchar](255) NULL,
		[MailingAddressZipCode] [nvarchar](255) NULL,
		[MailingAddressZipPlus] [nvarchar](255) NULL,
		[PhoneNumber] [nvarchar](255) NULL,
		[PhoneExtension] [nvarchar](255) NULL
	)
end

IF not EXISTS (
	select * from CommonDefendant
)
begin

	insert into CommonDefendant([Id], [Description], Alias, DefendantType, Information, ServiceType, SecretaryOfStateType, ServiceParty, ServicePartyType, Name, ServiceAddressCareOf, ServiceAddressStreet, ServiceAddressCounty, ServiceAddressCity, ServiceAddressState, ServiceAddressZipCode, ServiceAddressZipPlus, MailingAddressCareOf, MailingAddressStreet, MailingAddressCity, MailingAddressState, MailingAddressZipCode, MailingAddressZipPlus, PhoneNumber, PhoneExtension)
		select 1,'Internal Revenue Service',NULL,'federal',NULL,'personal',NULL,NULL,'none',
		'United States of America through its agency and instrumentality, the Internal Revenue Service',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL

	insert into CommonDefendant([Id], [Description], Alias, DefendantType, Information, ServiceType, SecretaryOfStateType, ServiceParty, ServicePartyType, Name, ServiceAddressCareOf, ServiceAddressStreet, ServiceAddressCounty, ServiceAddressCity, ServiceAddressState, ServiceAddressZipCode, ServiceAddressZipPlus, MailingAddressCareOf, MailingAddressStreet, MailingAddressCity, MailingAddressState, MailingAddressZipCode, MailingAddressZipPlus, PhoneNumber, PhoneExtension)
		select 2,'Attorney General of Texas',NULL,'stateoftexas',NULL,'personal',NULL,NULL,'legalcounsel',
		'Office of the Attorney General of Texas',NULL,'Price Daniel Sr. Building','Travis','Austin','tx','78711','2548','Legal Counsel','P.O. Box 12548','Austin','tx','78711','2548',NULL,NULL

	insert into CommonDefendant([Id], [Description], Alias, DefendantType, Information, ServiceType, SecretaryOfStateType, ServiceParty, ServicePartyType, Name, ServiceAddressCareOf, ServiceAddressStreet, ServiceAddressCounty, ServiceAddressCity, ServiceAddressState, ServiceAddressZipCode, ServiceAddressZipPlus, MailingAddressCareOf, MailingAddressStreet, MailingAddressCity, MailingAddressState, MailingAddressZipCode, MailingAddressZipPlus, PhoneNumber, PhoneExtension) 
		select 3,'Comptroller of Public Accounts of Texas',NULL,'stateoftexas',NULL,'personal',NULL,NULL,'legalcounsel',
		'State of Texas, Comptroller of Public Accounts',NULL,'111 E. 17th St.','Travis','Austin','tx','78711','1440',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL

	insert into CommonDefendant([Id], [Description], Alias, DefendantType, Information, ServiceType, SecretaryOfStateType, ServiceParty, ServicePartyType, Name, ServiceAddressCareOf, ServiceAddressStreet, ServiceAddressCounty, ServiceAddressCity, ServiceAddressState, ServiceAddressZipCode, ServiceAddressZipPlus, MailingAddressCareOf, MailingAddressStreet, MailingAddressCity, MailingAddressState, MailingAddressZipCode, MailingAddressZipPlus, PhoneNumber, PhoneExtension) 
		select 4,'Texas Workforce Commission',NULL,'stateoftexas',NULL,'personal',NULL,NULL,'legalcounsel',
		'State of Texas, Texas Workforce Commission',NULL,'101 E. 15th St.','Travis','Austin','tx','78701','1442',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL

	insert into CommonDefendant([Id], [Description], Alias, DefendantType, Information, ServiceType, SecretaryOfStateType, ServiceParty, ServicePartyType, Name, ServiceAddressCareOf, ServiceAddressStreet, ServiceAddressCounty, ServiceAddressCity, ServiceAddressState, ServiceAddressZipCode, ServiceAddressZipPlus, MailingAddressCareOf, MailingAddressStreet, MailingAddressCity, MailingAddressState, MailingAddressZipCode, MailingAddressZipPlus, PhoneNumber, PhoneExtension) 
		select 5,'21st Century Mortgage Corporation','FKA 21st Century Mortgage Corporation','corporation',NULL,'personal',
		NULL,'Bruce Johnson','registered agent','21st Mortgage Corporation',NULL,'12720 Hillcrest Road, Suite 280','Dallas','Dallas','tx','75230','2053',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL

	insert into CommonDefendant([Id], [Description], Alias, DefendantType, Information, ServiceType, SecretaryOfStateType, ServiceParty, ServicePartyType, Name, ServiceAddressCareOf, ServiceAddressStreet, ServiceAddressCounty, ServiceAddressCity, ServiceAddressState, ServiceAddressZipCode, ServiceAddressZipPlus, MailingAddressCareOf, MailingAddressStreet, MailingAddressCity, MailingAddressState, MailingAddressZipCode, MailingAddressZipPlus, PhoneNumber, PhoneExtension) 
		select 6,'21st Century Home Mortgage Corpration','FKA 21st Century Home Mortgage Corporation','corporation',NULL,'personal',
		NULL,'Bruce Johnson','registered agent','21st Mortgage Corporation',NULL,'12720 Hillcrest Road, Suite 280','Dallas','Dallas','tx','75230','2053',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL

	insert into CommonDefendant([Id], [Description], Alias, DefendantType, Information, ServiceType, SecretaryOfStateType, ServiceParty, ServicePartyType, Name, ServiceAddressCareOf, ServiceAddressStreet, ServiceAddressCounty, ServiceAddressCity, ServiceAddressState, ServiceAddressZipCode, ServiceAddressZipPlus, MailingAddressCareOf, MailingAddressStreet, MailingAddressCity, MailingAddressState, MailingAddressZipCode, MailingAddressZipPlus, PhoneNumber, PhoneExtension) 
		select 7,'21st Mortgage Corporation',NULL,'corporation',NULL,'personal',NULL,'Bruce Johnson','registered agent',
		'21st Mortgage Corporation',NULL,'12720 Hillcrest Road','Dallas','Dallas','tx','75230','2035',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL

end
