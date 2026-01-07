

declare @attorneyCount int

select @attorneyCount = COUNT(*)
from FederalAttorney

if (@attorneyCount = 0)
begin


-- excel conversion: ="insert into FederalAttorney (Id, District, Division, Street, City, County, State_id, ZipCode) values ( "&B2&", '"&A2&"','"&C2&"','"&D2&"','"&E2&"','"&F2&"','tx','"&G2&"' )"

insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 1, 'Northern','Abilene','1205 Texas Avenue, Suite 700','Lubbock','Lubbock','tx','79401' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 2, 'Northern','Amarillo','500 South Taylor Street, Suite 300, Lobby Box 238','Amarillo','Potter','tx','79101' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 3, 'Northern','Dallas','1100 Commerce Street, Suite 300','Dallas','Dallas','tx','75242' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 4, 'Northern','Fort Worth','801 Cherry Street, Suite 1700','Fort Worth','Tarrant','tx','76102' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 5, 'Northern','Lubbock','1205 Texas Avenue, Suite 700','Lubbock','Lubbock','tx','79401' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 6, 'Northern','San Angelo','1205 Texas Avenue, Suite 700','Lubbock','Lubbock','tx','79401' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 7, 'Northern','Wichita Falls','1205 Texas Avenue, Suite 700','Lubbock','Lubbock','tx','79401' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 8, 'Southern','Houston','919 Milam Street, Suite 1500','Houston','Harris','tx','77002' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 9, 'Southern','Galveston','919 Milam Street, Suite 1500','Houston','Harris','tx','77002' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 10, 'Southern','Laredo','1501 Matamoros Street','Laredo','Webb','tx','78042' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 11, 'Southern','McAllen','1701 West Highway 83','McAllen','Hidalgo','tx','78501' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 12, 'Southern','Brownsville','1036 East Levee Street','Brownsville','Cameron','tx','78520' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 13, 'Southern','Corpus Christi','606 N. Carancahua Street, Suite 1400','Corpus Christi','Nueces','tx','78042' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 14, 'Southern','Victoria','919 Milam Street, Suite 1500','Houston','Harris','tx','77002' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 15, 'Eastern','Beaumont','350 Magnolia Avenue, Suite 150','Beaumont','Jefferson','tx','77701' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 16, 'Eastern','Lufkin','415 South First Street, Suite 201','Lufkin','Angelina','tx','75901' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 17, 'Eastern','Marshall','110 North College, Suite 700','Tyler','Smith','tx','75702' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 18, 'Eastern','Sherman','1800 Teague Drive, Suite 500','Sherman','Grayson','tx','75090' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 19, 'Eastern','Texarkana','110 North College, Suite 700','Tyler','Smith','tx','75702' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 20, 'Eastern','Plano','101 E. Park Blvd., Suite 500','Plano','Collin','tx','75074' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 21, 'Eastern','Tyler','110 North College, Suite 700','Tyler','Smith','tx','75702' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 22, 'Western','Alpine','2500 N. Highway 118, Suite 200','Alpine','Brewster','tx','79830' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 23, 'Western','Austin','816 Congress Avenue, Suite 1000','Austin','Travis','tx','78701' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 24, 'Western','Del Rio','111 East Broadway, Room A306','Del Rio','Val Verde','tx','78840' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 25, 'Western','El Paso','700 E. San Antonio, Suite 200','El Paso','El Paso','tx','79901' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 26, 'Western','Midland','400 West Illinois Street, Suite 1200','Midland','Midland','tx','79701' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 27, 'Western','Pecos','410 S. Cedar, Room 255','Pecos','Reeves','tx','79772' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 28, 'Western','San Antonio','601 NW Loop 410, Suite 600','San Antonio','Bexar','tx','78216' )
insert into FederalAttorney (Id, District, Division, Street, City, County, State, ZipCode) values ( 29, 'Western','Waco','800 Franklin Avenue, Suite 280','Waco','McLennan','tx','76701' )

-- excel conversion: ="update County set FederalAttorney_id = (select Id from FederalAttorney where Division = '"&C2&"') where EnterpriseId = "&A2

