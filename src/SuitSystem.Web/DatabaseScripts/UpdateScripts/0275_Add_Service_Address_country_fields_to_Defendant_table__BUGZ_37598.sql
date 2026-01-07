exec('update Defendant
set mailingaddresscountrytype = null
where MailingAddressCareOf is null and
MailingAddressStreet is null and
MailingAddressCity is null and
MailingAddressState is null and
MailingAddressZipCode is null and
MailingAddressZipPlus is null and
mailingaddresspostalcode is null and
mailingaddresscountryname is null and
MailingAddresscountrytype is not null
')

IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='Defendant' and column_name='ServiceAddressCountryType'
)
begin

ALTER TABLE dbo.Defendant ADD
	ServiceAddressCountryType nvarchar(50) NULL,
	ServiceAddressCountryName nvarchar(252) NULL,
	ServiceAddressPostalCode nvarchar(50) NULL;

	exec('
	update Defendant set ServiceAddressCountryType = ''us'' where ServiceAddressCountryType is null and ServiceAddressStreet is not null
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''mx'',
	    ServiceAddressState = ''mx-coah'',
	    ServiceAddressCity = ''Viesca'',
		ServiceAddressStreet = null
	where ID = 21785820 and ServiceAddressStreet = ''Viesca, Coahuilla, Mexico''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''mx'',
	    ServiceAddressState = ''mx-coah'',
	    ServiceAddressCity = ''Viesca'',
		ServiceAddressStreet = null
	where ID = 21785821 and ServiceAddressStreet = ''Viesca, Coahuilla, Mexico''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''mx'',
	    ServiceAddressState = ''mx-coah'',
	    ServiceAddressCity = ''Viesca'',
		ServiceAddressStreet = null
	where ID = 21785824 and ServiceAddressStreet = ''Viesca, Coahuilla, Mexico''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''mx'',
	    ServiceAddressState = ''mx-coah'',
	    ServiceAddressCity = ''Torreon'',
		ServiceAddressStreet = null
	where ID = 21785822 and ServiceAddressStreet = ''Torreon, Coahuilla, Mexico''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-sk'',
	    ServiceAddressCity = ''Sturgis'',
	    ServiceAddressPostalCode = ''S0A 4A0''
	where ID = 6965023 and ServiceAddressCity = ''Sturgis, Saskatchewan, Canada S0A4A0''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''mx'',
	    ServiceAddressState = ''mx-nl'',
	    ServiceAddressCity = ''Monterrey'',
	    ServiceAddressZipCode = null,
	    ServiceAddressPostalCode = ''64610''
	where ID = 1839841 and ServiceAddressCity = ''Monterrey N.L., Mexico''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-sk'',
	    ServiceAddressCity = ''Moose Jaw'',
	    ServiceAddressPostalCode = ''S6H 1K3''
	where ID = 6687904 and ServiceAddressCity = ''Moose Jaw, SK S6H1K3''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''mx'',
	    ServiceAddressState = ''mx-mor'',
	    ServiceAddressCity = ''Rinconada De Vista, Hermosa, Cuerna Vaca'',
	    ServiceAddressZipCode = null,
	    ServiceAddressPostalCode = ''62290''
	where ID = 8112108 and ServiceAddressCity = ''Rinconada De Vista, Hermosa, Cuerna Vaca Mor., Mexico ''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-sk'',
	    ServiceAddressCity = ''Yorkton'',
	    ServiceAddressPostalCode = ''S3N 2V4'',
	    ServiceAddressCounty = null
	where ID = 7535556 and ServiceAddressCounty = ''Canada S3N 2V4'' and ServiceAddressCity = ''Yorkton Saskatchewan''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-sk'',
	    ServiceAddressCity = ''Yorkton'',
	    ServiceAddressPostalCode = ''S3N 2V4'',
	    ServiceAddressCounty = null
	where ID = 7535557 and ServiceAddressCounty = ''Canada S3N 2V4'' and ServiceAddressCity = ''Yorkton Saskatchewan''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''bf'',
	    ServiceAddressState = null,
	    ServiceAddressCity = ''Nassau'',
	    ServiceAddressPostalCode = null,
	    ServiceAddressStreet = ''Charlotte House, Charlotte Street, P.O. Box N-65''
	where ID = 15984031 and ServiceAddressStreet = ''Charlotte House, Charlotte Street, P.O. Box N-65, Nassau, Bahamas''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''sw'',
	    ServiceAddressState = null,
	    ServiceAddressCity = ''Stockholm'',
	    ServiceAddressPostalCode = ''SE-113 52'',
	    ServiceAddressStreet = ''Dobelnsgatan 65''
	where ID = 45103205 and ServiceAddressStreet = ''Dobelnsgatan 65, SE-113 52, Stockholm, Sweden''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-ns'',
	    ServiceAddressCity = ''Lunenburg'',
	    ServiceAddressPostalCode = ''BOJ 2C0'',
	    ServiceAddressStreet = ''1362 Northwest Rd RR3''
	where ID = 46571709 and ServiceAddressStreet = ''1362 Northwest Rd RR3, Lunenburg, Nova Scotia BOJ-2C0 Canada''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-ns'',
	    ServiceAddressCity = ''Lunenburg'',
	    ServiceAddressPostalCode = ''BOJ 2C0'',
	    ServiceAddressStreet = ''1362 Northwest Rd RR3''
	where ID = 46571711 and ServiceAddressStreet = ''1362 Northwest Rd RR3, Lunenburg, Nova Scotia BOJ-2C0 Canada''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''mx'',
	    ServiceAddressState = ''mx-coah'',
	    ServiceAddressCity = ''Monclora'',
	    ServiceAddressPostalCode = ''25740'',
	    ServiceAddressStreet = ''2024 Colonia Guerrero, Calle 35, Entre 4y6''
	where ID = 26549596 and ServiceAddressStreet = ''2024 Colonia Guerrero, Calle 35, Entre 4y6, Monclora Coah, Mexico 25740''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-on'',
	    ServiceAddressCity = ''Barrie'',
	    ServiceAddressPostalCode = ''L4N 957''
	where ID = 10269487 and ServiceAddressCity = ''Barrie, Ontario L4N 957''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-bc'',
	    ServiceAddressCity = ''Campbell River'',
	    ServiceAddressPostalCode = ''V9W 2ZB'',
	    ServiceAddressStreet = ''960 Elm Street''
	where ID = 12220410 and ServiceAddressCity = ''British Columbia, V9W 2ZB, Canada''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''as'',
	    ServiceAddressState = ''as-vic'',
	    ServiceAddressCity = ''Glen Waverly'',
	    ServiceAddressPostalCode = ''3150''
	where ID = 13789933 and ServiceAddressCity = ''Glen Waverly, Victoria 3150, Australia''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''bd'',
	    ServiceAddressState = null,
	    ServiceAddressCity = ''Hamilton'',
	    ServiceAddressPostalCode = ''HM 11''
	where ID = 38824898 and ServiceAddressCity = ''Hamilton HM 11, Bermuda''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''uk'',
	    ServiceAddressState = null,
	    ServiceAddressCity = ''Hampshire, Sp11 & EB'',
	    ServiceAddressPostalCode = null
	where ID = 33425472 and ServiceAddressCity = ''Hampshire, Sp11 & EB UK''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''uk'',
	    ServiceAddressState = null,
	    ServiceAddressCity = ''Hoddesdon, Herts'',
	    ServiceAddressPostalCode = ''EN110DY''
	where ID = 22039116 and ServiceAddressCity = ''Hoddesdon, Herts, EN110DY, United Kingdom''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''gy'',
	    ServiceAddressState = null,
	    ServiceAddressCity = ''Lamaha Gardens, Georgetown'',
	    ServiceAddressPostalCode = null
	where ID = 47438524 and ServiceAddressCity = ''Lamaha Garden''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-on'',
	    ServiceAddressCity = ''Leamington'',
	    ServiceAddressPostalCode = ''N8H 3A4''
	where ID = 32689745 and ServiceAddressCity = ''Leamington''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-ns'',
	    ServiceAddressCity = ''Halifax'',
	    ServiceAddressZipCode = null,
	    ServiceAddressZipPlus = null,
	    ServiceAddressPostalCode = ''B3P 2N3''
	where ID = 51225244 and ServiceAddressCity = ''Nova Scotia''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-ns'',
	    ServiceAddressCity = ''Oakville'',
	    ServiceAddressPostalCode = ''L6H6X-7'',
	    ServiceAddressZipCode = null
	where ID = 48091086 and ServiceAddressCity = ''Oakville''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''cs'',
	    ServiceAddressState = null,
	    ServiceAddressCity = ''San Gerardo de Dota, Cerro de la Muerte'',
	    ServiceAddressPostalCode = null
	where ID = 17245330 and ServiceAddressCity = ''San Gerardo de Dota, Cerro de la Muerto''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''cs'',
	    ServiceAddressState = null,
	    ServiceAddressCity = ''San Gerardo de Dota, Cerro de la Muerte'',
	    ServiceAddressPostalCode = null
	where ID = 17245330 and ServiceAddressCity = ''San Gerardo de Dota, Cerro de la Muerto''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''us'',
	    ServiceAddressState = ''vi'',
	    ServiceAddressZipCode = ''00803''
	where ID = 11845860 and ServiceAddressCity = ''St. Thomas''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''nl'',
	    ServiceAddressState = null,
	    ServiceAddressCity = ''Scharwoude'',
	    ServiceAddressStreet = ''T vld Meerstraat 29'',
	    ServiceAddressPostalCode = ''1634 EE''
	where ID = 7665668 and ServiceAddressCity = ''The Netherlands''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''td'',
	    ServiceAddressState = null,
	    ServiceAddressCity = ''Trinidad''
	where ID = 32052201 and ServiceAddressCity = ''Trinidad, West Indies''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-bc'',
	    ServiceAddressCity = ''Vancouver'',
	    ServiceAddressPostalCode = ''V6H 2J4''
	where ID = 12754010 and ServiceAddressCity = ''Vancouver BC V6H2J4, Canada''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''us'',
	    ServiceAddressState = ''pr'',
	    ServiceAddressCity = ''Vieques''
	where ID = 11387471 and ServiceAddressCity = ''Vieques, Puerto Rico''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''uk'',
	    ServiceAddressState = null,
	    ServiceAddressCity = ''West Kensingston, London'',
	    ServiceAddressPostalCode = ''W14 8JP''
	where ID = 21735796 and ServiceAddressCity = ''West Kensingston''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-sk'',
	    ServiceAddressCity = ''Yorkton'',
	    ServiceAddressPostalCode = ''S3N 2W4''
	where ID = 17378365 and ServiceAddressCity = ''Yorkton, SK S3N 2W4''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''as'',
	    ServiceAddressState = ''as-qld'',
	    ServiceAddressCity = ''City East, Brisbane'',
	    ServiceAddressPostalCode = ''4002'',
	    ServiceAddressCounty = null
	where ID = 10818963 and ServiceAddressCity = ''City East, Birsbane Qld ''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''br'',
	    ServiceAddressState = null,
	    ServiceAddressCity = ''CAMPINAS, SP'',
	    ServiceAddressPostalCode = null,
	    ServiceAddressCounty = null
	where ID = 2398455 and ServiceAddressCity = ''CAMPINAS, SP''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-qc'',
	    ServiceAddressCity = ''Candiac'',
	    ServiceAddressPostalCode = ''J5R 3M2'',
	    ServiceAddressCounty = null
	where ID = 25251233 and ServiceAddressCity = ''Candiac Quebec J5R 3M2''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-on'',
	    ServiceAddressCity = ''Orillia'',
	    ServiceAddressPostalCode = ''L3V 5X6'',
	    ServiceAddressCounty = null
	where ID = 10658649 and ServiceAddressCity = ''Orillia ON L3V 5X6''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-on'',
	    ServiceAddressCity = ''Orillia'',
	    ServiceAddressPostalCode = ''L3V 5X6'',
	    ServiceAddressCounty = null
	where ID = 10658650 and ServiceAddressCity = ''Orillia ON L3V 5X6''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-ab'',
	    ServiceAddressCity = ''Edmond'',
	    ServiceAddressPostalCode = ''35802-2'',
	    ServiceAddressCounty = null
	where ID = 25216250 and ServiceAddressCity = ''Edmond Alberta''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-mb'',
	    ServiceAddressCity = ''Winnipeg'',
	    ServiceAddressPostalCode = ''R2C 0Y1'',
	    ServiceAddressCounty = null
	where ID = 36776831 and ServiceAddressCity = ''Winnipeg, Manitoba''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''mx'',
	    ServiceAddressState = ''mx-df'',
	    ServiceAddressCity = ''Miguel Hidalgo, Ciudad de Mexico'',
	    ServiceAddressPostalCode = ''DIF 11000'',
	    ServiceAddressCounty = null
	where ID = 23771783 and ServiceAddressCity = ''Miguel Hidalgo''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''mx'',
	    ServiceAddressState = ''mx-df'',
	    ServiceAddressCity = ''Miguel Hidalgo, Ciudad de Mexico'',
	    ServiceAddressPostalCode = ''DIF 11000'',
	    ServiceAddressZipCode = null,
	    ServiceAddressZipPlus = null,
	    ServiceAddressCounty = null
	where ID = 23771784 and ServiceAddressCity = ''Miguel Hidalgo, Ciudad de Mexico''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''gm'',
	    ServiceAddressState = null,
	    ServiceAddressCity = ''Heidelberg'',
	    ServiceAddressZipCode = null,
	    ServiceAddressPostalCode = ''69126'',
	    ServiceAddressCounty = null
	where ID = 10163343 and ServiceAddressCity = ''Heidelburg''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''mx'',
	    ServiceAddressState = ''mx-df'',
	    ServiceAddressCity = ''Bosques De Las Lomas'',
	    ServiceAddressPostalCode = ''11700 D.F.'',
	    ServiceAddressCounty = null
	where ID = 18218226 and ServiceAddressCity = ''Bosques De Las Lomas''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''mx'',
	    ServiceAddressState = ''mx-df'',
	    ServiceAddressCity = ''Bosques De Las Lomas'',
	    ServiceAddressPostalCode = ''11700 D.F.'',
	    ServiceAddressCounty = null
	where ID = 18218227 and ServiceAddressCity = ''Bosques De Las Lomas''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''us'',
	    ServiceAddressState = ''vi'',
	    ServiceAddressCity = ''Frederiksted, Saint Croix'',
	    ServiceAddressCounty = null
	where ID = 9744896 and ServiceAddressCity = ''Frederiksted''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = ''ca-bc'',
	    ServiceAddressCity = ''Surrey'',
	    ServiceAddressPostalCode = ''V4N 2K7'',
	    ServiceAddressCounty = null
	where ID = 31552634 and ServiceAddressCity = ''Surrey BC''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''nz'',
	    ServiceAddressState = null,
	    ServiceAddressStreet = ''54 Edmund'',
	    ServiceAddressCity = ''St. Heliers, Auckland'',
	    ServiceAddressPostalCode = ''5'',
	    ServiceAddressCounty = null
	where ID = 52229315 and ServiceAddressStreet = ''54 Edmund, St. Heliers 5''
	')

	exec('
	update Defendant
	set ServiceAddressCountryType = ''ca'',
	    ServiceAddressState = null,
	    ServiceAddressPostalCode = ''LDK 2E1'',
	    ServiceAddressCounty = null,
	    ServiceAddressZipCode = null,
	    ServiceAddressZipPlus = null
	where ID = 37235206 and ServiceAddressStreet = ''21 Subway''
	')
end