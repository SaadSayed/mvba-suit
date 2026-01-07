-- this only gets run against an empty database e.g. the build machine
IF not exists (
select * 
from Newspaper
)
begin
	insert into Newspaper select 4004, 58, 'Palestine Herald Press', NULL, 2002
	insert into Newspaper select 4005, 69, 'Silsbee Bee', NULL, 2004
	insert into Newspaper select 4006, 49, 'Marshall News Messenger', 'Alternate Fax (903) 935-6255', 2006
	insert into Newspaper select 4007, 33, 'Haskell Free Press', NULL, 2008
	insert into Newspaper select 4008, 67, 'San Marcos Daily Record', NULL, 2009
	insert into Newspaper select 4009, 4, 'Athens Daily Review', NULL, 2011
	insert into Newspaper select 4010, 37, 'Hillsboro Reporter', NULL, 2013
	insert into Newspaper select 4011, 7, 'Bastrop Advertiser', 'This is the paper for almost all publications; Deadline for Thursday publication is Friday; deadline for Saturday publication is Wednesday', 2014
	insert into Newspaper select 4012, 25, 'Elgin Courier', 'This paper occasionally used in special circumstances', 2014
	insert into Newspaper select 4013, 55, 'Mountain Dispatch', NULL, 2027
	insert into Newspaper select 4014, 103, 'Jeff Davis County Mountain Dispatch', NULL, 2028
	insert into Newspaper select 4015, 34, 'Hebbronville View', NULL, 2029
	insert into Newspaper select 4016, 101, 'Western Observer', NULL, 2033
	insert into Newspaper select 4017, 40, 'Kaufman Herald', NULL, 2035
	insert into Newspaper select 4018, 76, 'Terrell Tribune', NULL, 2035
	insert into Newspaper select 4019, 80, 'The Boerne Star', NULL, 2037
	insert into Newspaper select 4020, 84, 'The Hill Country Recorder', NULL, 2037
	insert into Newspaper select 4021, 95, 'The Texas Spur', NULL, 2039
	insert into Newspaper select 4022, 41, 'Kerrville Daily Times', NULL, 2040
	insert into Newspaper select 4023, 88, 'The Mountain Sun', NULL, 2040
	insert into Newspaper select 4024, 86, 'The Junction Eagle', NULL, 2041
	insert into Newspaper select 4025, 43, 'Kingsville Record-Bishop News', NULL, 2044
	insert into Newspaper select 4026, 87, 'The Knox County News', 'Publish in this paper for all except property in Munday/Goree', 2045
	insert into Newspaper select 4027, 89, 'The Munday Courier', 'Publish in this paper for property in Munday and Goree', 2045
	insert into Newspaper select 4028, 42, 'Killeen Daily Herald', 'Killeen, Harker Heights, Nolanville properties published in Killeen, all others in Temple. If less than 5 properties in sale, all published in Temple paper.', 2047
	insert into Newspaper select 4029, 74, 'Temple Daily Telegram', 'All properties except Killeen, Harker Heights and Nolanville published in this paper.', 2047
	insert into Newspaper select 4030, 11, 'Buffalo Press', NULL, 2053
	insert into Newspaper select 4031, 13, 'Centerville News', NULL, 2053
	insert into Newspaper select 4032, 39, 'Jewett Messenger', NULL, 2053
	insert into Newspaper select 4033, 44, 'Liberty Vindicator', NULL, 2054
	insert into Newspaper select 4034, 31, 'Groesbeck Journal', NULL, 2055
	insert into Newspaper select 4035, 52, 'Mexia Daily News', NULL, 2055
	insert into Newspaper select 4036, 20, 'Commercial Recorder', NULL, 2058
	insert into Newspaper select 4037, 45, 'Llano News', NULL, 2059
	insert into Newspaper select 4038, 47, 'Lynn County News', NULL, 2062
	insert into Newspaper select 4039, 100, 'Waco Tribune-Herald', NULL, 2071
	insert into Newspaper select 4040, 53, 'Midland Reporter-Telegram', NULL, 2075
	insert into Newspaper select 4041, 12, 'Cameron Herald', NULL, 2076
	insert into Newspaper select 4042, 65, 'Rockdale Reporter', 'publish Rockdale sale property in this paper 1 time (2nd pub date)', 2076
	insert into Newspaper select 4043, 18, 'Colorado City Record', NULL, 2078
	insert into Newspaper select 4044, 81, 'The Conroe Courier', NULL, 2081
	insert into Newspaper select 4045, 21, 'Corsicana Daily Sun', NULL, 2086
	insert into Newspaper select 4046, 90, 'The Newton County News', NULL, 2087
	insert into Newspaper select 4047, 72, 'Sweetwater Reporter News', NULL, 2088
	insert into Newspaper select 4048, 16, 'Clifton Record', NULL, 2091
	insert into Newspaper select 4049, 93, 'The Pioneer', NULL, 2098
	insert into Newspaper select 4050, 61, 'Presidio International', 'Use for Presidio ISD', 2101
	insert into Newspaper select 4051, 79, 'The Big Bend Sentinel', 'Use for Marfa ISD', 2101
	insert into Newspaper select 4052, 15, 'Citizens Tribune', NULL, 2102
	insert into Newspaper select 4053, 77, 'Texarkana Gazette', 'Only publish in this paper if all property in sale is located in Texarkana', 2102
	insert into Newspaper select 4054, 63, 'Real County American Newspaper', NULL, 2106
	insert into Newspaper select 4055, 59, 'Pecos Enterprise', NULL, 2108
	insert into Newspaper select 4056, 64, 'Refugio County Advantage Press', NULL, 2109
	insert into Newspaper select 4057, 6, 'Ballinger Ledger', 'Use for Ballinger ISD or anything not in Winters or Miles', 2115
	insert into Newspaper select 4058, 54, 'Miles Messenger', 'Use for Miles ISD', 2115
	insert into Newspaper select 4059, 96, 'The Winters Enterprise', 'Use for Winters ISD', 2115
	insert into Newspaper select 4060, 1, 'Albany News', NULL, 2124
	insert into Newspaper select 4061, 10, 'Bryan Eagle', NULL, 2125
	insert into Newspaper select 4062, 97, 'Tyler Morning Telegraph', NULL, 2128
	insert into Newspaper select 4063, 8, 'Breckenridge American', NULL, 2131
	insert into Newspaper select 4064, 82, 'The Devil''s River News', NULL, 2134
	insert into Newspaper select 4065, 2, 'Alpine Avalanche', NULL, 2136
	insert into Newspaper select 4066, 51, 'Merkel Mail', NULL, 2138
	insert into Newspaper select 4067, 75, 'Terrell County News Leader', NULL, 2139
	insert into Newspaper select 4068, 9, 'Brownfield News', NULL, 2140
	insert into Newspaper select 4069, 5, 'Austin American-Statesman', NULL, 2144
	insert into Newspaper select 4070, 30, 'Gilmer Mirror', NULL, 2148
	insert into Newspaper select 4071, 98, 'Van Zandt News', NULL, 2151
	insert into Newspaper select 4072, 85, 'The Huntsville Item', NULL, 2154
	insert into Newspaper select 4073, 99, 'Vernon Daily Record', NULL, 2163
	insert into Newspaper select 4074, 102, 'Williamson County Sun', NULL, 2165
	insert into Newspaper select 4075, 14, 'Citizens Gazette', NULL, 2177
	insert into Newspaper select 4076, 60, 'Port Lavaca Wave', 'Physical Address: 107 E. Austin Street', 2179
	insert into Newspaper select 4077, 17, 'Clyde Journal', NULL, 2181
	insert into Newspaper select 4078, 3, 'Anahuac Progress', NULL, 2187
	insert into Newspaper select 4079, 38, 'Jacksonville Daily Progress', NULL, 2188
	insert into Newspaper select 4080, 57, 'Observer-Enterprise', NULL, 2193
	insert into Newspaper select 4081, 50, 'McKinney Daily Courier Gazette', NULL, 2195
	insert into Newspaper select 4082, 36, 'Herald-Zeitung', NULL, 2198
	insert into Newspaper select 4083, 19, 'Comanche Chief', NULL, 2199
	insert into Newspaper select 4084, 29, 'Gatesville Messenger', NULL, 2203
	insert into Newspaper select 4085, 91, 'The Ozona Stockman', NULL, 2206
	insert into Newspaper select 4086, 22, 'Daily Commercial Record', NULL, 2210
	insert into Newspaper select 4087, 23, 'Denton Record-Chronicle', NULL, 2215
	insert into Newspaper select 4088, 24, 'Eastland Telegram', NULL, 2221
	insert into Newspaper select 4089, 78, 'Texas Mohair Weekly', NULL, 2223
	insert into Newspaper select 4090, 94, 'The Pleasanton Express', 'Deadline is day before publication', 2224
	insert into Newspaper select 4091, 71, 'Stephenville Empire-Tribune', NULL, 2227
	insert into Newspaper select 4092, 48, 'Marlin Democrat', NULL, 2228
	insert into Newspaper select 4093, 66, 'Rosebud News', NULL, 2228
	insert into Newspaper select 4094, 83, 'The Fayette County Record', NULL, 2230
	insert into Newspaper select 4095, 27, 'Foard County News', 'Closed July 4th Week and Week of Christmas', 2233
	insert into Newspaper select 4096, 26, 'Fairfield Recorder', NULL, 2237
	insert into Newspaper select 4097, 73, 'Teague Chronicle', NULL, 2237
	insert into Newspaper select 4098, 28, 'Galveston Daily News', NULL, 2240
	insert into Newspaper select 4099, 35, 'Herald Democrat', NULL, 2248
	insert into Newspaper select 4100, 46, 'Longview News Journal', NULL, 2249
	insert into Newspaper select 4101, 56, 'Navasota Examiner', NULL, 2250
	insert into Newspaper select 4102, 68, 'Seguin Gazette Enterprise', NULL, 2251
	insert into Newspaper select 4103, 32, 'Hamilton Herald News', NULL, 2254
	insert into Newspaper select 4104, 62, 'Quanah Tribune Chief', NULL, 2256
	insert into Newspaper select 20020, 70, 'Smithville Times', 'This paper occasionally used in special circumstances', 2014
	insert into Newspaper select 62062, 124, 'Hubbard City News', NULL, 2013
	insert into Newspaper select 62063, 123, 'Meridian Tribune', 'Deadline: Noon Friday before publication', 2091
	insert into Newspaper select 15860845, 143, 'The Brady Standard', 'Deadline to email is 5pm on Monday, prefers PDF format', 2070
end		