update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Tyler') where EnterpriseId = 001
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 002
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lufkin') where EnterpriseId = 003
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 004
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Wichita Falls') where EnterpriseId = 005
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 006
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 007
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 008
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 009
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 010
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 011
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Wichita Falls') where EnterpriseId = 012
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 013
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 014
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 015
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 016
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 017
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 018
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Texarkana') where EnterpriseId = 019
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 020
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 021
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 022
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 023
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 024
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Angelo') where EnterpriseId = 025
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 026
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 027
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 028
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 029
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Abilene') where EnterpriseId = 030
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 031
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Marshall') where EnterpriseId = 032
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 033
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Marshall') where EnterpriseId = 034
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 035
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 036
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Tyler') where EnterpriseId = 037
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 038
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Wichita Falls') where EnterpriseId = 039
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 040
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Angelo') where EnterpriseId = 041
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Angelo') where EnterpriseId = 042
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Sherman') where EnterpriseId = 043
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 044
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 045
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 046
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Fort Worth') where EnterpriseId = 047
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Angelo') where EnterpriseId = 048
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Sherman') where EnterpriseId = 049
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 050
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Wichita Falls') where EnterpriseId = 051
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 052
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Angelo') where EnterpriseId = 053
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 054
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 055
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 056
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Dallas') where EnterpriseId = 057
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 058
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 059
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Sherman') where EnterpriseId = 060
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Sherman') where EnterpriseId = 061
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 062
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 063
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 064
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 065
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 066
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Abilene') where EnterpriseId = 067
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 068
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 069
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Dallas') where EnterpriseId = 070
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 071
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Fort Worth') where EnterpriseId = 072
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 073
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Sherman') where EnterpriseId = 074
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 075
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Abilene') where EnterpriseId = 076
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 077
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Wichita Falls') where EnterpriseId = 078
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 079
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Texarkana') where EnterpriseId = 080
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 081
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 082
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 083
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 084
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 085
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 086
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Angelo') where EnterpriseId = 087
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 088
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 089
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 090
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Sherman') where EnterpriseId = 091
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Tyler') where EnterpriseId = 092
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 093
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 094
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 095
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 096
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 097
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 098
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Wichita Falls') where EnterpriseId = 099
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Beaumont') where EnterpriseId = 100
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 101
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Marshall') where EnterpriseId = 102
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 103
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Abilene') where EnterpriseId = 104
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 105
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 106
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Tyler') where EnterpriseId = 107
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 108
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 109
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 110
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Fort Worth') where EnterpriseId = 111
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Sherman') where EnterpriseId = 112
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lufkin') where EnterpriseId = 113
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Abilene') where EnterpriseId = 114
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 115
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Dallas') where EnterpriseId = 116
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 117
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Angelo') where EnterpriseId = 118
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Fort Worth') where EnterpriseId = 119
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 120
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Beaumont') where EnterpriseId = 121
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 122
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Beaumont') where EnterpriseId = 123
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 124
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 125
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Dallas') where EnterpriseId = 126
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Abilene') where EnterpriseId = 127
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 128
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Dallas') where EnterpriseId = 129
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 130
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 131
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 132
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 133
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 134
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Wichita Falls') where EnterpriseId = 135
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 136
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 137
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Wichita Falls') where EnterpriseId = 138
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 139
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Sherman') where EnterpriseId = 140
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 141
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 142
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 143
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 144
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 145
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Beaumont') where EnterpriseId = 146
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 147
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 148
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 149
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 150
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 151
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 152
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 153
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 154
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Marshall') where EnterpriseId = 155
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 156
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 157
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 158
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 159
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 160
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 161
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 162
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 163
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Angelo') where EnterpriseId = 164
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 165
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 166
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Angelo') where EnterpriseId = 167
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Abilene') where EnterpriseId = 168
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Wichita Falls') where EnterpriseId = 169
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 170
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 171
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Marshall') where EnterpriseId = 172
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 173
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lufkin') where EnterpriseId = 174
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Dallas') where EnterpriseId = 175
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Beaumont') where EnterpriseId = 176
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Abilene') where EnterpriseId = 177
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 178
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 179
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 180
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Beaumont') where EnterpriseId = 181
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Fort Worth') where EnterpriseId = 182
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Tyler') where EnterpriseId = 183
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Fort Worth') where EnterpriseId = 184
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 185
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 186
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lufkin') where EnterpriseId = 187
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 188
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 189
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Tyler') where EnterpriseId = 190
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 191
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Angelo') where EnterpriseId = 192
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 193
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Texarkana') where EnterpriseId = 194
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 195
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 196
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 197
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 198
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Dallas') where EnterpriseId = 199
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Angelo') where EnterpriseId = 200
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Tyler') where EnterpriseId = 201
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lufkin') where EnterpriseId = 202
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lufkin') where EnterpriseId = 203
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 204
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 205
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 206
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Angelo') where EnterpriseId = 207
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 208
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Abilene') where EnterpriseId = 209
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lufkin') where EnterpriseId = 210
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 211
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Tyler') where EnterpriseId = 212
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Fort Worth') where EnterpriseId = 213
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 214
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Abilene') where EnterpriseId = 215
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Angelo') where EnterpriseId = 216
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Abilene') where EnterpriseId = 217
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Angelo') where EnterpriseId = 218
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 219
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Fort Worth') where EnterpriseId = 220
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Abilene') where EnterpriseId = 221
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 222
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 223
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Abilene') where EnterpriseId = 224
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Texarkana') where EnterpriseId = 225
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Angelo') where EnterpriseId = 226
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 227
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lufkin') where EnterpriseId = 228
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lufkin') where EnterpriseId = 229
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Marshall') where EnterpriseId = 230
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 231
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 232
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 233
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Tyler') where EnterpriseId = 234
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 235
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 236
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 237
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 238
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 239
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 240
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 241
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Amarillo') where EnterpriseId = 242
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Wichita Falls') where EnterpriseId = 243
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Wichita Falls') where EnterpriseId = 244
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 245
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 246
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 247
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 248
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Fort Worth') where EnterpriseId = 249
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Tyler') where EnterpriseId = 250
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Lubbock') where EnterpriseId = 251
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Wichita Falls') where EnterpriseId = 252
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'Houston') where EnterpriseId = 253
update County set FederalAttorney_id = (select Id from FederalAttorney where Division = 'San Antonio') where EnterpriseId = 254

end