-- fix participant type, name, address
update Participant 
	set ParticipantType = 'Debtor', 
		Name='Donald K Springer',
		AddressStreet = '23525 Rapp Dean Road'
	where id = 16675737 and AddressStreet='Donald K Springer 23525 Rapp Dean Road'
update Participant 
	set ParticipantType = 'Debtor', 
		Name='James Stephen McCoy',
		AddressStreet = '10125 Greathouse Road'
	where id = 21144284 and AddressStreet='James Stephen McCoy 10125 Greathouse Road'
update Participant 
	set ParticipantType = 'Debtor', 
		Name='Michelle R Hernandez',
		AddressStreet = '344 Riverwind Dr'
	where id = 21144288 and AddressStreet='Michelle R Hernandez 344 Riverwind Dr'
update Participant 
	set ParticipantType = 'Debtor', 
		Name='Curtis Cooper',
		AddressStreet = '236 Cincinnati Ave'
	where id = 21144294 and AddressStreet='Curtis Cooper 236 Cincinnati Ave'
update Participant 
	set ParticipantType = 'Debtor', 
		Name='Justin Mayabb',
		AddressStreet = 'PO Box 13878'
	where id = 21144298 and AddressStreet='Justin Mayabb PO Box 13878'
update Participant 
	set ParticipantType = 'Debtor', 
		Name='Brandy C. Huber',
		AddressStreet = '4260 Mt. Carmel Tobasco Rd.,Apt.#25'
	where id = 21144302 and AddressStreet='Brandy C. Huber 4260 Mt. Carmel Tobasco Rd.,Apt.#25'
update Participant 
	set ParticipantType = 'Debtor', 
		Name='Motorwerks Inc.',
		AddressStreet = '6635 Centerville Business Pkwy.'
	where id = 21144306 and AddressStreet='Motorwerks Inc. 6635 Centerville Business Pkwy.'
update Participant 
	set ParticipantType = 'Debtor', 
		Name='Jason E. Anspach',
		AddressStreet = '222 Gershwin Drive'
	where id = 21144312 and AddressStreet='Jason E. Anspach 222 Gershwin Drive'
update Participant 
	set ParticipantType = 'Debtor In Possession', 
		Name='United Producers, Inc.',
		AddressStreet = '5909 Cleveland Avenue P.O. Box 29800'
	where id = 21144316 and AddressStreet='United Producers, Inc. 5909 Cleveland Avenue P.O. Box 29800'
update Participant 
	set ParticipantType = 'Debtor', 
		Name='Terry Jean Visnich',
		AddressStreet = '169 Colton Road'
	where id = 21144319 and AddressStreet='Terry Jean Visnich 169 Colton Road'
update Participant 
	set ParticipantType = 'Debtor', 
		Name='Thomas E Kennealy',
		AddressStreet = '19080 Barker Rd'
	where id = 21144325 and AddressStreet='Thomas E Kennealy 19080 Barker Rd'
update Participant 
	set ParticipantType = 'Debtor', 
		Name='Latonya Renee Houpe',
		AddressStreet = '2784 Gatewood Rd.'
	where id = 21144329 and AddressStreet='Latonya Renee Houpe 2784 Gatewood Rd.'
update Participant 
	set ParticipantType = 'Debtor', 
		Name='Sharon Irene Von Berg',
		AddressStreet = '1127 Silcott Road'
	where id = 21144332 and AddressStreet='Sharon Irene Von Berg 1127 Silcott Road'
update Participant 
	set ParticipantType = 'Debtor', 
		Name='Earl D Simons',
		AddressStreet = '4998 Westernhills Ave'
	where id = 21144335 and AddressStreet='Earl D Simons 4998 Westernhills Ave'
update Participant 
	set ParticipantType = 'Debtor', 
		Name='William J. Blaschke, Jr.',
		AddressStreet = '17720 Glen Rd.'
	where id = 21144339 and AddressStreet='Jr. William J. Blaschke 17720 Glen Rd.'

-- fix names

update Participant 
	set Name='James E Kemp'
	where id = 15699708 and Name='James E Kemp, Debtor'
update Participant 
	set Name='Terrye L Kemp'
	where id = 15699709 and Name='Terrye L Kemp, Joint Debtor'
update Participant 
	set Name='Kenneth N. Huete, D.C.'
	where id = 16465532 and Name='Kenneth N. Huete, D.C., Debtor'
update Participant 
	set Name='Brian Charles Platenburg'
	where id = 17075237 and Name='Brian Charles Platenburg, Debtor'
update Participant 
	set Name='Nadina Diggs Platenburg'
	where id = 17075238 and Name='Nadina Diggs Platenburg, Debtor'
update Participant 
	set Name='Express Energy Services Operating, LP'
	where id = 17201243 and Name='Express Energy Services Operating, LP, Debtor'
update Participant 
	set Name='John Wolfe Auto Group, L.P.'
	where id = 17670659 and Name='John Wolfe Auto Group, L.P., Debtor'
update Participant 
	set Name='David Harry Burgess'
	where id = 17770815 and Name='David Harry Burgess, Debtor'
update Participant 
	set Name='Linda Dean Burgess'
	where id = 17770816 and Name='Linda Dean Burgess, debtor'
update Participant 
	set Name='Paula Diane Kinnas'
	where id = 18072054 and Name='Paula Diane Kinnas, Debtor'
