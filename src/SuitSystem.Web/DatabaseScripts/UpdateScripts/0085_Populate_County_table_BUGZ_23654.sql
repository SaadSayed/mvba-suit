-- this only gets run against an empty database e.g. the build machine
IF not exists (
select * 
from County
)
begin
	insert into County select 2002, 1, 'Palestine', 'Anderson', NULL, NULL, 'sheriff', 21, 'sheriff'
	insert into County select 2003, 10, 'Bandera', 'Bandera', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2004, 100, 'Kountze', 'Hardin', NULL, NULL, NULL, 15, 'sheriff'
	insert into County select 2005, 101, 'Houston', 'Harris', NULL, NULL, NULL, 8, NULL
	insert into County select 2006, 102, 'Marshall', 'Harrison', NULL, NULL, 'sheriff', 17, 'sheriff'
	insert into County select 2007, 103, 'Channing', 'Hartley', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2008, 104, 'Haskell', 'Haskell', NULL, NULL, 'sheriff', 1, 'sheriff'
	insert into County select 2009, 105, 'San Marcos', 'Hays', NULL, NULL, NULL, 28, NULL
	insert into County select 2010, 106, 'Canadian', 'Hemphill', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2011, 107, 'Athens', 'Henderson', NULL, NULL, 'sheriff', 21, 'sheriff'
	insert into County select 2012, 108, 'Edinburg', 'Hidalgo', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2013, 109, 'Hillsboro', 'Hill', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2014, 11, 'Bastrop', 'Bastrop', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2015, 110, 'Levelland', 'Hockley', NULL, NULL, 'sheriff', 5, NULL
	insert into County select 2016, 111, 'Granbury', 'Hood', NULL, NULL, 'sheriff', 4, NULL
	insert into County select 2017, 112, 'Sulphur Springs', 'Hopkins', NULL, NULL, 'sheriff', 18, NULL
	insert into County select 2018, 113, 'Crockett', 'Houston', NULL, NULL, 'sheriff', 16, NULL
	insert into County select 2019, 114, 'Big Spring', 'Howard', NULL, NULL, 'sheriff', 1, NULL
	insert into County select 2020, 115, 'Sierra Blanca', 'Hudspeth', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2021, 116, 'Greenville', 'Hunt', NULL, NULL, 'sheriff', 3, NULL
	insert into County select 2022, 117, 'Stinnett', 'Hutchinson', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2023, 118, 'Mertzon', 'Irion', NULL, NULL, 'sheriff', 6, NULL
	insert into County select 2024, 119, 'Jacksboro', 'Jack', NULL, NULL, 'sheriff', 4, NULL
	insert into County select 2025, 12, 'Seymour', 'Baylor', NULL, NULL, 'sheriff', 7, NULL
	insert into County select 2026, 120, 'Edna', 'Jackson', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2027, 121, 'Jasper', 'Jasper', NULL, NULL, 'sheriff', 15, NULL
	insert into County select 2028, 122, 'Fort Davis', 'Jeff Davis', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2029, 123, 'Beaumont', 'Jefferson', NULL, NULL, NULL, 15, NULL
	insert into County select 2030, 124, 'Hebbronville', 'Jim Hogg', NULL, NULL, 'sheriff', 8, 'sheriff'
	insert into County select 2031, 125, 'Alice', 'JimWells', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2032, 126, 'Cleburne', 'Johnson', NULL, NULL, 'sheriff', 3, NULL
	insert into County select 2033, 127, 'Anson', 'Jones', NULL, NULL, 'sheriff', 1, 'sheriff'
	insert into County select 2034, 128, 'Karnes City', 'Karnes', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2035, 129, 'Kaufman', 'Kaufman', NULL, NULL, 'sheriff', 3, 'sheriff'
	insert into County select 2036, 13, 'Beeville', 'Bee', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2037, 130, 'Boerne', 'Kendall', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2038, 131, 'Sarita', 'Kenedy', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2039, 132, 'Jayton', 'Kent', NULL, NULL, 'sheriff', 5, 'sheriff'
	insert into County select 2040, 133, 'Kerrville', 'Kerr', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2041, 134, 'Junction', 'Kimble', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2042, 135, 'Guthrie', 'King', NULL, NULL, 'sheriff', 7, 'sheriff'
	insert into County select 2043, 136, 'Brackettville', 'Kinney', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2044, 137, 'Kingsville', 'Kleberg', NULL, NULL, 'sheriff', 8, 'sheriff'
	insert into County select 2045, 138, 'Benjamin', 'Knox', NULL, NULL, 'sheriff', 7, 'sheriff'
	insert into County select 2046, 139, 'Cotulla', 'LaSalle', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2047, 14, 'Belton', 'Bell', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2048, 140, 'Paris', 'Lamar', NULL, NULL, 'sheriff', 18, NULL
	insert into County select 2049, 141, 'Littlefield', 'Lamb', NULL, NULL, 'sheriff', 5, NULL
	insert into County select 2050, 142, 'Lampasas', 'Lampasas', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2051, 143, 'Hallettsville', 'Lavaca', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2052, 144, 'Giddings', 'Lee', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2053, 145, 'Centerville', 'Leon', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2054, 146, 'Liberty', 'Liberty', NULL, NULL, 'sheriff', 15, 'sheriff'
	insert into County select 2055, 147, 'Groesbeck', 'Limestone', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2056, 148, 'Lipscomb', 'Lipscomb', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2057, 149, 'George West', 'LiveOak', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2058, 15, 'San Antonio', 'Bexar', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2059, 150, 'Llano', 'Llano', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2060, 151, 'Mentone', 'Loving', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2061, 152, 'Lubbock', 'Lubbock', NULL, NULL, 'sheriff', 5, NULL
	insert into County select 2062, 153, 'Tahoka', 'Lynn', NULL, NULL, 'sheriff', 5, 'sheriff'
	insert into County select 2063, 154, 'Madisonville', 'Madison', NULL, NULL, 'constable', 8, NULL
	insert into County select 2064, 155, 'Jefferson', 'Marion', NULL, NULL, 'sheriff', 17, NULL
	insert into County select 2065, 156, 'Stanton', 'Martin', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2066, 157, 'Mason', 'Mason', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2067, 158, 'Bay City', 'Matagorda', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2068, 159, 'Eagle Pass', 'Maverick', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2069, 16, 'Johnson City', 'Blanco', NULL, NULL, NULL, 28, NULL
	insert into County select 2070, 160, 'Brady', 'McCulloch', 'Zane Brandenberger', 'Chief Appraiser', 'sheriff', 28, NULL
	insert into County select 2071, 161, 'Waco', 'McLennan', NULL, NULL, 'constable', 28, 'constable'
	insert into County select 2072, 162, 'Tilden', 'McMullen', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2073, 163, 'Hondo', 'Medina', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2074, 164, 'Menard', 'Menard', NULL, NULL, 'sheriff', 6, NULL
	insert into County select 2075, 165, 'Midland', 'Midland', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2076, 166, 'Cameron', 'Milam', NULL, NULL, 'constable', 28, 'sheriff'
	insert into County select 2077, 167, 'Goldthwaite', 'Mills', NULL, NULL, 'sheriff', 6, NULL
	insert into County select 2078, 168, 'Colorado City', 'Mitchell', NULL, NULL, 'sheriff', 1, 'sheriff'
	insert into County select 2079, 169, 'Montague', 'Montague', NULL, NULL, 'sheriff', 7, NULL
	insert into County select 2080, 17, 'Gail', 'Borden', NULL, NULL, 'sheriff', 5, NULL
	insert into County select 2081, 170, 'Conroe', 'Montgomery', NULL, NULL, NULL, 8, 'sheriff'
	insert into County select 2082, 171, 'Dumas', 'Moore', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2083, 172, 'Daingerfield', 'Morris', NULL, NULL, 'sheriff', 17, NULL
	insert into County select 2084, 173, 'Matador', 'Motley', NULL, NULL, 'sheriff', 5, NULL
	insert into County select 2085, 174, 'Nacogdoches', 'Nacogdoches', NULL, NULL, 'sheriff', 16, NULL
	insert into County select 2086, 175, 'Corsicana', 'Navarro', NULL, NULL, 'sheriff', 3, 'sheriff'
	insert into County select 2087, 176, 'Newton', 'Newton', NULL, NULL, 'sheriff', 15, 'sheriff'
	insert into County select 2088, 177, 'Sweetwater', 'Nolan', NULL, NULL, 'sheriff', 1, 'sheriff'
	insert into County select 2089, 178, 'Corpus Christi', 'Nueces', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2090, 179, 'Perryton', 'Ochiltree', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2091, 18, 'Meridian', 'Bosque', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2092, 180, 'Vega', 'Oldham', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2093, 181, 'Orange', 'Orange', NULL, NULL, 'sheriff', 15, NULL
	insert into County select 2094, 182, 'Palo Pinto', 'PaloPinto', NULL, NULL, 'sheriff', 4, NULL
	insert into County select 2095, 183, 'Carthage', 'Panola', NULL, NULL, 'sheriff', 21, NULL
	insert into County select 2096, 184, 'Weatherford', 'Parker', NULL, NULL, 'sheriff', 4, NULL
	insert into County select 2097, 185, 'Farwell', 'Parmer', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2098, 186, 'Fort Stockton', 'Pecos', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2099, 187, 'Livingston', 'Polk', NULL, NULL, 'sheriff', 16, NULL
	insert into County select 2100, 188, 'Amarillo', 'Potter', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2101, 189, 'Marfa', 'Presidio', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2102, 19, 'New Boston', 'Bowie', NULL, NULL, 'sheriff', 19, 'sheriff'
	insert into County select 2103, 190, 'Emory', 'Rains', NULL, NULL, 'sheriff', 21, NULL
	insert into County select 2104, 191, 'Canyon', 'Randall', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2105, 192, 'Big Lake', 'Reagan', NULL, NULL, 'sheriff', 6, NULL
	insert into County select 2106, 193, 'Leakey', 'Real', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2107, 194, 'Clarksville', 'RedRiver', NULL, NULL, 'sheriff', 19, NULL
	insert into County select 2108, 195, 'Pecos', 'Reeves', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2109, 196, 'Refugio', 'Refugio', NULL, NULL, 'sheriff', 8, 'sheriff'
	insert into County select 2110, 197, 'Miami', 'Roberts', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2111, 198, 'Franklin', 'Robertson', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2112, 199, 'Rockwall', 'Rockwall', NULL, NULL, 'sheriff', 3, NULL
	insert into County select 2113, 2, 'Andrews', 'Andrews', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2114, 20, 'Angleton', 'Brazoria', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2115, 200, 'Ballinger', 'Runnels', NULL, NULL, 'sheriff', 6, 'sheriff'
	insert into County select 2116, 201, 'Henderson', 'Rusk', NULL, NULL, 'sheriff', 21, NULL
	insert into County select 2117, 202, 'Hemphill', 'Sabine', NULL, NULL, 'sheriff', 16, NULL
	insert into County select 2118, 203, 'San Augustine', 'SanAugustine', NULL, NULL, 'sheriff', 16, NULL
	insert into County select 2119, 204, 'Coldspring', 'SanJacinto', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2120, 205, 'Sinton', 'SanPatricio', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2121, 206, 'San Saba', 'SanSaba', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2122, 207, 'Eldorado', 'Schleicher', NULL, NULL, 'sheriff', 6, NULL
	insert into County select 2123, 208, 'Snyder', 'Scurry', NULL, NULL, 'sheriff', 5, NULL
	insert into County select 2124, 209, 'Albany', 'Shackelford', NULL, NULL, 'sheriff', 1, 'sheriff'
	insert into County select 2125, 21, 'Bryan', 'Brazos', NULL, NULL, 'sheriff', 8, 'sheriff'
	insert into County select 2126, 210, 'Center', 'Shelby', NULL, NULL, 'sheriff', 16, NULL
	insert into County select 2127, 211, 'Stratford', 'Sherman', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2128, 212, 'Tyler', 'Smith', NULL, NULL, 'sheriff', 21, 'sheriff'
	insert into County select 2129, 213, 'Glen Rose', 'Somervell', NULL, NULL, 'sheriff', 4, NULL
	insert into County select 2130, 214, 'Rio Grande City', 'Starr', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2131, 215, 'Breckenridge', 'Stephens', NULL, NULL, 'sheriff', 1, 'sheriff'
	insert into County select 2132, 216, 'Sterling City', 'Sterling', NULL, NULL, 'sheriff', 6, NULL
	insert into County select 2133, 217, 'Aspermont', 'Stonewall', NULL, NULL, 'sheriff', 1, NULL
	insert into County select 2134, 218, 'Sonora', 'Sutton', NULL, NULL, 'sheriff', 6, 'sheriff'
	insert into County select 2135, 219, 'Tulia', 'Swisher', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2136, 22, 'Alpine', 'Brewster', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2137, 220, 'Fort Worth', 'Tarrant', NULL, NULL, NULL, 4, NULL
	insert into County select 2138, 221, 'Abilene', 'Taylor', NULL, NULL, 'constable', 1, 'sheriff'
	insert into County select 2139, 222, 'Sanderson', 'Terrell', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2140, 223, 'Brownfield', 'Terry', NULL, NULL, 'sheriff', 5, 'sheriff'
	insert into County select 2141, 224, 'Throckmorton', 'Throckmorton', NULL, NULL, 'sheriff', 1, NULL
	insert into County select 2142, 225, 'Mount Pleasant', 'Titus', NULL, NULL, 'sheriff', 19, NULL
	insert into County select 2143, 226, 'San Angelo', 'TomGreen', NULL, NULL, 'sheriff', 6, NULL
	insert into County select 2144, 227, 'Austin', 'Travis', NULL, NULL, NULL, 28, 'sheriff'
	insert into County select 2145, 228, 'Groveton', 'Trinity', NULL, NULL, 'sheriff', 16, NULL
	insert into County select 2146, 229, 'Woodville', 'Tyler', NULL, NULL, 'sheriff', 16, NULL
	insert into County select 2147, 23, 'Silverton', 'Briscoe', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2148, 230, 'Gilmer', 'Upshur', NULL, NULL, 'sheriff', 17, 'sheriff'
	insert into County select 2149, 231, 'Rankin', 'Upton', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2150, 232, 'Uvalde', 'Uvalde', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2151, 233, 'Del Rio', 'ValVerde', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2152, 234, 'Canton', 'Van Zandt', NULL, NULL, 'sheriff', 21, 'sheriff'
	insert into County select 2153, 235, 'Victoria', 'Victoria', NULL, NULL, NULL, 8, NULL
	insert into County select 2154, 236, 'Huntsville', 'Walker', NULL, NULL, 'constable', 8, 'sheriff'
	insert into County select 2155, 237, 'Hempstead', 'Waller', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2156, 238, 'Monahans', 'Ward', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2157, 239, 'Brenham', 'Washington', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2158, 24, 'Falfurrias', 'Brooks', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2159, 240, 'Laredo', 'Webb', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2160, 241, 'Wharton', 'Wharton', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2161, 242, 'Wheeler', 'Wheeler', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2162, 243, 'Wichita Falls', 'Wichita', NULL, NULL, 'sheriff', 7, NULL
	insert into County select 2163, 244, 'Vernon', 'Wilbarger', NULL, NULL, 'sheriff', 7, 'sheriff'
	insert into County select 2164, 245, 'Raymondville', 'Willacy', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2165, 246, 'Georgetown', 'Williamson', NULL, NULL, 'constable', 28, 'constable'
	insert into County select 2166, 247, 'Floresville', 'Wilson', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2167, 248, 'Kermit', 'Winkler', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2168, 249, 'Decatur', 'Wise', NULL, NULL, 'sheriff', 4, NULL
	insert into County select 2169, 25, 'Brownwood', 'Brown', NULL, NULL, 'sheriff', 6, NULL
	insert into County select 2170, 250, 'Quitman', 'Wood', NULL, NULL, 'sheriff', 21, NULL
	insert into County select 2171, 251, 'Plains', 'Yoakum', NULL, NULL, 'sheriff', 5, NULL
	insert into County select 2172, 252, 'Graham', 'Young', NULL, NULL, 'sheriff', 7, NULL
	insert into County select 2173, 253, 'Zapata', 'Zapata', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2174, 254, 'Crystal City', 'Zavala', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2175, 255, NULL, 'dummy', NULL, NULL, NULL, NULL, NULL
	insert into County select 2176, 26, 'Caldwell', 'Burleson', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2177, 27, 'Burnet', 'Burnet', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2178, 28, 'Lockhart', 'Caldwell', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2179, 29, 'Port Lavaca', 'Calhoun', NULL, NULL, 'sheriff', 8, 'sheriff'
	insert into County select 2180, 3, 'Lufkin', 'Angelina', NULL, NULL, 'sheriff', 16, NULL
	insert into County select 2181, 30, 'Baird', 'Callahan', NULL, NULL, 'sheriff', 1, 'sheriff'
	insert into County select 2182, 31, 'Brownsville', 'Cameron', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2183, 32, 'Pittsburg', 'Camp', NULL, NULL, 'sheriff', 17, NULL
	insert into County select 2184, 33, 'Panhandle', 'Carson', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2185, 34, 'Linden', 'Cass', NULL, NULL, 'sheriff', 17, NULL
	insert into County select 2186, 35, 'Dimmitt', 'Castro', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2187, 36, 'Anahuac', 'Chambers', NULL, NULL, 'sheriff', 8, 'sheriff'
	insert into County select 2188, 37, 'Rusk', 'Cherokee', NULL, NULL, 'sheriff', 21, 'sheriff'
	insert into County select 2189, 38, 'Childress', 'Childress', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2190, 39, 'Henrietta', 'Clay', NULL, NULL, 'sheriff', 7, NULL
	insert into County select 2191, 4, 'Rockport', 'Aransas', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2192, 40, 'Morton', 'Cochran', NULL, NULL, 'sheriff', 5, NULL
	insert into County select 2193, 41, 'Robert Lee', 'Coke', NULL, NULL, 'sheriff', 6, 'sheriff'
	insert into County select 2194, 42, 'Coleman', 'Coleman', NULL, NULL, 'sheriff', 6, NULL
	insert into County select 2195, 43, 'McKinney', 'Collin', NULL, NULL, 'sheriff', 18, 'sheriff'
	insert into County select 2196, 44, 'Wellington', 'Collingsworth', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2197, 45, 'Columbus', 'Colorado', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2198, 46, 'New Braunfels', 'Comal', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2199, 47, 'Comanche', 'Comanche', NULL, NULL, 'constable', 4, 'sheriff'
	insert into County select 2200, 48, 'Paint Rock', 'Concho', NULL, NULL, 'sheriff', 6, NULL
	insert into County select 2201, 49, 'Gainesville', 'Cooke', NULL, NULL, 'sheriff', 18, NULL
	insert into County select 2202, 5, 'Archer City', 'Archer', NULL, NULL, 'sheriff', 7, NULL
	insert into County select 2203, 50, 'Gatesville', 'Coryell', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2204, 51, 'Paducah', 'Cottle', NULL, NULL, 'sheriff', 7, NULL
	insert into County select 2205, 52, 'Crane', 'Crane', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2206, 53, 'Ozona', 'Crockett', NULL, NULL, 'sheriff', 6, 'sheriff'
	insert into County select 2207, 54, 'Crosbyton', 'Crosby', NULL, NULL, 'sheriff', 5, NULL
	insert into County select 2208, 55, 'Van Horn', 'Culberson', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2209, 56, 'Dalhart', 'Dallam', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2210, 57, 'Dallas', 'Dallas', NULL, NULL, NULL, 3, 'sheriff'
	insert into County select 2211, 58, 'Lamesa', 'Dawson', NULL, NULL, 'sheriff', 5, NULL
	insert into County select 2212, 59, 'Hereford', 'DeafSmith', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2213, 6, 'Claude', 'Armstrong', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2214, 60, 'Cooper', 'Delta', NULL, NULL, 'sheriff', 18, NULL
	insert into County select 2215, 61, 'Denton', 'Denton', NULL, NULL, NULL, 18, 'sheriff'
	insert into County select 2216, 62, 'Cuero', 'DeWitt', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2217, 63, 'Dickens', 'Dickens', NULL, NULL, 'sheriff', 5, NULL
	insert into County select 2218, 64, 'Carrizo Springs', 'Dimmit', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2219, 65, 'Clarendon', 'Donley', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2220, 66, 'San Diego', 'Duval', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2221, 67, 'Eastland', 'Eastland', NULL, NULL, 'sheriff', 1, 'sheriff'
	insert into County select 2222, 68, 'Odessa', 'Ector', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2223, 69, 'Rocksprings', 'Edwards', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2224, 7, 'Jourdanton', 'Atascosa', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2225, 70, 'El Paso', 'ElPaso', NULL, NULL, 'sheriff', 3, NULL
	insert into County select 2226, 71, 'Waxahachie', 'Ellis', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2227, 72, 'Stephenville', 'Erath', NULL, NULL, 'sheriff', 4, 'sheriff'
	insert into County select 2228, 73, 'Marlin', 'Falls', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2229, 74, 'Bonham', 'Fannin', NULL, NULL, 'sheriff', 18, NULL
	insert into County select 2230, 75, 'La Grange', 'Fayette', NULL, NULL, 'sheriff', 8, 'sheriff'
	insert into County select 2231, 76, 'Roby', 'Fisher', NULL, NULL, 'sheriff', 1, NULL
	insert into County select 2232, 77, 'Floydada', 'Floyd', NULL, NULL, 'sheriff', 5, 'sheriff'
	insert into County select 2233, 78, 'Crowell', 'Foard', NULL, NULL, 'sheriff', 7, 'sheriff'
	insert into County select 2234, 79, 'Richmond', 'FortBend', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2235, 8, 'Bellville', 'Austin', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2236, 80, 'Mount Vernon', 'Franklin', NULL, NULL, 'sheriff', 19, NULL
	insert into County select 2237, 81, 'Fairfield', 'Freestone', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2238, 82, 'Pearsall', 'Frio', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2239, 83, 'Seminole', 'Gaines', NULL, NULL, 'sheriff', 5, NULL
	insert into County select 2240, 84, 'Galveston', 'Galveston', NULL, NULL, 'sheriff', 8, 'sheriff'
	insert into County select 2241, 85, 'Post', 'Garza', NULL, NULL, 'sheriff', 5, NULL
	insert into County select 2242, 86, 'Fredericksburg', 'Gillespie', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2243, 87, 'Garden City', 'Glasscock', NULL, NULL, 'sheriff', 6, NULL
	insert into County select 2244, 88, 'Goliad', 'Goliad', NULL, NULL, 'sheriff', 8, NULL
	insert into County select 2245, 89, 'Gonzales', 'Gonzales', NULL, NULL, 'sheriff', 28, NULL
	insert into County select 2246, 9, 'Muleshoe', 'Bailey', NULL, NULL, 'sheriff', 5, NULL
	insert into County select 2247, 90, 'Pampa', 'Gray', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2248, 91, 'Sherman', 'Grayson', NULL, NULL, 'sheriff', 18, 'sheriff'
	insert into County select 2249, 92, 'Longview', 'Gregg', NULL, NULL, 'sheriff', 21, 'sheriff'
	insert into County select 2250, 93, 'Anderson', 'Grimes', NULL, NULL, NULL, 8, 'constable'
	insert into County select 2251, 94, 'Seguin', 'Guadalupe', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2252, 95, 'Plainview', 'Hale', NULL, NULL, 'sheriff', 5, 'sheriff'
	insert into County select 2253, 96, 'Memphis', 'Hall', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2254, 97, 'Hamilton', 'Hamilton', NULL, NULL, 'sheriff', 28, 'sheriff'
	insert into County select 2255, 98, 'Spearman', 'Hansford', NULL, NULL, 'sheriff', 2, NULL
	insert into County select 2256, 99, 'Quanah', 'Hardeman', NULL, NULL, 'sheriff', 7, 'sheriff'
end		
