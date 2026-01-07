
select Name, Id, EmailAddress, SignatureEmail
from Attorney
where Id in ( 93619526, 72407335, 5006, 5010, 5009, 
			  5016, 15761746, 5011, 5019, 5007, 
			  105797692, 5005, 5013, 105923818
			)
order by Name

/* 

-- From Production Backup 7/20/2018:

Anthony Peregoy	93619526	aperegoy@mvbalaw.com	aperegoy@mvbalaw.com
Connor Buchanan	72407335	connor.buchanan@mvbalaw.com	connor.buchanan@mvbalaw.com
Craig Morgan	5006	Craig.Morgan@mvbalaw.com	Craig.Morgan@mvbalaw.com
Gilbert Bragg	5010	Gilbert.Bragg@mvbalaw.com	Gilbert.Bragg@mvbalaw.com
Harvey Allen	5009	Harvey.Allen@mvbalaw.com	Harvey.Allen@mvbalaw.com
John O'Connell	5016	joconnell@mvbalaw.com	joconnell@mvbalaw.com
Keith Treadway	15761746	keith.treadway@mvbalaw.com	keith.treadway@mvbalaw.com
Lee Gordon	5011	lgordon@mvbalaw.com	lbgordon@mvbalaw.com
Mary Vaughn	5019	lvaughn@mvbalaw.com	lvaughn@mvbalaw.com
Matthew Tepper	5007	Matthew.Tepper@mvbalaw.com	Matthew.Tepper@mvbalaw.com
Michael Parker	105797692	mparker@mvbalaw.com	mparker@mvbalaw.com
Noe Reyes	5005	Noe.Reyes@mvbalaw.com	Noe.Reyes@mvbalaw.com
Robert Meyers	5013	Robert.Meyers@mvbalaw.com	Robert.Meyers@mvbalaw.com
Tara LeDay	105923818	tleday@mvbalaw.com	NULL
*/

update Attorney set SignatureEmail = 'apperegoy@mvbalaw.com' where id = 93619526 and Name = 'Anthony Peregoy'
update Attorney set SignatureEmail = 'cpbuchanan@mvbalaw.com' where id = 72407335 and Name = 'Connor Buchanan'
update Attorney set SignatureEmail = 'cmmorgan@mvbalaw.com' where id = 5006 and Name = 'Craig Morgan'
update Attorney set SignatureEmail = 'gtbragg@mvbalaw.com' where id = 5010 and Name = 'Gilbert Bragg'
update Attorney set SignatureEmail = 'hmallen@mvbalaw.com' where id = 5009 and Name = 'Harvey Allen'
update Attorney set SignatureEmail = 'jjoconnell@mvbalaw.com' where id = 5016 and Name = 'John O''Connell'
update Attorney set SignatureEmail = 'katreadway@mvbalaw.com' where id = 15761746 and Name = 'Keith Treadway'
update Attorney set SignatureEmail = 'lgordon@mvbalaw.com' where id = 5011 and Name = 'Lee Gordon'
update Attorney set SignatureEmail = 'mevaughn@mvbalaw.com' where id = 5019 and Name = 'Mary Vaughn'
update Attorney set SignatureEmail = 'mmtepper@mvbalaw.com' where id = 5007 and Name = 'Matthew Tepper'
update Attorney set SignatureEmail = 'mlparker@mvbalaw.com' where id = 105797692 and Name = 'Michael Parker'
update Attorney set SignatureEmail = 'nmreyes@mvbalaw.com' where id = 5005 and Name = 'Noe Reyes'
update Attorney set SignatureEmail = 'rlmeyers@mvbalaw.com' where id = 5013 and Name = 'Robert Meyers'
update Attorney set SignatureEmail = 'tleday@mvbalaw.com' where id = 105923818 and Name = 'Tara LeDay'

