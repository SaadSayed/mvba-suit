IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='SchoolDistrict'
)
	begin
	CREATE TABLE [dbo].[SchoolDistrict](
		[Id] [int] NOT NULL,
		[Number] [nvarchar](255) NOT NULL,
		[Name] [nvarchar](255) NOT NULL,
		[County_Id] [int] NOT NULL,
		[Comments] [nvarchar](4000) NULL,

		PRIMARY KEY NONCLUSTERED 
		(
			[Id] ASC
		)
	) ON [PRIMARY]

	ALTER TABLE [dbo].[SchoolDistrict]  WITH CHECK ADD  CONSTRAINT [FK_SchoolDistrictCountyId] FOREIGN KEY([County_id])
	REFERENCES [dbo].[County] ([Id])

	ALTER TABLE [dbo].[SchoolDistrict] CHECK CONSTRAINT [FK_SchoolDistrictCountyId]

insert into SchoolDistrict select 1, '001-902', 'Cayuga', 2002, null
insert into SchoolDistrict select 2, '001-903', 'Elkhart', 2002, null
insert into SchoolDistrict select 3, '001-904', 'Frankston', 2002, null
insert into SchoolDistrict select 4, '001-906', 'Neches', 2002, null
insert into SchoolDistrict select 5, '001-907', 'Palestine', 2002, null
insert into SchoolDistrict select 6, '001-908', 'Westwood', 2002, null
insert into SchoolDistrict select 7, '001-909', 'Slocum', 2002, null
insert into SchoolDistrict select 8, '002-901', 'Andrews', 2113, null
insert into SchoolDistrict select 9, '003-902', 'Hudson', 2180, null
insert into SchoolDistrict select 10, '003-903', 'Lufkin', 2180, null
insert into SchoolDistrict select 11, '003-904', 'Huntington', 2180, null
insert into SchoolDistrict select 12, '003-905', 'Diboll', 2180, null
insert into SchoolDistrict select 13, '003-906', 'Zavalla', 2180, null
insert into SchoolDistrict select 14, '003-907', 'Central', 2180, null
insert into SchoolDistrict select 15, '004-901', 'Aransas County', 2191, null
insert into SchoolDistrict select 16, '005-901', 'Archer City', 2202, null
insert into SchoolDistrict select 17, '005-902', 'Holliday', 2202, null
insert into SchoolDistrict select 18, '005-904', 'Windthorst', 2202, null
insert into SchoolDistrict select 19, '006-902', 'Claude', 2213, null
insert into SchoolDistrict select 20, '007-901', 'Charlotte', 2224, null
insert into SchoolDistrict select 21, '007-902', 'Jourdanton', 2224, null
insert into SchoolDistrict select 22, '007-904', 'Lytle', 2224, null
insert into SchoolDistrict select 23, '007-905', 'Pleasanton', 2224, null
insert into SchoolDistrict select 24, '007-906', 'Poteet', 2224, null
insert into SchoolDistrict select 25, '008-901', 'Bellville', 2235, null
insert into SchoolDistrict select 26, '008-902', 'Sealy', 2235, null
insert into SchoolDistrict select 27, '008-903', 'Brazos', 2235, null
insert into SchoolDistrict select 28, '009-901', 'Muleshoe', 2246, null
insert into SchoolDistrict select 29, '010-901', 'Medina', 2003, null
insert into SchoolDistrict select 30, '010-902', 'Bandera', 2003, null
insert into SchoolDistrict select 31, '011-901', 'Bastrop', 2014, null
insert into SchoolDistrict select 32, '011-902', 'Elgin', 2014, null
insert into SchoolDistrict select 33, '011-904', 'Smithville', 2014, null
insert into SchoolDistrict select 34, '011-905', 'McDade', 2014, null
insert into SchoolDistrict select 35, '012-901', 'Seymour', 2025, null
insert into SchoolDistrict select 36, '013-901', 'Beeville', 2036, null
insert into SchoolDistrict select 37, '013-902', 'Pawnee', 2036, null
insert into SchoolDistrict select 38, '013-903', 'Pettus', 2036, null
insert into SchoolDistrict select 39, '013-905', 'Skidmore-Tynan', 2036, null
insert into SchoolDistrict select 40, '014-901', 'Academy', 2047, null
insert into SchoolDistrict select 41, '014-902', 'Bartlett', 2047, null
insert into SchoolDistrict select 42, '014-903', 'Belton', 2047, null
insert into SchoolDistrict select 43, '014-905', 'Holland', 2047, null
insert into SchoolDistrict select 44, '014-906', 'Killeen', 2047, null
insert into SchoolDistrict select 45, '014-907', 'Rogers', 2047, null
insert into SchoolDistrict select 46, '014-908', 'Salado', 2047, null
insert into SchoolDistrict select 47, '014-909', 'Temple', 2047, null
insert into SchoolDistrict select 48, '014-910', 'Troy', 2047, null
insert into SchoolDistrict select 49, '015-901', 'Alamo Heights', 2058, null
insert into SchoolDistrict select 50, '015-904', 'Harlandale', 2058, null
insert into SchoolDistrict select 51, '015-905', 'Edgewood', 2058, null
insert into SchoolDistrict select 52, '015-907', 'San Antonio', 2058, null
insert into SchoolDistrict select 53, '015-908', 'South San Antonio', 2058, null
insert into SchoolDistrict select 54, '015-909', 'Somerset', 2058, null
insert into SchoolDistrict select 55, '015-910', 'Northeast', 2058, null
insert into SchoolDistrict select 56, '015-911', 'East Central', 2058, null
insert into SchoolDistrict select 57, '015-912', 'Southwest', 2058, null
insert into SchoolDistrict select 58, '015-915', 'Northside', 2058, null
insert into SchoolDistrict select 59, '015-916', 'Judson', 2058, null
insert into SchoolDistrict select 60, '015-917', 'Southside', 2058, null
insert into SchoolDistrict select 61, '016-901', 'Johnson City', 2069, null
insert into SchoolDistrict select 62, '016-902', 'Blanco', 2069, null
insert into SchoolDistrict select 63, '017-901', 'Borden County', 2080, null
insert into SchoolDistrict select 64, '018-901', 'Clifton', 2091, null
insert into SchoolDistrict select 65, '018-902', 'Meridian', 2091, null
insert into SchoolDistrict select 66, '018-903', 'Morgan', 2091, null
insert into SchoolDistrict select 67, '018-904', 'Valley Mills', 2091, null
insert into SchoolDistrict select 68, '018-905', 'Walnut Springs', 2091, null
insert into SchoolDistrict select 69, '018-906', 'Iredell', 2091, null
insert into SchoolDistrict select 70, '018-907', 'Kopperl', 2091, null
insert into SchoolDistrict select 71, '018-908', 'Cranfills Gap', 2091, null
insert into SchoolDistrict select 72, '019-901', 'DeKalb', 2102, null
insert into SchoolDistrict select 73, '019-902', 'Hooks', 2102, null
insert into SchoolDistrict select 74, '019-903', 'Maud', 2102, null
insert into SchoolDistrict select 75, '019-905', 'New Boston', 2102, null
insert into SchoolDistrict select 76, '019-906', 'Redwater', 2102, null
insert into SchoolDistrict select 77, '019-907', 'Texarkana', 2102, null
insert into SchoolDistrict select 78, '019-908', 'Liberty-Eylau', 2102, null
insert into SchoolDistrict select 79, '019-909', 'Simms', 2102, null
insert into SchoolDistrict select 80, '019-910', 'Malta', 2102, null
insert into SchoolDistrict select 81, '019-911', 'Red Lick', 2102, null
insert into SchoolDistrict select 82, '019-912', 'Pleasant Grove', 2102, null
insert into SchoolDistrict select 83, '019-913', 'Hubbard', 2102, null
insert into SchoolDistrict select 84, '019-914', 'Leary', 2102, null
insert into SchoolDistrict select 85, '020-901', 'Alvin', 2114, null
insert into SchoolDistrict select 86, '020-902', 'Angleton', 2114, null
insert into SchoolDistrict select 87, '020-904', 'Danbury', 2114, null
insert into SchoolDistrict select 88, '020-905', 'Brazosport', 2114, null
insert into SchoolDistrict select 89, '020-906', 'Sweeny', 2114, null
insert into SchoolDistrict select 90, '020-907', 'Columbia-Brazoria', 2114, null
insert into SchoolDistrict select 91, '020-908', 'Pearland', 2114, null
insert into SchoolDistrict select 92, '020-910', 'Damon', 2114, null
insert into SchoolDistrict select 93, '021-901', 'College Station', 2125, null
insert into SchoolDistrict select 94, '021-902', 'Bryan', 2125, null
insert into SchoolDistrict select 95, '022-004', 'Terlingua CSD', 2136, null
insert into SchoolDistrict select 96, '022-901', 'Alpine', 2136, null
insert into SchoolDistrict select 97, '022-902', 'Marathon', 2136, null
insert into SchoolDistrict select 98, '022-903', 'San Vincente', 2136, null
insert into SchoolDistrict select 99, '023-902', 'Silverton', 2147, null
insert into SchoolDistrict select 100, '024-901', 'Brooks County', 2158, null
insert into SchoolDistrict select 101, '025-901', 'Bangs', 2169, null
insert into SchoolDistrict select 102, '025-902', 'Brownwood', 2169, null
insert into SchoolDistrict select 103, '025-904', 'Blanket', 2169, null
insert into SchoolDistrict select 104, '025-905', 'May', 2169, null
insert into SchoolDistrict select 105, '025-906', 'Zephyr', 2169, null
insert into SchoolDistrict select 106, '025-908', 'Brookesmith', 2169, null
insert into SchoolDistrict select 107, '025-909', 'Early', 2169, null
insert into SchoolDistrict select 108, '026-901', 'Caldwell', 2176, null
insert into SchoolDistrict select 109, '026-902', 'Somerville', 2176, null
insert into SchoolDistrict select 110, '026-903', 'Snook', 2176, null
insert into SchoolDistrict select 111, '027-903', 'Burnet', 2177, null
insert into SchoolDistrict select 112, '027-904', 'Marble Falls', 2177, null
insert into SchoolDistrict select 113, '028-902', 'Lockhart', 2178, null
insert into SchoolDistrict select 114, '028-903', 'Luling', 2178, null
insert into SchoolDistrict select 115, '028-906', 'Prairie Lea', 2178, null
insert into SchoolDistrict select 116, '029-901', 'Calhoun County', 2179, null
insert into SchoolDistrict select 117, '030-901', 'Cross Plains', 2181, null
insert into SchoolDistrict select 118, '030-902', 'Clyde', 2181, null
insert into SchoolDistrict select 119, '030-903', 'Baird', 2181, null
insert into SchoolDistrict select 120, '030-906', 'Eula', 2181, null
insert into SchoolDistrict select 121, '031-901', 'Brownsville', 2182, null
insert into SchoolDistrict select 122, '031-903', 'Harlingen', 2182, null
insert into SchoolDistrict select 123, '031-905', 'La Feria', 2182, null
insert into SchoolDistrict select 124, '031-906', 'Los Fresnos', 2182, null
insert into SchoolDistrict select 125, '031-909', 'Point Isabel', 2182, null
insert into SchoolDistrict select 126, '031-911', 'Rio Hondo', 2182, null
insert into SchoolDistrict select 127, '031-912', 'San Benito', 2182, null
insert into SchoolDistrict select 128, '031-913', 'Santa Maria', 2182, null
insert into SchoolDistrict select 129, '031-914', 'Santa Rosa', 2182, null
insert into SchoolDistrict select 130, '031-916', 'South Texas', 2180, null
insert into SchoolDistrict select 131, '032-902', 'Pittsburg', 2183, null
insert into SchoolDistrict select 132, '033-901', 'Groom', 2184, null
insert into SchoolDistrict select 133, '033-902', 'Panhandle', 2184, null
insert into SchoolDistrict select 134, '033-904', 'White Deer', 2184, null
insert into SchoolDistrict select 135, '034-901', 'Atlanta', 2185, null
insert into SchoolDistrict select 136, '034-902', 'Avinger', 2185, null
insert into SchoolDistrict select 137, '034-903', 'Hughes Springs', 2185, null
insert into SchoolDistrict select 138, '034-905', 'Linden-Kildare', 2185, null
insert into SchoolDistrict select 139, '034-906', 'McLeod', 2185, null
insert into SchoolDistrict select 140, '034-907', 'Queen City', 2185, null
insert into SchoolDistrict select 141, '034-908', 'Marietta', 2185, null
insert into SchoolDistrict select 142, '034-909', 'Bloomburg', 2185, null
insert into SchoolDistrict select 143, '035-901', 'Dimmitt', 2186, null
insert into SchoolDistrict select 144, '035-902', 'Hart', 2186, null
insert into SchoolDistrict select 145, '035-903', 'Nazareth', 2186, null
insert into SchoolDistrict select 146, '036-901', 'Anahuac', 2187, null
insert into SchoolDistrict select 147, '036-902', 'Barbers Hill', 2187, null
insert into SchoolDistrict select 148, '036-903', 'East Chambers', 2187, null
insert into SchoolDistrict select 149, '037-901', 'Alto', 2188, null
insert into SchoolDistrict select 150, '037-904', 'Jacksonville', 2188, null
insert into SchoolDistrict select 151, '037-907', 'Rusk', 2188, null
insert into SchoolDistrict select 152, '037-908', 'New Summerfield', 2188, null
insert into SchoolDistrict select 153, '037-909', 'Wells', 2188, null
insert into SchoolDistrict select 154, '038-901', 'Childress', 2189, null
insert into SchoolDistrict select 155, '039-901', 'Byers', 2190, null
insert into SchoolDistrict select 156, '039-902', 'Henrietta', 2190, null
insert into SchoolDistrict select 157, '039-903', 'Petrolia', 2190, null
insert into SchoolDistrict select 158, '039-904', 'Bellevue', 2190, null
insert into SchoolDistrict select 159, '039-905', 'Midway', 2190, null
insert into SchoolDistrict select 160, '040-901', 'Morton', 2192, null
insert into SchoolDistrict select 161, '040-902', 'Whiteface-Bledsoe', 2192, null
insert into SchoolDistrict select 162, '041-901', 'Bronte', 2193, null
insert into SchoolDistrict select 163, '041-902', 'Robert Lee', 2193, null
insert into SchoolDistrict select 164, '042-901', 'Coleman', 2194, null
insert into SchoolDistrict select 165, '042-903', 'Santa Anna', 2194, null
insert into SchoolDistrict select 166, '042-905', 'Panther Creek', 2194, null
insert into SchoolDistrict select 167, '042-906', 'Novice', 2194, null
insert into SchoolDistrict select 168, '043-901', 'Allen', 2195, null
insert into SchoolDistrict select 169, '043-902', 'Anna', 2195, null
insert into SchoolDistrict select 170, '043-903', 'Celina', 2195, null
insert into SchoolDistrict select 171, '043-904', 'Farmersville', 2195, null
insert into SchoolDistrict select 172, '043-905', 'Frisco', 2195, null
insert into SchoolDistrict select 173, '043-907', 'McKinney', 2195, null
insert into SchoolDistrict select 174, '043-908', 'Melissa', 2195, null
insert into SchoolDistrict select 175, '043-910', 'Plano', 2195, null
insert into SchoolDistrict select 176, '043-911', 'Princeton', 2195, null
insert into SchoolDistrict select 177, '043-912', 'Prosper', 2195, null
insert into SchoolDistrict select 178, '043-914', 'Wylie', 2195, null
insert into SchoolDistrict select 179, '043-917', 'Blue Ridge', 2195, null
insert into SchoolDistrict select 180, '043-918', 'Community', 2195, null
insert into SchoolDistrict select 181, '043-919', 'Lovejoy', 2195, null
insert into SchoolDistrict select 182, '044-902', 'Wellington', 2196, null
insert into SchoolDistrict select 183, '044-904', 'Samnorwood', 2196, null
insert into SchoolDistrict select 184, '045-902', 'Columbus', 2197, null
insert into SchoolDistrict select 185, '045-903', 'Rice', 2197, null
insert into SchoolDistrict select 186, '045-905', 'Weimar', 2197, null
insert into SchoolDistrict select 187, '046-901', 'New Braunfels', 2198, null
insert into SchoolDistrict select 188, '046-902', 'Comal', 2198, null
insert into SchoolDistrict select 189, '047-901', 'Comanche', 2199, null
insert into SchoolDistrict select 190, '047-902', 'DeLeon', 2199, null
insert into SchoolDistrict select 191, '047-903', 'Gustine', 2199, null
insert into SchoolDistrict select 192, '047-905', 'Sidney', 2199, null
insert into SchoolDistrict select 193, '048-901', 'Eden', 2200, null
insert into SchoolDistrict select 194, '048-903', 'Paint Rock', 2200, null
insert into SchoolDistrict select 195, '049-901', 'Gainesville', 2201, null
insert into SchoolDistrict select 196, '049-902', 'Muenster', 2201, null
insert into SchoolDistrict select 197, '049-903', 'Valley View', 2201, null
insert into SchoolDistrict select 198, '049-905', 'Callisburg', 2201, null
insert into SchoolDistrict select 199, '049-906', 'Era', 2201, null
insert into SchoolDistrict select 200, '049-907', 'Lindsay', 2201, null
insert into SchoolDistrict select 201, '049-908', 'Walnut Bend', 2201, null
insert into SchoolDistrict select 202, '049-909', 'Sivells Bend', 2201, null
insert into SchoolDistrict select 203, '050-901', 'Evant', 2203, null
insert into SchoolDistrict select 204, '050-902', 'Gatesville', 2203, null
insert into SchoolDistrict select 205, '050-904', 'Oglesby', 2203, null
insert into SchoolDistrict select 206, '050-909', 'Jonesboro', 2203, null
insert into SchoolDistrict select 207, '050-910', 'Copperas Cove', 2203, null
insert into SchoolDistrict select 208, '051-901', 'Paducah', 2204, null
insert into SchoolDistrict select 209, '052-901', 'Crane', 2205, null
insert into SchoolDistrict select 210, '053-001', 'Crockett County', 2206, null
insert into SchoolDistrict select 211, '054-901', 'Crosbyton', 2207, null
insert into SchoolDistrict select 212, '054-902', 'Lorenzo', 2207, null
insert into SchoolDistrict select 213, '054-903', 'Ralls', 2207, null
insert into SchoolDistrict select 214, '055-901', 'Culberson-Allamore', 2208, null
insert into SchoolDistrict select 215, '056-901', 'Dalhart', 2209, null
insert into SchoolDistrict select 216, '056-902', 'Texline', 2209, null
insert into SchoolDistrict select 217, '057-903', 'Carrollton-Farmers Branch', 2210, null
insert into SchoolDistrict select 218, '057-904', 'Cedar Hill', 2210, null
insert into SchoolDistrict select 219, '057-905', 'Dallas', 2210, null
insert into SchoolDistrict select 220, '057-906', 'DeSoto', 2210, null
insert into SchoolDistrict select 221, '057-907', 'Duncanville', 2210, null
insert into SchoolDistrict select 222, '057-909', 'Garland', 2210, null
insert into SchoolDistrict select 223, '057-910', 'Grand Prairie', 2210, null
insert into SchoolDistrict select 224, '057-911', 'Highland Park', 2210, null
insert into SchoolDistrict select 225, '057-912', 'Irving', 2210, null
insert into SchoolDistrict select 226, '057-913', 'Lancaster', 2210, null
insert into SchoolDistrict select 227, '057-914', 'Mesquite', 2210, null
insert into SchoolDistrict select 228, '057-916', 'Richardson', 2210, null
insert into SchoolDistrict select 229, '057-919', 'Sunnyvale', 2210, null
insert into SchoolDistrict select 230, '057-922', 'Coppell', 2210, null
insert into SchoolDistrict select 231, '058-902', 'Dawson', 2211, null
insert into SchoolDistrict select 232, '058-905', 'Klondike', 2211, null
insert into SchoolDistrict select 233, '058-906', 'Lamesa', 2211, null
insert into SchoolDistrict select 234, '058-909', 'Sands', 2211, null
insert into SchoolDistrict select 235, '059-901', 'Hereford', 2212, null
insert into SchoolDistrict select 236, '059-902', 'Walcott', 2212, null
insert into SchoolDistrict select 237, '060-902', 'Cooper', 2214, null
insert into SchoolDistrict select 238, '060-914', 'Fannindel', 2214, null
insert into SchoolDistrict select 239, '061-901', 'Denton', 2215, null
insert into SchoolDistrict select 240, '061-902', 'Lewisville', 2215, null
insert into SchoolDistrict select 241, '061-903', 'Pilot Point', 2215, null
insert into SchoolDistrict select 242, '061-905', 'Krum', 2215, null
insert into SchoolDistrict select 243, '061-906', 'Ponder', 2215, null
insert into SchoolDistrict select 244, '061-907', 'Aubrey', 2215, null
insert into SchoolDistrict select 245, '061-908', 'Sanger', 2215, null
insert into SchoolDistrict select 246, '061-910', 'Argyle', 2215, null
insert into SchoolDistrict select 247, '061-911', 'Northwest', 2215, null
insert into SchoolDistrict select 248, '061-912', 'Lake Dallas', 2215, null
insert into SchoolDistrict select 249, '061-914', 'Little Elm', 2215, null
insert into SchoolDistrict select 250, '062-901', 'Cuero', 2216, null
insert into SchoolDistrict select 251, '062-902', 'Nordheim', 2216, null
insert into SchoolDistrict select 252, '062-903', 'Yoakum', 2216, null
insert into SchoolDistrict select 253, '062-904', 'Yorktown', 2216, null
insert into SchoolDistrict select 254, '062-905', 'Westhoff', 2216, null
insert into SchoolDistrict select 255, '062-906', 'Meyersville', 2216, null
insert into SchoolDistrict select 256, '063-903', 'Spur', 2217, null
insert into SchoolDistrict select 257, '063-906', 'Patton Springs', 2217, null
insert into SchoolDistrict select 258, '064-903', 'Carrizo Springs', 2218, null
insert into SchoolDistrict select 259, '065-901', 'Clarendon', 2219, null
insert into SchoolDistrict select 260, '065-902', 'Hedley', 2219, null
insert into SchoolDistrict select 261, '066-005', 'Ramirez CSD', 2220, null
insert into SchoolDistrict select 262, '066-901', 'Benavides', 2220, null
insert into SchoolDistrict select 263, '066-902', 'San Diego', 2220, null
insert into SchoolDistrict select 264, '066-903', 'Freer', 2220, null
insert into SchoolDistrict select 265, '067-902', 'Cisco', 2221, null
insert into SchoolDistrict select 266, '067-903', 'Eastland', 2221, null
insert into SchoolDistrict select 267, '067-904', 'Gorman', 2221, null
insert into SchoolDistrict select 268, '067-907', 'Ranger', 2221, null
insert into SchoolDistrict select 269, '067-908', 'Rising Star', 2221, null
insert into SchoolDistrict select 270, '068-901', 'Ector County', 2222, null
insert into SchoolDistrict select 271, '069-901', 'Rocksprings', 2223, null
insert into SchoolDistrict select 272, '069-902', 'Nueces Canyon', 2223, null
insert into SchoolDistrict select 273, '070-901', 'Avalon', 2226, null
insert into SchoolDistrict select 274, '070-903', 'Ennis', 2226, null
insert into SchoolDistrict select 275, '070-905', 'Ferris', 2226, null
insert into SchoolDistrict select 276, '070-907', 'Italy', 2226, null
insert into SchoolDistrict select 277, '070-908', 'Midlothian', 2226, null
insert into SchoolDistrict select 278, '070-909', 'Milford', 2226, null
insert into SchoolDistrict select 279, '070-910', 'Palmer', 2226, null
insert into SchoolDistrict select 280, '070-911', 'Red Oak', 2226, null
insert into SchoolDistrict select 281, '070-912', 'Waxahachie', 2226, null
insert into SchoolDistrict select 282, '070-915', 'Maypearl', 2226, null
insert into SchoolDistrict select 283, '071-901', 'Clint', 2225, null
insert into SchoolDistrict select 284, '071-902', 'El Paso', 2225, null
insert into SchoolDistrict select 285, '071-903', 'Fabens', 2225, null
insert into SchoolDistrict select 286, '071-904', 'San Elizario', 2225, null
insert into SchoolDistrict select 287, '071-905', 'Ysleta', 2225, null
insert into SchoolDistrict select 288, '071-906', 'Anthony', 2225, null
insert into SchoolDistrict select 289, '071-907', 'Canutillo', 2225, null
insert into SchoolDistrict select 290, '071-908', 'Tornillo', 2225, null
insert into SchoolDistrict select 291, '071-909', 'Socorro', 2225, null
insert into SchoolDistrict select 292, '072-901', 'Three-Way', 2227, null
insert into SchoolDistrict select 293, '072-902', 'Dublin', 2227, null
insert into SchoolDistrict select 294, '072-903', 'Stephenville', 2227, null
insert into SchoolDistrict select 295, '072-904', 'Bluff Dale', 2227, null
insert into SchoolDistrict select 296, '072-908', 'Huckabay', 2227, null
insert into SchoolDistrict select 297, '072-909', 'Lingleville', 2227, null
insert into SchoolDistrict select 298, '072-910', 'Morgan Mill', 2227, null
insert into SchoolDistrict select 299, '073-901', 'Chilton', 2228, null
insert into SchoolDistrict select 300, '073-903', 'Marlin', 2228, null
insert into SchoolDistrict select 301, '073-904', 'Westphalia', 2228, null
insert into SchoolDistrict select 302, '073-905', 'Rosebud-Lott', 2228, null
insert into SchoolDistrict select 303, '074-903', 'Bonham', 2229, null
insert into SchoolDistrict select 304, '074-904', 'Dodd City', 2229, null
insert into SchoolDistrict select 305, '074-905', 'Ector', 2229, null
insert into SchoolDistrict select 306, '074-907', 'Honey Grove', 2229, null
insert into SchoolDistrict select 307, '074-909', 'Leonard', 2229, null
insert into SchoolDistrict select 308, '074-911', 'Savoy', 2229, null
insert into SchoolDistrict select 309, '074-912', 'Trenton', 2229, null
insert into SchoolDistrict select 310, '074-917', 'Sam Rayburn', 2229, null
insert into SchoolDistrict select 311, '075-901', 'Flatonia', 2230, null
insert into SchoolDistrict select 312, '075-902', 'La Grange', 2230, null
insert into SchoolDistrict select 313, '075-903', 'Schulenburg', 2230, null
insert into SchoolDistrict select 314, '075-906', 'Fayetteville', 2230, null
insert into SchoolDistrict select 315, '075-908', 'Round Top-Carmine', 2230, null
insert into SchoolDistrict select 316, '076-903', 'Roby', 2231, null
insert into SchoolDistrict select 317, '076-904', 'Rotan', 2231, null
insert into SchoolDistrict select 318, '077-901', 'Floydada', 2232, null
insert into SchoolDistrict select 319, '077-902', 'Lockney', 2232, null
insert into SchoolDistrict select 320, '078-901', 'Crowell', 2233, null
insert into SchoolDistrict select 321, '079-901', 'Lamar', 2234, null
insert into SchoolDistrict select 322, '079-906', 'Needville', 2234, null
insert into SchoolDistrict select 323, '079-907', 'Fort Bend', 2234, null
insert into SchoolDistrict select 324, '079-908', 'Kendleton', 2234, null
insert into SchoolDistrict select 325, '079-910', 'Stafford MSD', 2234, null
insert into SchoolDistrict select 326, '080-901', 'Mount Vernon', 2236, null
insert into SchoolDistrict select 327, '081-902', 'Fairfield', 2237, null
insert into SchoolDistrict select 328, '081-904', 'Teague', 2237, null
insert into SchoolDistrict select 329, '081-905', 'Wortham', 2237, null
insert into SchoolDistrict select 330, '081-906', 'Dew', 2237, null
insert into SchoolDistrict select 331, '082-902', 'Dilley', 2238, null
insert into SchoolDistrict select 332, '082-903', 'Pearsall', 2238, null
insert into SchoolDistrict select 333, '083-901', 'Seagraves', 2239, null
insert into SchoolDistrict select 334, '083-902', 'Loop', 2239, null
insert into SchoolDistrict select 335, '083-903', 'Seminole', 2239, null
insert into SchoolDistrict select 336, '084-901', 'Dickinson', 2240, null
insert into SchoolDistrict select 337, '084-902', 'Galveston', 2240, null
insert into SchoolDistrict select 338, '084-903', 'High Island', 2240, null
insert into SchoolDistrict select 339, '084-904', 'La Marque', 2240, null
insert into SchoolDistrict select 340, '084-906', 'Texas City', 2240, null
insert into SchoolDistrict select 341, '084-908', 'Hitchcock', 2240, null
insert into SchoolDistrict select 342, '084-909', 'Santa Fe', 2240, null
insert into SchoolDistrict select 343, '084-910', 'Clear Creek', 2240, null
insert into SchoolDistrict select 344, '084-911', 'Friendswood', 2240, null
insert into SchoolDistrict select 345, '085-902', 'Post', 2241, null
insert into SchoolDistrict select 346, '085-903', 'Southland', 2241, null
insert into SchoolDistrict select 347, '086-024', 'Doss CCSD', 2242, null
insert into SchoolDistrict select 348, '086-901', 'Fredericksburg', 2242, null
insert into SchoolDistrict select 349, '086-902', 'Harper', 2242, null
insert into SchoolDistrict select 350, '087-901', 'Glasscock County', 2243, null
insert into SchoolDistrict select 351, '088-902', 'Goliad', 2244, null
insert into SchoolDistrict select 352, '089-901', 'Gonzales', 2245, null
insert into SchoolDistrict select 353, '089-903', 'Nixon-Smiley', 2245, null
insert into SchoolDistrict select 354, '089-905', 'Waelder', 2245, null
insert into SchoolDistrict select 355, '090-902', 'Lefors', 2247, null
insert into SchoolDistrict select 356, '090-903', 'McLean', 2247, null
insert into SchoolDistrict select 357, '090-904', 'Pampa', 2247, null
insert into SchoolDistrict select 358, '090-905', 'Grandview-Hopkins', 2247, null
insert into SchoolDistrict select 359, '091-901', 'Bells', 2248, null
insert into SchoolDistrict select 360, '091-902', 'Collinsville', 2248, null
insert into SchoolDistrict select 361, '091-903', 'Denison', 2248, null
insert into SchoolDistrict select 362, '091-905', 'Howe', 2248, null
insert into SchoolDistrict select 363, '091-906', 'Sherman', 2248, null
insert into SchoolDistrict select 364, '091-907', 'Tioga', 2248, null
insert into SchoolDistrict select 365, '091-908', 'Van Alstyne', 2248, null
insert into SchoolDistrict select 366, '091-909', 'Whitesboro', 2248, null
insert into SchoolDistrict select 367, '091-910', 'Whitewright', 2248, null
insert into SchoolDistrict select 368, '091-913', 'Pottsboro', 2248, null
insert into SchoolDistrict select 369, '091-914', 'Sadler-Southmayd', 2248, null
insert into SchoolDistrict select 370, '091-917', 'Gunter', 2248, null
insert into SchoolDistrict select 371, '091-918', 'Tom Bean', 2248, null
insert into SchoolDistrict select 372, '092-901', 'Gladewater', 2249, null
insert into SchoolDistrict select 373, '092-902', 'Kilgore', 2249, null
insert into SchoolDistrict select 374, '092-903', 'Longview', 2249, null
insert into SchoolDistrict select 375, '092-904', 'Pine Tree', 2249, null
insert into SchoolDistrict select 376, '092-906', 'Sabine', 2249, null
insert into SchoolDistrict select 377, '092-907', 'Spring Hill', 2249, null
insert into SchoolDistrict select 378, '092-908', 'White Oak', 2249, null
insert into SchoolDistrict select 379, '093-901', 'Anderson-Shiro', 2250, null
insert into SchoolDistrict select 380, '093-903', 'Iola', 2250, null
insert into SchoolDistrict select 381, '093-904', 'Navasota', 2250, null
insert into SchoolDistrict select 382, '093-905', 'Richards', 2250, null
insert into SchoolDistrict select 383, '094-901', 'Seguin', 2251, null
insert into SchoolDistrict select 384, '094-902', 'Schertz-Cibolo-Universal City', 2251, null
insert into SchoolDistrict select 385, '094-903', 'Navarro', 2251, null
insert into SchoolDistrict select 386, '094-904', 'Marion', 2251, null
insert into SchoolDistrict select 387, '095-901', 'Abernathy', 2252, null
insert into SchoolDistrict select 388, '095-902', 'Cotton Center', 2252, null
insert into SchoolDistrict select 389, '095-903', 'Hale Center', 2252, null
insert into SchoolDistrict select 390, '095-904', 'Petersburg', 2252, null
insert into SchoolDistrict select 391, '095-905', 'Plainview', 2252, null
insert into SchoolDistrict select 392, '096-904', 'Memphis', 2253, null
insert into SchoolDistrict select 393, '096-905', 'Turkey-Quitaque', 2253, null
insert into SchoolDistrict select 394, '097-902', 'Hamilton', 2254, null
insert into SchoolDistrict select 395, '097-903', 'Hico', 2254, null
insert into SchoolDistrict select 396, '098-901', 'Gruver', 2255, null
insert into SchoolDistrict select 397, '098-903', 'Pringle-Morse', 2255, null
insert into SchoolDistrict select 398, '098-904', 'Spearman', 2255, null
insert into SchoolDistrict select 399, '099-902', 'Chillicothe', 2256, null
insert into SchoolDistrict select 400, '099-903', 'Quanah', 2256, null
insert into SchoolDistrict select 401, '100-903', 'Kountze', 2004, null
insert into SchoolDistrict select 402, '100-904', 'Silsbee', 2004, null
insert into SchoolDistrict select 403, '100-905', 'Hardin-Jefferson', 2004, null
insert into SchoolDistrict select 404, '100-907', 'Lumberton', 2004, null
insert into SchoolDistrict select 405, '100-908', 'West Hardin', 2004, null
insert into SchoolDistrict select 406, '101-902', 'Aldine', 2005, null
insert into SchoolDistrict select 407, '101-903', 'Alief', 2005, null
insert into SchoolDistrict select 408, '101-905', 'Channelview', 2005, null
insert into SchoolDistrict select 409, '101-906', 'Crosby', 2005, null
insert into SchoolDistrict select 410, '101-907', 'Cypress-Fairbanks', 2005, null
insert into SchoolDistrict select 411, '101-908', 'Deer Park', 2005, null
insert into SchoolDistrict select 412, '101-909', 'North Forest', 2005, null
insert into SchoolDistrict select 413, '101-910', 'Galena Park', 2005, null
insert into SchoolDistrict select 414, '101-911', 'Goose Creek', 2005, null
insert into SchoolDistrict select 415, '101-912', 'Houston', 2005, null
insert into SchoolDistrict select 416, '101-913', 'Humble', 2005, null
insert into SchoolDistrict select 417, '101-914', 'Katy', 2005, null
insert into SchoolDistrict select 418, '101-915', 'Klein', 2005, null
insert into SchoolDistrict select 419, '101-916', 'La Porte', 2005, null
insert into SchoolDistrict select 420, '101-917', 'Pasadena', 2005, null
insert into SchoolDistrict select 421, '101-919', 'Spring', 2005, null
insert into SchoolDistrict select 422, '101-920', 'Spring Branch', 2005, null
insert into SchoolDistrict select 423, '101-921', 'Tomball', 2005, null
insert into SchoolDistrict select 424, '101-924', 'Sheldon', 2005, null
insert into SchoolDistrict select 425, '101-925', 'Huffman', 2005, null
insert into SchoolDistrict select 426, '102-901', 'Karnack', 2006, null
insert into SchoolDistrict select 427, '102-902', 'Marshall', 2006, null
insert into SchoolDistrict select 428, '102-903', 'Waskom', 2006, null
insert into SchoolDistrict select 429, '102-904', 'Hallsville', 2006, null
insert into SchoolDistrict select 430, '102-905', 'Harleton', 2006, null
insert into SchoolDistrict select 431, '102-906', 'Elysian Fields', 2006, null
insert into SchoolDistrict select 432, '103-901', 'Channing', 2007, null
insert into SchoolDistrict select 433, '103-902', 'Hartley', 2007, null
insert into SchoolDistrict select 434, '104-901', 'Haskell', 2008, null
insert into SchoolDistrict select 435, '104-903', 'Rule', 2008, null
insert into SchoolDistrict select 436, '104-907', 'Paint Creek', 2008, null
insert into SchoolDistrict select 437, '105-902', 'San Marcos', 2009, null
insert into SchoolDistrict select 438, '105-904', 'Dripping Springs', 2009, null
insert into SchoolDistrict select 439, '105-905', 'Wimberley', 2009, null
insert into SchoolDistrict select 440, '105-906', 'Hays', 2009, null
insert into SchoolDistrict select 441, '106-901', 'Canadian', 2010, null
insert into SchoolDistrict select 442, '107-901', 'Athens', 2011, null
insert into SchoolDistrict select 443, '107-902', 'Brownsboro', 2011, null
insert into SchoolDistrict select 444, '107-904', 'Crossroads', 2011, null
insert into SchoolDistrict select 445, '107-905', 'Eustace', 2011, null
insert into SchoolDistrict select 446, '107-906', 'Malakoff', 2011, null
insert into SchoolDistrict select 447, '107-907', 'Trinidad', 2011, null
insert into SchoolDistrict select 448, '107-908', 'Murchison', 2011, null
insert into SchoolDistrict select 449, '107-910', 'La Poynor', 2011, null
insert into SchoolDistrict select 450, '108-902', 'Donna', 2012, null
insert into SchoolDistrict select 451, '108-903', 'Edcouch-Elsa', 2012, null
insert into SchoolDistrict select 452, '108-904', 'Edinburg', 2012, null
insert into SchoolDistrict select 453, '108-905', 'Hidalgo', 2012, null
insert into SchoolDistrict select 454, '108-906', 'McAllen', 2012, null
insert into SchoolDistrict select 455, '108-907', 'Mercedes', 2012, null
insert into SchoolDistrict select 456, '108-908', 'Mission', 2012, null
insert into SchoolDistrict select 457, '108-909', 'Pharr-San Juan-Alamo', 2012, null
insert into SchoolDistrict select 458, '108-910', 'Progreso', 2012, null
insert into SchoolDistrict select 459, '108-911', 'Sharyland', 2012, null
insert into SchoolDistrict select 460, '108-912', 'La Joya', 2012, null
insert into SchoolDistrict select 461, '108-913', 'Weslaco', 2012, null
insert into SchoolDistrict select 462, '108-914', 'La Villa', 2012, null
insert into SchoolDistrict select 463, '108-915', 'Monte Alto', 2012, null
insert into SchoolDistrict select 464, '108-916', 'Valley View', 2012, null
insert into SchoolDistrict select 465, '109-901', 'Abbott', 2013, null
insert into SchoolDistrict select 466, '109-902', 'Bynum', 2013, null
insert into SchoolDistrict select 467, '109-903', 'Covington', 2013, null
insert into SchoolDistrict select 468, '109-904', 'Hillsboro', 2013, null
insert into SchoolDistrict select 469, '109-905', 'Hubbard', 2013, null
insert into SchoolDistrict select 470, '109-907', 'Itasca', 2013, null
insert into SchoolDistrict select 471, '109-908', 'Malone', 2013, null
insert into SchoolDistrict select 472, '109-910', 'Mount Calm', 2013, null
insert into SchoolDistrict select 473, '109-911', 'Whitney', 2013, null
insert into SchoolDistrict select 474, '109-912', 'Aquilla', 2013, null
insert into SchoolDistrict select 475, '109-913', 'Blum', 2013, null
insert into SchoolDistrict select 476, '109-914', 'Penelope', 2013, null
insert into SchoolDistrict select 477, '110-901', 'Anton', 2015, null
insert into SchoolDistrict select 478, '110-902', 'Levelland', 2015, null
insert into SchoolDistrict select 479, '110-905', 'Ropes', 2015, null
insert into SchoolDistrict select 480, '110-906', 'Smyer', 2015, null
insert into SchoolDistrict select 481, '110-907', 'Sundown', 2015, null
insert into SchoolDistrict select 482, '110-908', 'Whitharral', 2015, null
insert into SchoolDistrict select 483, '111-901', 'Granbury', 2016, null
insert into SchoolDistrict select 484, '111-902', 'Lipan', 2016, null
insert into SchoolDistrict select 485, '111-903', 'Tolar', 2016, null
insert into SchoolDistrict select 486, '112-901', 'Sulphur Springs', 2017, null
insert into SchoolDistrict select 487, '112-905', 'Cumby', 2017, null
insert into SchoolDistrict select 488, '112-906', 'North Hopkins', 2017, null
insert into SchoolDistrict select 489, '112-907', 'Miller Grove', 2017, null
insert into SchoolDistrict select 490, '112-908', 'Como-Pickton', 2017, null
insert into SchoolDistrict select 491, '112-909', 'Saltillo', 2017, null
insert into SchoolDistrict select 492, '112-910', 'Sulphur Bluff', 2017, null
insert into SchoolDistrict select 493, '113-901', 'Crockett', 2018, null
insert into SchoolDistrict select 494, '113-902', 'Grapeland', 2018, null
insert into SchoolDistrict select 495, '113-903', 'Lovelady', 2018, null
insert into SchoolDistrict select 496, '113-905', 'Latexo', 2018, null
insert into SchoolDistrict select 497, '113-906', 'Kennard', 2018, null
insert into SchoolDistrict select 498, '114-901', 'Big Spring', 2019, null
insert into SchoolDistrict select 499, '114-902', 'Coahoma', 2019, null
insert into SchoolDistrict select 500, '114-904', 'Forsan', 2019, null
insert into SchoolDistrict select 501, '115-901', 'Fort Hancock', 2020, null
insert into SchoolDistrict select 502, '115-902', 'Sierra Blanca', 2020, null
insert into SchoolDistrict select 503, '115-903', 'Dell City', 2020, null
insert into SchoolDistrict select 504, '116-901', 'Caddo Mills', 2021, null
insert into SchoolDistrict select 505, '116-902', 'Celeste', 2021, null
insert into SchoolDistrict select 506, '116-903', 'Commerce', 2021, null
insert into SchoolDistrict select 507, '116-905', 'Greenville', 2021, null
insert into SchoolDistrict select 508, '116-906', 'Lone Oak', 2021, null
insert into SchoolDistrict select 509, '116-908', 'Quinlan', 2021, null
insert into SchoolDistrict select 510, '116-909', 'Wolfe City', 2021, null
insert into SchoolDistrict select 511, '116-910', 'Campbell', 2021, null
insert into SchoolDistrict select 512, '116-915', 'Bland', 2021, null
insert into SchoolDistrict select 513, '116-916', 'Boles Home', 2021, null
insert into SchoolDistrict select 514, '117-901', 'Borger', 2022, null
insert into SchoolDistrict select 515, '117-903', 'Sanford-Fritch', 2022, null
insert into SchoolDistrict select 516, '117-904', 'Plemons-Stinnett-Phillips', 2022, null
insert into SchoolDistrict select 517, '117-907', 'Spring Creek', 2022, null
insert into SchoolDistrict select 518, '118-902', 'Irion County', 2023, null
insert into SchoolDistrict select 519, '119-901', 'Bryson', 2024, null
insert into SchoolDistrict select 520, '119-902', 'Jacksboro', 2024, null
insert into SchoolDistrict select 521, '119-903', 'Perrin-Whitt', 2024, null
insert into SchoolDistrict select 522, '120-901', 'Edna', 2026, null
insert into SchoolDistrict select 523, '120-902', 'Ganado', 2026, null
insert into SchoolDistrict select 524, '120-905', 'Industrial', 2026, null
insert into SchoolDistrict select 525, '121-902', 'Brookeland', 2027, null
insert into SchoolDistrict select 526, '121-903', 'Buna', 2027, null
insert into SchoolDistrict select 527, '121-904', 'Jasper', 2027, null
insert into SchoolDistrict select 528, '121-905', 'Kirbyville', 2027, null
insert into SchoolDistrict select 529, '121-906', 'Evadale', 2027, null
insert into SchoolDistrict select 530, '122-901', 'Fort Davis', 2028, null
insert into SchoolDistrict select 531, '122-902', 'Valentine', 2028, null
insert into SchoolDistrict select 532, '123-905', 'Nederland', 2029, null
insert into SchoolDistrict select 533, '123-907', 'Port Arthur', 2029, null
insert into SchoolDistrict select 534, '123-908', 'Port Neches-Groves', 2029, null
insert into SchoolDistrict select 535, '123-910', 'Beaumont', 2029, null
insert into SchoolDistrict select 536, '123-913', 'Sabine Pass', 2029, null
insert into SchoolDistrict select 537, '123-914', 'Hamshire-Fannett', 2029, null
insert into SchoolDistrict select 538, '124-901', 'Jim Hogg', 2030, null
insert into SchoolDistrict select 539, '125-901', 'Alice', 2031, null
insert into SchoolDistrict select 540, '125-902', 'Ben Bolt-Palito Blanco ', 2031, null
insert into SchoolDistrict select 541, '125-903', 'Orange Grove', 2031, null
insert into SchoolDistrict select 542, '125-905', 'Premont', 2031, null
insert into SchoolDistrict select 543, '125-906', 'La Gloria', 2031, null
insert into SchoolDistrict select 544, '126-901', 'Alvarado', 2032, null
insert into SchoolDistrict select 545, '126-902', 'Burleson', 2032, null
insert into SchoolDistrict select 546, '126-903', 'Cleburne', 2032, null
insert into SchoolDistrict select 547, '126-904', 'Grandview', 2032, null
insert into SchoolDistrict select 548, '126-905', 'Joshua', 2032, null
insert into SchoolDistrict select 549, '126-906', 'Keene', 2032, null
insert into SchoolDistrict select 550, '126-907', 'Rio Vista', 2032, null
insert into SchoolDistrict select 551, '126-908', 'Venus', 2032, null
insert into SchoolDistrict select 552, '126-911', 'Godley', 2032, null
insert into SchoolDistrict select 553, '127-901', 'Anson', 2033, null
insert into SchoolDistrict select 554, '127-903', 'Hamlin', 2033, null
insert into SchoolDistrict select 555, '127-904', 'Hawley', 2033, null
insert into SchoolDistrict select 556, '127-905', 'Lueders-Avoca', 2033, null
insert into SchoolDistrict select 557, '127-906', 'Stamford', 2033, null
insert into SchoolDistrict select 558, '128-901', 'Karnes City', 2034, null
insert into SchoolDistrict select 559, '128-902', 'Kenedy', 2034, null
insert into SchoolDistrict select 560, '128-903', 'Runge', 2034, null
insert into SchoolDistrict select 561, '128-904', 'Falls City', 2034, null
insert into SchoolDistrict select 562, '129-901', 'Crandall', 2035, null
insert into SchoolDistrict select 563, '129-902', 'Forney', 2035, null
insert into SchoolDistrict select 564, '129-903', 'Kaufman', 2035, null
insert into SchoolDistrict select 565, '129-904', 'Kemp', 2035, null
insert into SchoolDistrict select 566, '129-905', 'Mabank', 2035, null
insert into SchoolDistrict select 567, '129-906', 'Terrell', 2035, null
insert into SchoolDistrict select 568, '129-910', 'Scurry-Rosser', 2035, null
insert into SchoolDistrict select 569, '130-901', 'Boerne', 2037, null
insert into SchoolDistrict select 570, '130-902', 'Comfort', 2037, null
insert into SchoolDistrict select 571, '131-001', 'Kenedy Countywide', 2038, null
insert into SchoolDistrict select 572, '132-902', 'Jayton-Girard', 2039, null
insert into SchoolDistrict select 573, '133-901', 'Center Point', 2040, null
insert into SchoolDistrict select 574, '133-902', 'Hunt', 2040, null
insert into SchoolDistrict select 575, '133-903', 'Kerrville', 2040, null
insert into SchoolDistrict select 576, '133-904', 'Ingram', 2040, null
insert into SchoolDistrict select 577, '133-905', 'Divide', 2040, null
insert into SchoolDistrict select 578, '134-901', 'Junction', 2041, null
insert into SchoolDistrict select 579, '135-001', 'Guthrie', 2042, null
insert into SchoolDistrict select 580, '136-901', 'Brackett', 2043, null
insert into SchoolDistrict select 581, '137-901', 'Kingsville', 2044, null
insert into SchoolDistrict select 582, '137-902', 'Ricardo', 2044, null
insert into SchoolDistrict select 583, '137-903', 'Riviera', 2044, null
insert into SchoolDistrict select 584, '137-904', 'Santa Gertrudis', 2044, null
insert into SchoolDistrict select 585, '138-902', 'Knox City-O''Brien', 2045, null
insert into SchoolDistrict select 586, '138-903', 'Munday', 2045, null
insert into SchoolDistrict select 587, '138-904', 'Benjamin', 2045, null
insert into SchoolDistrict select 588, '139-905', 'Chisum', 2046, null
insert into SchoolDistrict select 589, '139-908', 'Roxton', 2046, null
insert into SchoolDistrict select 590, '139-909', 'Paris', 2046, null
insert into SchoolDistrict select 591, '139-911', 'North Lamar', 2046, null
insert into SchoolDistrict select 592, '139-912', 'Prairiland', 2046, null
insert into SchoolDistrict select 593, '140-901', 'Amherst', 2048, null
insert into SchoolDistrict select 594, '140-904', 'Littlefield', 2048, null
insert into SchoolDistrict select 595, '140-905', 'Olton', 2048, null
insert into SchoolDistrict select 596, '140-907', 'Springlake-Earth', 2048, null
insert into SchoolDistrict select 597, '140-908', 'Sudan', 2048, null
insert into SchoolDistrict select 598, '141-901', 'Lampasas', 2049, null
insert into SchoolDistrict select 599, '141-902', 'Lometa', 2049, null
insert into SchoolDistrict select 600, '142-901', 'Cotulla', 2050, null
insert into SchoolDistrict select 601, '143-901', 'Hallettsville', 2051, null
insert into SchoolDistrict select 602, '143-902', 'Moulton', 2051, null
insert into SchoolDistrict select 603, '143-903', 'Shiner', 2051, null
insert into SchoolDistrict select 604, '143-904', 'Vysehrad', 2051, null
insert into SchoolDistrict select 605, '143-905', 'Sweet Home', 2051, null
insert into SchoolDistrict select 606, '143-906', 'Ezzell', 2051, null
insert into SchoolDistrict select 607, '144-901', 'Giddings', 2052, null
insert into SchoolDistrict select 608, '144-902', 'Lexington', 2052, null
insert into SchoolDistrict select 609, '144-903', 'Dime Box', 2052, null
insert into SchoolDistrict select 610, '145-901', 'Buffalo', 2053, null
insert into SchoolDistrict select 611, '145-902', 'Centerville', 2053, null
insert into SchoolDistrict select 612, '145-906', 'Normangee', 2053, null
insert into SchoolDistrict select 613, '145-907', 'Oakwood', 2053, null
insert into SchoolDistrict select 614, '145-911', 'Leon', 2053, null
insert into SchoolDistrict select 615, '146-901', 'Cleveland', 2054, null
insert into SchoolDistrict select 616, '146-902', 'Dayton', 2054, null
insert into SchoolDistrict select 617, '146-903', 'Devers', 2054, null
insert into SchoolDistrict select 618, '146-904', 'Hardin', 2054, null
insert into SchoolDistrict select 619, '146-905', 'Hull-Daisetta', 2054, null
insert into SchoolDistrict select 620, '146-906', 'Liberty', 2054, null
insert into SchoolDistrict select 621, '146-907', 'Tarkington', 2054, null
insert into SchoolDistrict select 622, '147-901', 'Coolidge', 2055, null
insert into SchoolDistrict select 623, '147-902', 'Groesbeck', 2055, null
insert into SchoolDistrict select 624, '147-903', 'Mexia', 2055, null
insert into SchoolDistrict select 625, '148-901', 'Booker', 2056, null
insert into SchoolDistrict select 626, '148-902', 'Follett', 2056, null
insert into SchoolDistrict select 627, '148-903', 'Higgins', 2056, null
insert into SchoolDistrict select 628, '148-905', 'Darrouzett', 2056, null
insert into SchoolDistrict select 629, '149-901', 'George West', 2057, null
insert into SchoolDistrict select 630, '149-902', 'Three Rivers', 2057, null
insert into SchoolDistrict select 631, '150-901', 'Llano', 2059, null
insert into SchoolDistrict select 632, '152-901', 'Lubbock', 2061, null
insert into SchoolDistrict select 633, '152-902', 'New Deal', 2061, null
insert into SchoolDistrict select 634, '152-903', 'Slaton', 2061, null
insert into SchoolDistrict select 635, '152-906', 'Lubbock-Cooper', 2061, null
insert into SchoolDistrict select 636, '152-907', 'Frenship', 2061, null
insert into SchoolDistrict select 637, '152-908', 'Roosevelt', 2061, null
insert into SchoolDistrict select 638, '152-909', 'Shallowater', 2061, null
insert into SchoolDistrict select 639, '152-910', 'Idalou', 2061, null
insert into SchoolDistrict select 640, '153-903', 'O''Donnell', 2062, null
insert into SchoolDistrict select 641, '153-904', 'Tahoka', 2062, null
insert into SchoolDistrict select 642, '153-905', 'New Home', 2062, null
insert into SchoolDistrict select 643, '153-907', 'Wilson', 2062, null
insert into SchoolDistrict select 644, '154-901', 'Madisonville', 2063, null
insert into SchoolDistrict select 645, '154-903', 'North Zulch', 2063, null
insert into SchoolDistrict select 646, '155-901', 'Jefferson', 2064, null
insert into SchoolDistrict select 647, '156-902', 'Stanton', 2065, null
insert into SchoolDistrict select 648, '156-905', 'Grady', 2065, null
insert into SchoolDistrict select 649, '157-901', 'Mason', 2066, null
insert into SchoolDistrict select 650, '158-901', 'Bay City', 2067, null
insert into SchoolDistrict select 651, '158-902', 'Tidehaven', 2067, null
insert into SchoolDistrict select 652, '158-904', 'Matagorda', 2067, null
insert into SchoolDistrict select 653, '158-905', 'Palacios', 2067, null
insert into SchoolDistrict select 654, '158-906', 'Van Vleck', 2067, null
insert into SchoolDistrict select 655, '159-901', 'Eagle Pass', 2068, null
insert into SchoolDistrict select 656, '160-901', 'Brady', 2070, null
insert into SchoolDistrict select 657, '160-904', 'Rochelle', 2070, null
insert into SchoolDistrict select 658, '160-905', 'Lohn', 2070, null
insert into SchoolDistrict select 659, '161-901', 'Crawford', 2071, null
insert into SchoolDistrict select 660, '161-903', 'Midway', 2071, null
insert into SchoolDistrict select 661, '161-906', 'La Vega', 2071, null
insert into SchoolDistrict select 662, '161-907', 'Lorena', 2071, null
insert into SchoolDistrict select 663, '161-908', 'Mart', 2071, null
insert into SchoolDistrict select 664, '161-909', 'McGregor', 2071, null
insert into SchoolDistrict select 665, '161-910', 'Moody', 2071, null
insert into SchoolDistrict select 666, '161-912', 'Riesel', 2071, null
insert into SchoolDistrict select 667, '161-914', 'Waco', 2071, null
insert into SchoolDistrict select 668, '161-916', 'West', 2071, null
insert into SchoolDistrict select 669, '161-918', 'Axtell', 2071, null
insert into SchoolDistrict select 670, '161-919', 'Bruceville-Eddy', 2071, null
insert into SchoolDistrict select 671, '161-920', 'China Spring', 2071, null
insert into SchoolDistrict select 672, '161-921', 'Connally', 2071, null
insert into SchoolDistrict select 673, '161-922', 'Robinson', 2071, null
insert into SchoolDistrict select 674, '161-923', 'Bosqueville', 2071, null
insert into SchoolDistrict select 675, '161-924', 'Hallsburg', 2071, null
insert into SchoolDistrict select 676, '161-925', 'Gholson', 2071, null
insert into SchoolDistrict select 677, '162-904', 'McMullen County', 2072, null
insert into SchoolDistrict select 678, '163-901', 'Devine', 2073, null
insert into SchoolDistrict select 679, '163-902', 'D''Hanis', 2073, null
insert into SchoolDistrict select 680, '163-903', 'Natalia', 2073, null
insert into SchoolDistrict select 681, '163-904', 'Hondo', 2073, null
insert into SchoolDistrict select 682, '163-908', 'Medina Valley', 2073, null
insert into SchoolDistrict select 683, '164-901', 'Menard', 2074, null
insert into SchoolDistrict select 684, '165-901', 'Midland', 2075, null
insert into SchoolDistrict select 685, '165-902', 'Greenwood', 2075, null
insert into SchoolDistrict select 686, '166-901', 'Cameron', 2076, null
insert into SchoolDistrict select 687, '166-902', 'Gause', 2076, null
insert into SchoolDistrict select 688, '166-903', 'Milano', 2076, null
insert into SchoolDistrict select 689, '166-904', 'Rockdale', 2076, null
insert into SchoolDistrict select 690, '166-905', 'Thorndale', 2076, null
insert into SchoolDistrict select 691, '166-907', 'Buckholts', 2076, null
insert into SchoolDistrict select 692, '167-901', 'Goldthwaite', 2077, null
insert into SchoolDistrict select 693, '167-902', 'Mullin', 2077, null
insert into SchoolDistrict select 694, '167-903', 'Star', 2077, null
insert into SchoolDistrict select 695, '167-904', 'Priddy', 2077, null
insert into SchoolDistrict select 696, '168-901', 'Colorado', 2078, null
insert into SchoolDistrict select 697, '168-902', 'Loraine', 2078, null
insert into SchoolDistrict select 698, '168-903', 'Westbrook', 2078, null
insert into SchoolDistrict select 699, '169-901', 'Bowie', 2079, null
insert into SchoolDistrict select 700, '169-902', 'Nocona', 2079, null
insert into SchoolDistrict select 701, '169-906', 'Goldburg', 2079, null
insert into SchoolDistrict select 702, '169-908', 'Montague', 2079, null
insert into SchoolDistrict select 703, '169-909', 'Prairie Valley', 2079, null
insert into SchoolDistrict select 704, '169-910', 'Forestburg', 2079, null
insert into SchoolDistrict select 705, '169-911', 'Saint Jo', 2079, null
insert into SchoolDistrict select 706, '170-902', 'Conroe', 2081, null
insert into SchoolDistrict select 707, '170-903', 'Montgomery', 2081, null
insert into SchoolDistrict select 708, '170-904', 'Willis', 2081, null
insert into SchoolDistrict select 709, '170-906', 'Magnolia', 2081, null
insert into SchoolDistrict select 710, '170-907', 'Splendora', 2081, null
insert into SchoolDistrict select 711, '170-908', 'New Caney', 2081, null
insert into SchoolDistrict select 712, '171-901', 'Dumas', 2082, null
insert into SchoolDistrict select 713, '171-902', 'Sunray', 2082, null
insert into SchoolDistrict select 714, '172-902', 'Daingerfield-Lone Star  ', 2083, null
insert into SchoolDistrict select 715, '172-905', 'Pewitt', 2083, null
insert into SchoolDistrict select 716, '173-901', 'Motley County', 2084, null
insert into SchoolDistrict select 717, '174-901', 'Chireno', 2085, null
insert into SchoolDistrict select 718, '174-902', 'Cushing', 2085, null
insert into SchoolDistrict select 719, '174-903', 'Garrison', 2085, null
insert into SchoolDistrict select 720, '174-904', 'Nacogdoches', 2085, null
insert into SchoolDistrict select 721, '174-906', 'Woden', 2085, null
insert into SchoolDistrict select 722, '174-908', 'Central Heights', 2085, null
insert into SchoolDistrict select 723, '174-909', 'Martinsville', 2085, null
insert into SchoolDistrict select 724, '174-910', 'Etoile', 2085, null
insert into SchoolDistrict select 725, '174-911', 'Douglass', 2085, null
insert into SchoolDistrict select 726, '175-902', 'Blooming Grove', 2086, null
insert into SchoolDistrict select 727, '175-903', 'Corsicana', 2086, null
insert into SchoolDistrict select 728, '175-904', 'Dawson', 2086, null
insert into SchoolDistrict select 729, '175-905', 'Frost', 2086, null
insert into SchoolDistrict select 730, '175-907', 'Kerens', 2086, null
insert into SchoolDistrict select 731, '175-910', 'Mildred', 2086, null
insert into SchoolDistrict select 732, '175-911', 'Rice', 2086, null
insert into SchoolDistrict select 733, '176-901', 'Burkeville', 2087, null
insert into SchoolDistrict select 734, '176-902', 'Newton', 2087, null
insert into SchoolDistrict select 735, '176-903', 'Deweyville', 2087, null
insert into SchoolDistrict select 736, '177-901', 'Roscoe', 2088, null
insert into SchoolDistrict select 737, '177-902', 'Sweetwater', 2088, null
insert into SchoolDistrict select 738, '177-903', 'Blackwell', 2088, null
insert into SchoolDistrict select 739, '177-905', 'Highland', 2088, null
insert into SchoolDistrict select 740, '178-901', 'Agua Dulce', 2089, null
insert into SchoolDistrict select 741, '178-902', 'Bishop', 2089, null
insert into SchoolDistrict select 742, '178-903', 'Calallen', 2089, null
insert into SchoolDistrict select 743, '178-904', 'Corpus Christi', 2089, null
insert into SchoolDistrict select 744, '178-905', 'Driscoll', 2089, null
insert into SchoolDistrict select 745, '178-906', 'London', 2089, null
insert into SchoolDistrict select 746, '178-908', 'Port Aransas', 2089, null
insert into SchoolDistrict select 747, '178-909', 'Robstown', 2089, null
insert into SchoolDistrict select 748, '178-912', 'Tuloso-Midway', 2089, null
insert into SchoolDistrict select 749, '178-913', 'Banquete', 2089, null
insert into SchoolDistrict select 750, '178-914', 'Flour Bluff', 2089, null
insert into SchoolDistrict select 751, '178-915', 'West Oso', 2089, null
insert into SchoolDistrict select 752, '179-901', 'Perryton', 2090, null
insert into SchoolDistrict select 753, '180-902', 'Vega', 2092, null
insert into SchoolDistrict select 754, '180-903', 'Adrian', 2092, null
insert into SchoolDistrict select 755, '180-904', 'Wildorado', 2092, null
insert into SchoolDistrict select 756, '181-901', 'Bridge City', 2093, null
insert into SchoolDistrict select 757, '181-905', 'Orangefield', 2093, null
insert into SchoolDistrict select 758, '181-906', 'West Orange-Cove', 2093, null
insert into SchoolDistrict select 759, '181-907', 'Vidor', 2093, null
insert into SchoolDistrict select 760, '181-908', 'Little Cypress-Mauriceville', 2093, null
insert into SchoolDistrict select 761, '182-901', 'Gordon', 2094, null
insert into SchoolDistrict select 762, '182-902', 'Graford', 2094, null
insert into SchoolDistrict select 763, '182-903', 'Mineral Wells', 2094, null
insert into SchoolDistrict select 764, '182-904', 'Santo', 2094, null
insert into SchoolDistrict select 765, '182-905', 'Strawn', 2094, null
insert into SchoolDistrict select 766, '182-906', 'Palo Pinto', 2094, null
insert into SchoolDistrict select 767, '183-901', 'Beckville', 2095, null
insert into SchoolDistrict select 768, '183-902', 'Carthage', 2095, null
insert into SchoolDistrict select 769, '183-904', 'Gary', 2095, null
insert into SchoolDistrict select 770, '184-901', 'Poolville', 2096, null
insert into SchoolDistrict select 771, '184-902', 'Springtown', 2096, null
insert into SchoolDistrict select 772, '184-903', 'Weatherford', 2096, null
insert into SchoolDistrict select 773, '184-904', 'Millsap', 2096, null
insert into SchoolDistrict select 774, '184-907', 'Aledo', 2096, null
insert into SchoolDistrict select 775, '184-908', 'Peaster', 2096, null
insert into SchoolDistrict select 776, '184-909', 'Brock', 2096, null
insert into SchoolDistrict select 777, '184-911', 'Garner', 2096, null
insert into SchoolDistrict select 778, '185-901', 'Bovina', 2097, null
insert into SchoolDistrict select 779, '185-902', 'Farwell', 2097, null
insert into SchoolDistrict select 780, '185-903', 'Friona', 2097, null
insert into SchoolDistrict select 781, '185-904', 'Lazbuddie', 2097, null
insert into SchoolDistrict select 782, '186-901', 'Buena Vista', 2098, null
insert into SchoolDistrict select 783, '186-902', 'Fort Stockton', 2098, null
insert into SchoolDistrict select 784, '186-903', 'Iraan-Sheffield', 2098, null
insert into SchoolDistrict select 785, '187-901', 'Big Sandy', 2099, null
insert into SchoolDistrict select 786, '187-903', 'Goodrich', 2099, null
insert into SchoolDistrict select 787, '187-904', 'Corrigan-Camden', 2099, null
insert into SchoolDistrict select 788, '187-906', 'Leggett', 2099, null
insert into SchoolDistrict select 789, '187-907', 'Livingston', 2099, null
insert into SchoolDistrict select 790, '187-910', 'Onalaska', 2099, null
insert into SchoolDistrict select 791, '188-901', 'Amarillo', 2100, null
insert into SchoolDistrict select 792, '188-902', 'River Road', 2100, null
insert into SchoolDistrict select 793, '188-903', 'Highland Park', 2100, null
insert into SchoolDistrict select 794, '188-904', 'Bushland', 2100, null
insert into SchoolDistrict select 795, '189-901', 'Marfa', 2101, null
insert into SchoolDistrict select 796, '189-902', 'Presidio', 2101, null
insert into SchoolDistrict select 797, '190-903', 'Rains', 2103, null
insert into SchoolDistrict select 798, '191-901', 'Canyon', 2104, null
insert into SchoolDistrict select 799, '192-901', 'Reagan County', 2105, null
insert into SchoolDistrict select 800, '193-902', 'Leakey', 2106, null
insert into SchoolDistrict select 801, '194-902', 'Avery', 2107, null
insert into SchoolDistrict select 802, '194-903', 'Rivercrest', 2107, null
insert into SchoolDistrict select 803, '194-904', 'Clarksville', 2107, null
insert into SchoolDistrict select 804, '194-905', 'Detroit', 2107, null
insert into SchoolDistrict select 805, '195-901', 'Pecos-Barstow-Toyah', 2108, null
insert into SchoolDistrict select 806, '195-902', 'Balmorhea', 2108, null
insert into SchoolDistrict select 807, '196-901', 'Austwell-Tivoli', 2109, null
insert into SchoolDistrict select 808, '196-902', 'Woodsboro', 2109, null
insert into SchoolDistrict select 809, '196-903', 'Refugio', 2109, null
insert into SchoolDistrict select 810, '197-902', 'Miami', 2110, null
insert into SchoolDistrict select 811, '198-901', 'Bremond', 2111, null
insert into SchoolDistrict select 812, '198-902', 'Calvert', 2111, null
insert into SchoolDistrict select 813, '198-903', 'Franklin', 2111, null
insert into SchoolDistrict select 814, '198-905', 'Hearne', 2111, null
insert into SchoolDistrict select 815, '198-906', 'Mumford', 2111, null
insert into SchoolDistrict select 816, '199-901', 'Rockwall', 2112, null
insert into SchoolDistrict select 817, '199-902', 'Royse City', 2112, null
insert into SchoolDistrict select 818, '200-901', 'Ballinger', 2115, null
insert into SchoolDistrict select 819, '200-902', 'Miles', 2115, null
insert into SchoolDistrict select 820, '200-904', 'Winters', 2115, null
insert into SchoolDistrict select 821, '200-906', 'Olfen', 2115, null
insert into SchoolDistrict select 822, '201-902', 'Henderson', 2116, null
insert into SchoolDistrict select 823, '201-903', 'Laneville', 2116, null
insert into SchoolDistrict select 824, '201-904', 'Leveretts Chapel', 2116, null
insert into SchoolDistrict select 825, '201-907', 'Mount Enterprise', 2116, null
insert into SchoolDistrict select 826, '201-908', 'Overton', 2116, null
insert into SchoolDistrict select 827, '201-910', 'Tatum', 2116, null
insert into SchoolDistrict select 828, '201-913', 'Carlisle', 2116, null
insert into SchoolDistrict select 829, '201-914', 'West Rusk County', 2116, null
insert into SchoolDistrict select 830, '202-903', 'Hemphill', 2117, null
insert into SchoolDistrict select 831, '202-905', 'West Sabine', 2117, null
insert into SchoolDistrict select 832, '203-901', 'San Augustine', 2118, null
insert into SchoolDistrict select 833, '203-902', 'Broaddus', 2118, null
insert into SchoolDistrict select 834, '204-901', 'Coldsprings-Oakhurst', 2119, null
insert into SchoolDistrict select 835, '204-904', 'Shepherd', 2119, null
insert into SchoolDistrict select 836, '205-901', 'Aransas Pass', 2120, null
insert into SchoolDistrict select 837, '205-902', 'Gregory-Portland', 2120, null
insert into SchoolDistrict select 838, '205-903', 'Ingleside', 2120, null
insert into SchoolDistrict select 839, '205-904', 'Mathis', 2120, null
insert into SchoolDistrict select 840, '205-905', 'Odem-Edroy', 2120, null
insert into SchoolDistrict select 841, '205-906', 'Sinton', 2120, null
insert into SchoolDistrict select 842, '205-907', 'Taft', 2120, null
insert into SchoolDistrict select 843, '206-901', 'San Saba', 2121, null
insert into SchoolDistrict select 844, '206-902', 'Richland Springs', 2121, null
insert into SchoolDistrict select 845, '206-903', 'Cherokee', 2121, null
insert into SchoolDistrict select 846, '207-901', 'Schleicher County', 2122, null
insert into SchoolDistrict select 847, '208-901', 'Hermleigh', 2123, null
insert into SchoolDistrict select 848, '208-902', 'Snyder', 2123, null
insert into SchoolDistrict select 849, '208-903', 'Ira', 2123, null
insert into SchoolDistrict select 850, '209-901', 'Albany', 2124, null
insert into SchoolDistrict select 851, '209-902', 'Moran', 2124, null
insert into SchoolDistrict select 852, '210-901', 'Center', 2126, null
insert into SchoolDistrict select 853, '210-902', 'Joaquin', 2126, null
insert into SchoolDistrict select 854, '210-903', 'Shelbyville', 2126, null
insert into SchoolDistrict select 855, '210-904', 'Tenaha', 2126, null
insert into SchoolDistrict select 856, '210-905', 'Timpson', 2126, null
insert into SchoolDistrict select 857, '210-906', 'Excelsior', 2126, null
insert into SchoolDistrict select 858, '211-901', 'Texhoma', 2127, null
insert into SchoolDistrict select 859, '211-902', 'Stratford', 2127, null
insert into SchoolDistrict select 860, '212-901', 'Arp', 2128, null
insert into SchoolDistrict select 861, '212-902', 'Bullard', 2128, null
insert into SchoolDistrict select 862, '212-903', 'Lindale', 2128, null
insert into SchoolDistrict select 863, '212-904', 'Troup', 2128, null
insert into SchoolDistrict select 864, '212-905', 'Tyler', 2128, null
insert into SchoolDistrict select 865, '212-906', 'Whitehouse', 2128, null
insert into SchoolDistrict select 866, '212-909', 'Chapel Hill', 2128, null
insert into SchoolDistrict select 867, '212-910', 'Winona', 2128, null
insert into SchoolDistrict select 868, '213-901', 'Glen Rose', 2129, null
insert into SchoolDistrict select 869, '214-901', 'Rio Grande City', 2130, null
insert into SchoolDistrict select 870, '214-902', 'San Isidro', 2130, null
insert into SchoolDistrict select 871, '214-903', 'Roma', 2130, null
insert into SchoolDistrict select 872, '215-901', 'Breckenridge', 2131, null
insert into SchoolDistrict select 873, '216-901', 'Sterling City', 2132, null
insert into SchoolDistrict select 874, '217-901', 'Aspermont', 2133, null
insert into SchoolDistrict select 875, '218-901', 'Sonora', 2134, null
insert into SchoolDistrict select 876, '219-901', 'Happy', 2135, null
insert into SchoolDistrict select 877, '219-903', 'Tulia', 2135, null
insert into SchoolDistrict select 878, '219-905', 'Kress', 2135, null
insert into SchoolDistrict select 879, '220-901', 'Arlington', 2137, null
insert into SchoolDistrict select 880, '220-902', 'Birdville', 2137, null
insert into SchoolDistrict select 881, '220-904', 'Everman', 2137, null
insert into SchoolDistrict select 882, '220-905', 'Fort Worth', 2137, null
insert into SchoolDistrict select 883, '220-906', 'Grapevine-Colleyville', 2137, null
insert into SchoolDistrict select 884, '220-907', 'Keller', 2137, null
insert into SchoolDistrict select 885, '220-908', 'Mansfield', 2137, null
insert into SchoolDistrict select 886, '220-910', 'Lake Worth', 2137, null
insert into SchoolDistrict select 887, '220-912', 'Crowley', 2137, null
insert into SchoolDistrict select 888, '220-914', 'Kennedale', 2137, null
insert into SchoolDistrict select 889, '220-915', 'Azle', 2137, null
insert into SchoolDistrict select 890, '220-916', 'Hurst-Euless-Bedford', 2137, null
insert into SchoolDistrict select 891, '220-917', 'Castleberry', 2137, null
insert into SchoolDistrict select 892, '220-918', 'Eagle Mountain-Saginaw ', 2137, null
insert into SchoolDistrict select 893, '220-919', 'Carroll', 2137, null
insert into SchoolDistrict select 894, '220-920', 'White Settlement', 2137, null
insert into SchoolDistrict select 895, '221-901', 'Abilene', 2138, null
insert into SchoolDistrict select 896, '221-904', 'Merkel', 2138, null
insert into SchoolDistrict select 897, '221-905', 'Trent', 2138, null
insert into SchoolDistrict select 898, '221-911', 'Jim Ned', 2138, null
insert into SchoolDistrict select 899, '221-912', 'Wylie', 2138, null
insert into SchoolDistrict select 900, '222-901', 'Terrell County', 2139, null
insert into SchoolDistrict select 901, '223-901', 'Brownfield', 2140, null
insert into SchoolDistrict select 902, '223-902', 'Meadow', 2140, null
insert into SchoolDistrict select 903, '223-904', 'Wellman-Union', 2140, null
insert into SchoolDistrict select 904, '224-901', 'Throckmorton', 2141, null
insert into SchoolDistrict select 905, '224-902', 'Woodson', 2141, null
insert into SchoolDistrict select 906, '225-902', 'Mount Pleasant', 2142, null
insert into SchoolDistrict select 907, '225-905', 'Winfield', 2142, null
insert into SchoolDistrict select 908, '225-906', 'Chapel Hill', 2142, null
insert into SchoolDistrict select 909, '225-907', 'Harts Bluff', 2142, null
insert into SchoolDistrict select 910, '226-901', 'Christoval', 2143, null
insert into SchoolDistrict select 911, '226-903', 'San Angelo', 2143, null
insert into SchoolDistrict select 912, '226-905', 'Water Valley', 2143, null
insert into SchoolDistrict select 913, '226-906', 'Wall', 2143, null
insert into SchoolDistrict select 914, '226-907', 'Grape Creek', 2143, null
insert into SchoolDistrict select 915, '226-908', 'Veribest', 2143, null
insert into SchoolDistrict select 916, '227-901', 'Austin', 2144, null
insert into SchoolDistrict select 917, '227-904', 'Pflugerville', 2144, null
insert into SchoolDistrict select 918, '227-907', 'Manor', 2144, null
insert into SchoolDistrict select 919, '227-909', 'Eanes', 2144, null
insert into SchoolDistrict select 920, '227-910', 'Del Valle', 2144, null
insert into SchoolDistrict select 921, '227-912', 'Lago Vista', 2144, null
insert into SchoolDistrict select 922, '227-913', 'Lake Travis', 2144, null
insert into SchoolDistrict select 923, '228-901', 'Groveton', 2145, null
insert into SchoolDistrict select 924, '228-903', 'Trinity', 2145, null
insert into SchoolDistrict select 925, '228-904', 'Centerville', 2145, null
insert into SchoolDistrict select 926, '228-905', 'Apple Springs', 2145, null
insert into SchoolDistrict select 927, '229-901', 'Colmesneil', 2146, null
insert into SchoolDistrict select 928, '229-903', 'Woodville', 2146, null
insert into SchoolDistrict select 929, '229-904', 'Warren', 2146, null
insert into SchoolDistrict select 930, '229-905', 'Spurger', 2146, null
insert into SchoolDistrict select 931, '229-906', 'Chester', 2146, null
insert into SchoolDistrict select 932, '230-901', 'Big Sandy', 2148, null
insert into SchoolDistrict select 933, '230-902', 'Gilmer', 2148, null
insert into SchoolDistrict select 934, '230-903', 'Ore City', 2148, null
insert into SchoolDistrict select 935, '230-904', 'Union Hill', 2148, null
insert into SchoolDistrict select 936, '230-905', 'Harmony', 2148, null
insert into SchoolDistrict select 937, '230-906', 'New Diana', 2148, null
insert into SchoolDistrict select 938, '230-908', 'Union Grove', 2148, null
insert into SchoolDistrict select 939, '231-901', 'McCamey', 2149, null
insert into SchoolDistrict select 940, '231-902', 'Rankin', 2149, null
insert into SchoolDistrict select 941, '232-901', 'Knippa', 2150, null
insert into SchoolDistrict select 942, '232-902', 'Sabinal', 2150, null
insert into SchoolDistrict select 943, '232-903', 'Uvalde', 2150, null
insert into SchoolDistrict select 944, '232-904', 'Utopia', 2150, null
insert into SchoolDistrict select 945, '233-901', 'San Felipe-Del Rio', 2151, null
insert into SchoolDistrict select 946, '233-903', 'Comstock', 2151, null
insert into SchoolDistrict select 947, '234-902', 'Canton', 2152, null
insert into SchoolDistrict select 948, '234-903', 'Edgewood', 2152, null
insert into SchoolDistrict select 949, '234-904', 'Grand Saline', 2152, null
insert into SchoolDistrict select 950, '234-905', 'Martins Mill', 2152, null
insert into SchoolDistrict select 951, '234-906', 'Van', 2152, null
insert into SchoolDistrict select 952, '234-907', 'Wills Point', 2152, null
insert into SchoolDistrict select 953, '234-909', 'Fruitvale', 2152, null
insert into SchoolDistrict select 954, '235-901', 'Bloomington', 2153, null
insert into SchoolDistrict select 955, '235-902', 'Victoria', 2153, null
insert into SchoolDistrict select 956, '235-904', 'Nursery', 2153, null
insert into SchoolDistrict select 957, '236-901', 'New Waverly', 2154, null
insert into SchoolDistrict select 958, '236-902', 'Huntsville', 2154, null
insert into SchoolDistrict select 959, '237-902', 'Hempstead', 2155, null
insert into SchoolDistrict select 960, '237-904', 'Waller', 2155, null
insert into SchoolDistrict select 961, '237-905', 'Royal', 2155, null
insert into SchoolDistrict select 962, '238-902', 'Monahans-Wickett-Pyote ', 2156, null
insert into SchoolDistrict select 963, '238-904', 'Grandfalls-Royalty', 2156, null
insert into SchoolDistrict select 964, '239-901', 'Brenham', 2157, null
insert into SchoolDistrict select 965, '239-903', 'Burton', 2157, null
insert into SchoolDistrict select 966, '240-901', 'Laredo', 2159, null
insert into SchoolDistrict select 967, '240-903', 'United', 2159, null
insert into SchoolDistrict select 968, '240-904', 'Webb', 2159, null
insert into SchoolDistrict select 969, '241-901', 'Boling', 2160, null
insert into SchoolDistrict select 970, '241-902', 'East Bernard', 2160, null
insert into SchoolDistrict select 971, '241-903', 'El Campo', 2160, null
insert into SchoolDistrict select 972, '241-904', 'Wharton', 2160, null
insert into SchoolDistrict select 973, '241-906', 'Louise', 2160, null
insert into SchoolDistrict select 974, '242-902', 'Shamrock', 2161, null
insert into SchoolDistrict select 975, '242-903', 'Wheeler', 2161, null
insert into SchoolDistrict select 976, '242-905', 'Kelton', 2161, null
insert into SchoolDistrict select 977, '242-906', 'Fort Elliott', 2161, null
insert into SchoolDistrict select 978, '243-901', 'Burkburnett', 2162, null
insert into SchoolDistrict select 979, '243-902', 'Electra', 2162, null
insert into SchoolDistrict select 980, '243-903', 'Iowa Park', 2162, null
insert into SchoolDistrict select 981, '243-905', 'Wichita Falls', 2162, null
insert into SchoolDistrict select 982, '243-906', 'City View', 2162, null
insert into SchoolDistrict select 983, '244-901', 'Harrold', 2163, null
insert into SchoolDistrict select 984, '244-903', 'Vernon', 2163, null
insert into SchoolDistrict select 985, '244-905', 'Northside', 2163, null
insert into SchoolDistrict select 986, '245-901', 'Lasara', 2164, null
insert into SchoolDistrict select 987, '245-902', 'Lyford', 2164, null
insert into SchoolDistrict select 988, '245-903', 'Raymondville', 2164, null
insert into SchoolDistrict select 989, '245-904', 'San Perlita', 2164, null
insert into SchoolDistrict select 990, '246-902', 'Florence', 2165, null
insert into SchoolDistrict select 991, '246-904', 'Georgetown', 2165, null
insert into SchoolDistrict select 992, '246-905', 'Granger', 2165, null
insert into SchoolDistrict select 993, '246-906', 'Hutto', 2165, null
insert into SchoolDistrict select 994, '246-907', 'Jarrell', 2165, null
insert into SchoolDistrict select 995, '246-908', 'Liberty Hill', 2165, null
insert into SchoolDistrict select 996, '246-909', 'Round Rock', 2165, null
insert into SchoolDistrict select 997, '246-911', 'Taylor', 2165, null
insert into SchoolDistrict select 998, '246-912', 'Thrall', 2165, null
insert into SchoolDistrict select 999, '246-913', 'Leander', 2165, null
insert into SchoolDistrict select 1000, '246-914', 'Coupland', 2165, null
insert into SchoolDistrict select 1001, '247-901', 'Floresville', 2166, null
insert into SchoolDistrict select 1002, '247-903', 'La Vernia', 2166, null
insert into SchoolDistrict select 1003, '247-904', 'Poth', 2166, null
insert into SchoolDistrict select 1004, '247-906', 'Stockdale', 2166, null
insert into SchoolDistrict select 1005, '248-901', 'Kermit', 2167, null
insert into SchoolDistrict select 1006, '248-902', 'Wink-Loving', 2167, null
insert into SchoolDistrict select 1007, '249-901', 'Alvord', 2168, null
insert into SchoolDistrict select 1008, '249-902', 'Boyd', 2168, null
insert into SchoolDistrict select 1009, '249-903', 'Bridgeport', 2168, null
insert into SchoolDistrict select 1010, '249-904', 'Chico', 2168, null
insert into SchoolDistrict select 1011, '249-905', 'Decatur', 2168, null
insert into SchoolDistrict select 1012, '249-906', 'Paradise', 2168, null
insert into SchoolDistrict select 1013, '249-908', 'Slidell', 2168, null
insert into SchoolDistrict select 1014, '250-902', 'Hawkins', 2170, null
insert into SchoolDistrict select 1015, '250-903', 'Mineola', 2170, null
insert into SchoolDistrict select 1016, '250-904', 'Quitman', 2170, null
insert into SchoolDistrict select 1017, '250-905', 'Yantis', 2170, null
insert into SchoolDistrict select 1018, '250-906', 'Alba-Golden', 2170, null
insert into SchoolDistrict select 1019, '250-907', 'Winnsboro', 2170, null
insert into SchoolDistrict select 1020, '251-901', 'Denver City', 2171, null
insert into SchoolDistrict select 1021, '251-902', 'Plains', 2171, null
insert into SchoolDistrict select 1022, '252-901', 'Graham', 2172, null
insert into SchoolDistrict select 1023, '252-902', 'Newcastle', 2172, null
insert into SchoolDistrict select 1024, '252-903', 'Olney', 2172, null
insert into SchoolDistrict select 1025, '253-901', 'Zapata', 2173, null
insert into SchoolDistrict select 1026, '254-901', 'Crystal City', 2174, null
insert into SchoolDistrict select 1027, '254-902', 'La Pryor', 2174, null

end
