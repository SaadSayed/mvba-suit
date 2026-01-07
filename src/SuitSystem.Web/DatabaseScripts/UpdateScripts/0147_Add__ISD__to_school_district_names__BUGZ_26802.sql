update
	SchoolDistrict
set Name = Name+' ISD'
where Name not like '%ISD'