update Participant 
	set Name='Trans-Gulf Drilling Services, Inc.'
	where id = 18164178 and Name='Trans-Gulf Drilling Services, Inc., Debtor'
update Participant 
	set Name='EG Texas Bennigans LLC'
	where id = 18571579 and Name='EG Texas Bennigans LLC, Debtor'
update Participant 
	set Name='Energytec, Inc.'
	where id = 19129111 and Name='Energytec, Inc. (Reorganized Debtor)'
update Participant 
	set Name='Exide Technologies'
	where id = 20041211 and Name='Exide Technologies, Reorganized Debtor'
update Participant 
	set Name='Focal Communications Corporation'
	where id = 20041250 and Name='Focal Communications Corporation (Reorganized Debtor)'
update Participant 
	set Name='IdleAire Technologies Corporation'
	where id = 20041503 and Name='IdleAire Technologies Corporation, Debtor'
update Participant 
	set Name='WJ Holdings Liquidating Company, et al.', ParticipantType = 'Debtor In Possession'
	where id = 20041511 and Name='WJ Holdings Liquidating Company, et al., Debtors in Possession,'
update Participant 
	set Name='NEC Holdings Corp.'
	where id = 20041677 and Name='NEC Holdings Corp., Debtor'
update Participant 
	set Name='People''s Choice Home Loan, Inc.'
	where id = 20109341 and Name='People''s Choice Home Loan, Inc., Debtor'
update Participant 
	set Name='The Walking Company'
	where id = 20109410 and Name='The Walking Company, Debtor'
update Participant 
	set Name='Estate of the Post-Confirmation Debtor'
	where id = 21081176 and Name='Estate of the Post-Confirmation Debtor, Estate of the Post-Confirmation Debtor'
update Participant 
	set Name='Alice Maria Scruggs'
	where id = 21869862 and Name='Alice Maria Scruggs, Debtor'
update Participant 
	set Name='People''s Choice Financial Corporation'
	where id = 22229217 and Name='People''s Choice Financial Corporation, Debtor'
update Participant 
	set Name='People''s Choice Financial Corporation'
	where id = 22229221 and Name='People''s Choice Financial Corporation, Debtor'
update Participant 
	set Name='SCC Schertz Partners, LLC'
	where id = 23427413 and Name='SCC Schertz Partners, LLC, Debtor'
update Participant 
	set Name='AMF Bowling Worldwide, Inc.'
	where id = 24367364 and Name='AMF Bowling Worldwide, Inc., Debtor'
update Participant 
	set Name='Oscar A Martinez'
	where id = 25202194 and Name='Oscar A Martinez, Debtor'
update Participant 
	set Name='Estrellita Del Rocio Marroquin'
	where id = 25202195 and Name='Estrellita Del Rocio Marroquin, Co-Debtor'
update Participant 
	set Name='Fred Joseph Harrington'
	where id = 25749726 and Name='Fred Joseph Harrington, debtor'
update Participant 
	set Name='Ledgerock, Ltd.'
	where id = 29260250 and Name='Ledgerock, Ltd., Debtor'
update Participant 
	set Name='Jennifer J Hendricks'
	where id = 31371357 and Name='Jennifer J Hendricks, Debtor'
update Participant 
	set Name='Energy Partners, Ltd.'
	where id = 31435422 and Name='Energy Partners, Ltd., Debtor'
update Participant 
	set Name='Signature Technologies, Inc.'
	where id = 34865838 and Name='Signature Technologies, Inc., Debtor'
update Participant 
	set Name='James C. Giles'
	where id = 39923915 and Name='James C. Giles, Debtor'
update Participant 
	set Name='OHC/Park Manor, Ltd.'
	where id = 42241207 and Name='OHC/Park Manor, Ltd., Debtor'
update Participant 
	set Name='Jimmy David Cluck'
	where id = 42387356 and Name='Jimmy David Cluck, Debtor'
update Participant 
	set Name='Lionheart Company, Inc.'
	where id = 44352353 and Name='Lionheart Company, Inc., Debtor'
update Participant 
	set Name='NCFO Building I Ltd.', ParticipantType = 'Debtor In Possession'
	where id = 45819856 and Name='NCFO Building I Ltd., Debtor-in-Possession'
update Participant 
	set Name='Jacqueline Raye Burnett'
	where id = 47907987 and Name='Jacqueline Raye Burnett, Debtor'
update Participant 
	set Name='Thaddeus A. Lumar'
	where id = 48826791 and Name='Thaddeus A. Lumar, Debtor'
update Participant 
	set Name='Randy Ford Taub'
	where id = 51531555 and Name='Randy Ford Taub, Debtor'
update Participant 
	set Name='Gunler Real Estate, Inc.'
	where id = 51531870 and Name='Gunler Real Estate, Inc., Debtor'
update Participant 
	set Name='Gunler Foods, Inc.'
	where id = 51531944 and Name='Gunler Foods, Inc., Debtor'
update Participant 
	set Name='Cynthia Lou Nowlin'
	where id = 53104072 and Name='Cynthia Lou Nowlin, Debtor'
update Participant 
	set Name='Andrews County Waste Disposal, LLC'
	where id = 57730676 and Name='Andrews County Waste Disposal, LLC, Debtor'
