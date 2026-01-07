-- this only gets run against an empty database e.g. the build machine
IF not exists (
select * 
from StateCourt
)
begin
	insert into StateCourt select 1001, 1, '102nd', 'district'
	insert into StateCourt select 1002, 10, '12th', 'district'
	insert into StateCourt select 1003, 100, '66th', 'district'
	insert into StateCourt select 1004, 101, '71st', 'district'
	insert into StateCourt select 1005, 102, '73rd', 'district'
	insert into StateCourt select 1006, 103, '75th', 'district'
	insert into StateCourt select 1007, 104, '77th', 'district'
	insert into StateCourt select 1008, 105, '7th', 'district'
	insert into StateCourt select 1009, 106, '81st', 'district'
	insert into StateCourt select 1010, 107, '82nd', 'district'
	insert into StateCourt select 1011, 108, '83rd', 'district'
	insert into StateCourt select 1012, 109, '85th', 'district'
	insert into StateCourt select 1013, 11, '131st', 'district'
	insert into StateCourt select 1014, 110, '86th', 'district'
	insert into StateCourt select 1015, 111, '87th', 'district'
	insert into StateCourt select 1016, 112, '88th', 'district'
	insert into StateCourt select 1017, 113, '90th', 'district'
	insert into StateCourt select 1018, 114, '91st', 'district'
	insert into StateCourt select 1019, 115, '9th', 'district'
	insert into StateCourt select 1020, 12, '135th', 'district'
	insert into StateCourt select 1021, 13, '13th', 'district'
	insert into StateCourt select 1022, 14, '142nd', 'district'
	insert into StateCourt select 1023, 15, '143rd', 'district'
	insert into StateCourt select 1024, 16, '150th', 'district'
	insert into StateCourt select 1025, 17, '155th', 'district'
	insert into StateCourt select 1026, 18, '158th', 'district'
	insert into StateCourt select 1027, 19, '15th', 'district'
	insert into StateCourt select 1028, 2, '104th', 'district'
	insert into StateCourt select 1029, 20, '166th', 'district'
	insert into StateCourt select 1030, 21, '169th', 'district'
	insert into StateCourt select 1031, 22, '16th', 'district'
	insert into StateCourt select 1032, 23, '170th', 'district'
	insert into StateCourt select 1033, 24, '173rd', 'district'
	insert into StateCourt select 1034, 25, '198th', 'district'
	insert into StateCourt select 1035, 26, '199th', 'district'
	insert into StateCourt select 1036, 27, '1-A', 'district'
	insert into StateCourt select 1037, 28, '1st', 'district'
	insert into StateCourt select 1038, 29, '202nd', 'district'
	insert into StateCourt select 1039, 3, '105th', 'district'
	insert into StateCourt select 1040, 30, '207th', 'district'
	insert into StateCourt select 1041, 31, '20th', 'district'
	insert into StateCourt select 1042, 32, '211th', 'district'
	insert into StateCourt select 1043, 33, '216th', 'district'
	insert into StateCourt select 1044, 34, '218th', 'district'
	insert into StateCourt select 1045, 35, '219th', 'district'
	insert into StateCourt select 1046, 36, '21st', 'district'
	insert into StateCourt select 1047, 37, '220th', 'district'
	insert into StateCourt select 1048, 38, '221st', 'district'
	insert into StateCourt select 1049, 386, '304', 'County Court At Law'
	insert into StateCourt select 1050, 387, '123', 'County Court At Law'
	insert into StateCourt select 1051, 388, '30th', 'County Court At Law'
	insert into StateCourt select 1052, 389, '22nd', 'County Court At Law'
	insert into StateCourt select 1053, 39, '224th', 'district'
	insert into StateCourt select 1054, 4, '106th', 'district'
	insert into StateCourt select 1055, 40, '225th', 'district'
	insert into StateCourt select 1056, 41, '229th', 'district'
	insert into StateCourt select 1057, 42, '22nd', 'district'
	insert into StateCourt select 1058, 43, '238th', 'district'
	insert into StateCourt select 1059, 44, '241st', 'district'
	insert into StateCourt select 1060, 45, '24th', 'district'
	insert into StateCourt select 1061, 46, '253rd', 'district'
	insert into StateCourt select 1062, 47, '259th', 'district'
	insert into StateCourt select 1063, 48, '25th', 'district'
	insert into StateCourt select 1064, 49, '266th', 'district'
	insert into StateCourt select 1065, 5, '112th', 'district'
	insert into StateCourt select 1066, 50, '267th', 'district'
	insert into StateCourt select 1067, 51, '26th', 'district'
	insert into StateCourt select 1068, 52, '272nd', 'district'
	insert into StateCourt select 1069, 53, '274th', 'district'
	insert into StateCourt select 1070, 54, '277th', 'district'
	insert into StateCourt select 1071, 55, '278th', 'district'
	insert into StateCourt select 1072, 56, '284th', 'district'
	insert into StateCourt select 1073, 57, '285th', 'district'
	insert into StateCourt select 1074, 58, '288th', 'district'
	insert into StateCourt select 1075, 59, '294th', 'district'
	insert into StateCourt select 1076, 6, '114th', 'district'
	insert into StateCourt select 1077, 60, '296th', 'district'
	insert into StateCourt select 1078, 61, '2nd', 'district'
	insert into StateCourt select 1079, 62, '32nd', 'district'
	insert into StateCourt select 1080, 63, '335th', 'district'
	insert into StateCourt select 1081, 64, '336th', 'district'
	insert into StateCourt select 1082, 65, '33rd', 'district'
	insert into StateCourt select 1083, 66, '344th', 'district'
	insert into StateCourt select 1084, 67, '349th', 'district'
	insert into StateCourt select 1085, 68, '350th', 'district'
	insert into StateCourt select 1086, 69, '356th', 'district'
	insert into StateCourt select 1087, 7, '115th', 'district'
	insert into StateCourt select 1088, 70, '359th', 'district'
	insert into StateCourt select 1089, 71, '361st', 'district'
	insert into StateCourt select 1090, 72, '362nd', 'district'
	insert into StateCourt select 1091, 73, '366th', 'district'
	insert into StateCourt select 1092, 74, '367th', 'district'
	insert into StateCourt select 1093, 75, '368th', 'district'
	insert into StateCourt select 1094, 76, '369th', 'district'
	insert into StateCourt select 1095, 77, '37th', 'district'
	insert into StateCourt select 1096, 78, '380th', 'district'
	insert into StateCourt select 1097, 79, '385th', 'district'
	insert into StateCourt select 1098, 8, '119th', 'district'
	insert into StateCourt select 1099, 80, '38th', 'district'
	insert into StateCourt select 1100, 81, '392nd', 'district'
	insert into StateCourt select 1101, 82, '393rd', 'district'
	insert into StateCourt select 1102, 83, '394th', 'district'
	insert into StateCourt select 1103, 84, '39th', 'district'
	insert into StateCourt select 1104, 85, '3rd', 'district'
	insert into StateCourt select 1105, 86, '401st', 'district'
	insert into StateCourt select 1106, 87, '407th', 'district'
	insert into StateCourt select 1107, 88, '408th', 'district'
	insert into StateCourt select 1108, 89, '410th', 'district'
	insert into StateCourt select 1109, 896, '10th', 'district'
	insert into StateCourt select 1110, 897, '56th', 'district'
	insert into StateCourt select 1111, 898, '122nd', 'district'
	insert into StateCourt select 1112, 899, '212th', 'district'
	insert into StateCourt select 1113, 9, '121st', 'district'
	insert into StateCourt select 1114, 90, '42nd', 'district'
	insert into StateCourt select 1115, 900, '306th', 'district'
	insert into StateCourt select 1116, 901, '405th', 'district'
	insert into StateCourt select 1117, 902, '321st', 'district'
	insert into StateCourt select 1118, 91, '45th', 'district'
	insert into StateCourt select 1119, 916, '19th', 'district'
	insert into StateCourt select 1120, 917, '74th', 'district'
	insert into StateCourt select 1121, 918, '414th', 'district'
	insert into StateCourt select 1122, 92, '46th', 'district'
	insert into StateCourt select 1123, 93, '50th', 'district'
	insert into StateCourt select 1124, 939, '110th', 'district'
	insert into StateCourt select 1125, 94, '51st', 'district'
	insert into StateCourt select 1126, 95, '52nd', 'district'
	insert into StateCourt select 1127, 96, '57th', 'district'
	insert into StateCourt select 1128, 97, '59th', 'district'
	insert into StateCourt select 1129, 98, '5th', 'district'
	insert into StateCourt select 1130, 99, '63rd', 'district'
	insert into StateCourt select 60060, 959, '433rd', 'district'
	insert into StateCourt select 60061, 979, '416th', 'district'
	insert into StateCourt select 60062, 980, '417th', 'district'
	insert into StateCourt select 60063, 981, '429th', 'district'
	insert into StateCourt select 60064, 982, '441st', 'district'
	insert into StateCourt select 60065, 983, '506th', 'district'
	insert into StateCourt select 60066, 984, '2', 'County Court At Law'
	insert into StateCourt select 215215, 999, '27th', 'district'
	insert into StateCourt select 274274, 1019, '428th', 'district'
	insert into StateCourt select 274275, 1020, '431st', 'district'
	insert into StateCourt select 757757, 1039, '438th', 'district'
	insert into StateCourt select 2673671, 1059, '236th', 'district'
	insert into StateCourt select 3702699, 1079, '235th', 'district'
	insert into StateCourt select 3702700, 1080, '116th', 'district'
	insert into StateCourt select 3702701, 1081, '70th', 'district'
	insert into StateCourt select 3702702, 1082, '161st', 'district'
	insert into StateCourt select 3702703, 1083, '244th', 'district'
	insert into StateCourt select 3702704, 1084, '358th', 'district'
	insert into StateCourt select 3702705, 1087, '397th', 'district'
	insert into StateCourt select 3702706, 1088, '18th', 'district'
	insert into StateCourt select 3702707, 1089, '413th', 'district'
	insert into StateCourt select 3702708, 1090, '43rd', 'district'
	insert into StateCourt select 5121116, 1099, '58th', 'district'
	insert into StateCourt select 5121117, 1100, '60th', 'district'
	insert into StateCourt select 5121118, 1101, '136th', 'district'
	insert into StateCourt select 5121119, 1102, '172nd', 'district'
	insert into StateCourt select 6816810, 1119, '53rd', 'district'
	insert into StateCourt select 6816811, 1120, '98th', 'district'
	insert into StateCourt select 6816812, 1121, '126th', 'district'
	insert into StateCourt select 6816813, 1122, '200th', 'district'
	insert into StateCourt select 6816814, 1123, '201st', 'district'
	insert into StateCourt select 6816815, 1124, '250th', 'district'
	insert into StateCourt select 6816816, 1139, '261st', 'district'
	insert into StateCourt select 6816817, 1140, '345th', 'district'
	insert into StateCourt select 6816818, 1141, '353rd', 'district'
	insert into StateCourt select 6816819, 1142, '419th', 'district'
	insert into StateCourt select 7110103, 1159, '249th', 'district'
	insert into StateCourt select 8360352, 1179, '0', 'County Court At Law'
	insert into StateCourt select 8360353, 1180, '424th', 'district'
	insert into StateCourt select 9285276, 1199, '40th', 'district'
	insert into StateCourt select 10936926, 1219, '677th', 'district'
	insert into StateCourt select 15098083, 1519, '35th', 'district'


	insert into StateCourtCounty select (select top 1 id from County where name = 'Anderson'), 1084
	insert into StateCourtCounty select (select top 1 id from County where name = 'Anderson'), 1094
	insert into StateCourtCounty select (select top 1 id from County where name = 'Anderson'), 1104
	insert into StateCourtCounty select (select top 1 id from County where name = 'Anderson'), 1015
	insert into StateCourtCounty select (select top 1 id from County where name = 'Hardin'), 1086
	insert into StateCourtCounty select (select top 1 id from County where name = 'Hardin'), 1016
	insert into StateCourtCounty select (select top 1 id from County where name = 'Harrison'), 1004
	insert into StateCourtCounty select (select top 1 id from County where name = 'Haskell'), 1103
	insert into StateCourtCounty select (select top 1 id from County where name = 'Hays'), 1040
	insert into StateCourtCounty select (select top 1 id from County where name = 'Hays'), 1057
	insert into StateCourtCounty select (select top 1 id from County where name = 'Hays'), 1069
	insert into StateCourtCounty select (select top 1 id from County where name = 'Henderson'), 1033
	insert into StateCourtCounty select (select top 1 id from County where name = 'Henderson'), 1100
	insert into StateCourtCounty select (select top 1 id from County where name = 'Henderson'), 1104
	insert into StateCourtCounty select (select top 1 id from County where name = 'Hill'), 1003
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bastrop'), 1046
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bastrop'), 1080
	insert into StateCourtCounty select (select top 1 id from County where name = 'Jeff Davis'), 1102
	insert into StateCourtCounty select (select top 1 id from County where name = 'Jim Hogg'), 1056
	insert into StateCourtCounty select (select top 1 id from County where name = 'Jones'), 1062
	insert into StateCourtCounty select (select top 1 id from County where name = 'Kaufman'), 1014
	insert into StateCourtCounty select (select top 1 id from County where name = 'Kent'), 1103
	insert into StateCourtCounty select (select top 1 id from County where name = 'Kerr'), 1034
	insert into StateCourtCounty select (select top 1 id from County where name = 'Kerr'), 1043
	insert into StateCourtCounty select (select top 1 id from County where name = 'Kimble'), 1034
	insert into StateCourtCounty select (select top 1 id from County where name = 'King'), 1123
	insert into StateCourtCounty select (select top 1 id from County where name = 'Kleberg'), 1039
	insert into StateCourtCounty select (select top 1 id from County where name = 'Knox'), 1123
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bell'), 1030
	insert into StateCourtCounty select (select top 1 id from County where name = 'Leon'), 1002
	insert into StateCourtCounty select (select top 1 id from County where name = 'Leon'), 1071
	insert into StateCourtCounty select (select top 1 id from County where name = 'Leon'), 1015
	insert into StateCourtCounty select (select top 1 id from County where name = 'Liberty'), 1061
	insert into StateCourtCounty select (select top 1 id from County where name = 'Liberty'), 1006
	insert into StateCourtCounty select (select top 1 id from County where name = 'Limestone'), 1007
	insert into StateCourtCounty select (select top 1 id from County where name = 'Limestone'), 1015
	insert into StateCourtCounty select (select top 1 id from County where name = 'Tarrant'), 2673671
	insert into StateCourtCounty select (select top 1 id from County where name = 'Cooke'), 3702699
	insert into StateCourtCounty select (select top 1 id from County where name = 'Dallas'), 3702700
	insert into StateCourtCounty select (select top 1 id from County where name = 'Ellis'), 3702701
	insert into StateCourtCounty select (select top 1 id from County where name = 'Ellis'), 3702702
	insert into StateCourtCounty select (select top 1 id from County where name = 'Ellis'), 3702703
	insert into StateCourtCounty select (select top 1 id from County where name = 'Ellis'), 3702704
	insert into StateCourtCounty select (select top 1 id from County where name = 'Grayson'), 1027
	insert into StateCourtCounty select (select top 1 id from County where name = 'Grayson'), 1081
	insert into StateCourtCounty select (select top 1 id from County where name = 'Grayson'), 1128
	insert into StateCourtCounty select (select top 1 id from County where name = 'Grayson'), 3702705
	insert into StateCourtCounty select (select top 1 id from County where name = 'Johnson'), 3702706
	insert into StateCourtCounty select (select top 1 id from County where name = 'Johnson'), 3702707
	insert into StateCourtCounty select (select top 1 id from County where name = 'Llano'), 1082
	insert into StateCourtCounty select (select top 1 id from County where name = 'Lynn'), 1054
	insert into StateCourtCounty select (select top 1 id from County where name = 'McLennan'), 1032
	insert into StateCourtCounty select (select top 1 id from County where name = 'McLennan'), 1119
	insert into StateCourtCounty select (select top 1 id from County where name = 'McLennan'), 1120
	insert into StateCourtCounty select (select top 1 id from County where name = 'McLennan'), 1121
	insert into StateCourtCounty select (select top 1 id from County where name = 'Hays'), 274274
	insert into StateCourtCounty select (select top 1 id from County where name = 'Leon'), 60065
	insert into StateCourtCounty select (select top 1 id from County where name = 'Collin'), 1035
	insert into StateCourtCounty select (select top 1 id from County where name = 'Milam'), 1041
	insert into StateCourtCounty select (select top 1 id from County where name = 'Mitchell'), 1079
	insert into StateCourtCounty select (select top 1 id from County where name = 'Montgomery'), 1048
	insert into StateCourtCounty select (select top 1 id from County where name = 'Montgomery'), 1072
	insert into StateCourtCounty select (select top 1 id from County where name = 'Montgomery'), 1088
	insert into StateCourtCounty select (select top 1 id from County where name = 'Montgomery'), 1108
	insert into StateCourtCounty select (select top 1 id from County where name = 'Montgomery'), 1019
	insert into StateCourtCounty select (select top 1 id from County where name = 'Navarro'), 1021
	insert into StateCourtCounty select (select top 1 id from County where name = 'Newton'), 1036
	insert into StateCourtCounty select (select top 1 id from County where name = 'Newton'), 1037
	insert into StateCourtCounty select (select top 1 id from County where name = 'Nolan'), 1079
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bosque'), 1047
	insert into StateCourtCounty select (select top 1 id from County where name = 'Pecos'), 1011
	insert into StateCourtCounty select (select top 1 id from County where name = 'Presidio'), 1102
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bowie'), 1001
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bowie'), 1038
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bowie'), 1129
	insert into StateCourtCounty select (select top 1 id from County where name = 'Real'), 1099
	insert into StateCourtCounty select (select top 1 id from County where name = 'Reeves'), 1023
	insert into StateCourtCounty select (select top 1 id from County where name = 'Refugio'), 1060
	insert into StateCourtCounty select (select top 1 id from County where name = 'Runnels'), 1098
	insert into StateCourtCounty select (select top 1 id from County where name = 'Shackelford'), 1062
	insert into StateCourtCounty select (select top 1 id from County where name = 'Brazos'), 1068
	insert into StateCourtCounty select (select top 1 id from County where name = 'Brazos'), 1089
	insert into StateCourtCounty select (select top 1 id from County where name = 'Brazos'), 1012
	insert into StateCourtCounty select (select top 1 id from County where name = 'Smith'), 1076
	insert into StateCourtCounty select (select top 1 id from County where name = 'Smith'), 1059
	insert into StateCourtCounty select (select top 1 id from County where name = 'Smith'), 1008
	insert into StateCourtCounty select (select top 1 id from County where name = 'Smith'), 1117
	insert into StateCourtCounty select (select top 1 id from County where name = 'Stephens'), 1017
	insert into StateCourtCounty select (select top 1 id from County where name = 'Sutton'), 1065
	insert into StateCourtCounty select (select top 1 id from County where name = 'Brewster'), 1102
	insert into StateCourtCounty select (select top 1 id from County where name = 'Taylor'), 1028
	insert into StateCourtCounty select (select top 1 id from County where name = 'Taylor'), 1085
	insert into StateCourtCounty select (select top 1 id from County where name = 'Taylor'), 1114
	insert into StateCourtCounty select (select top 1 id from County where name = 'Terrell'), 1130
	insert into StateCourtCounty select (select top 1 id from County where name = 'Terrell'), 1011
	insert into StateCourtCounty select (select top 1 id from County where name = 'Terry'), 1113
	insert into StateCourtCounty select (select top 1 id from County where name = 'Upshur'), 1087
	insert into StateCourtCounty select (select top 1 id from County where name = 'Van Zandt'), 1075
	insert into StateCourtCounty select (select top 1 id from County where name = 'Wilbarger'), 1122
	insert into StateCourtCounty select (select top 1 id from County where name = 'Williamson'), 1067
	insert into StateCourtCounty select (select top 1 id from County where name = 'Williamson'), 1070
	insert into StateCourtCounty select (select top 1 id from County where name = 'Williamson'), 1093
	insert into StateCourtCounty select (select top 1 id from County where name = 'Burnet'), 1082
	insert into StateCourtCounty select (select top 1 id from County where name = 'Calhoun'), 1020
	insert into StateCourtCounty select (select top 1 id from County where name = 'Calhoun'), 1060
	insert into StateCourtCounty select (select top 1 id from County where name = 'Calhoun'), 1066
	insert into StateCourtCounty select (select top 1 id from County where name = 'Callahan'), 1114
	insert into StateCourtCounty select (select top 1 id from County where name = 'Chambers'), 1061
	insert into StateCourtCounty select (select top 1 id from County where name = 'Chambers'), 1083
	insert into StateCourtCounty select (select top 1 id from County where name = 'Cherokee'), 1078
	insert into StateCourtCounty select (select top 1 id from County where name = 'Cherokee'), 1094
	insert into StateCourtCounty select (select top 1 id from County where name = 'Coke'), 1125
	insert into StateCourtCounty select (select top 1 id from County where name = 'Collin'), 1045
	insert into StateCourtCounty select (select top 1 id from County where name = 'Collin'), 1077
	insert into StateCourtCounty select (select top 1 id from County where name = 'Collin'), 1091
	insert into StateCourtCounty select (select top 1 id from County where name = 'Collin'), 1096
	insert into StateCourtCounty select (select top 1 id from County where name = 'Collin'), 1105
	insert into StateCourtCounty select (select top 1 id from County where name = 'Collin'), 60061
	insert into StateCourtCounty select (select top 1 id from County where name = 'Comal'), 1040
	insert into StateCourtCounty select (select top 1 id from County where name = 'Comal'), 1057
	insert into StateCourtCounty select (select top 1 id from County where name = 'Comal'), 1069
	insert into StateCourtCounty select (select top 1 id from County where name = 'Comanche'), 1047
	insert into StateCourtCounty select (select top 1 id from County where name = 'Coryell'), 1126
	insert into StateCourtCounty select (select top 1 id from County where name = 'Crockett'), 1065
	insert into StateCourtCounty select (select top 1 id from County where name = 'Jefferson'), 5121116
	insert into StateCourtCounty select (select top 1 id from County where name = 'Jefferson'), 5121117
	insert into StateCourtCounty select (select top 1 id from County where name = 'Lee'), 1046
	insert into StateCourtCounty select (select top 1 id from County where name = 'Lee'), 1080
	insert into StateCourtCounty select (select top 1 id from County where name = 'Travis'), 6816810
	insert into StateCourtCounty select (select top 1 id from County where name = 'Travis'), 6816811
	insert into StateCourtCounty select (select top 1 id from County where name = 'Eastland'), 1018
	insert into StateCourtCounty select (select top 1 id from County where name = 'Edwards'), 1130
	insert into StateCourtCounty select (select top 1 id from County where name = 'Atascosa'), 1044
	insert into StateCourtCounty select (select top 1 id from County where name = 'Atascosa'), 1009
	insert into StateCourtCounty select (select top 1 id from County where name = 'Erath'), 1064
	insert into StateCourtCounty select (select top 1 id from County where name = 'Falls'), 1010
	insert into StateCourtCounty select (select top 1 id from County where name = 'Fayette'), 1025
	insert into StateCourtCounty select (select top 1 id from County where name = 'Floyd'), 1124
	insert into StateCourtCounty select (select top 1 id from County where name = 'Foard'), 1122
	insert into StateCourtCounty select (select top 1 id from County where name = 'Freestone'), 1007
	insert into StateCourtCounty select (select top 1 id from County where name = 'Freestone'), 1015
	insert into StateCourtCounty select (select top 1 id from County where name = 'Galveston'), 1109
	insert into StateCourtCounty select (select top 1 id from County where name = 'Galveston'), 1110
	insert into StateCourtCounty select (select top 1 id from County where name = 'Galveston'), 1111
	insert into StateCourtCounty select (select top 1 id from County where name = 'Galveston'), 1112
	insert into StateCourtCounty select (select top 1 id from County where name = 'Galveston'), 1115
	insert into StateCourtCounty select (select top 1 id from County where name = 'Galveston'), 1116
	insert into StateCourtCounty select (select top 1 id from County where name = 'Travis'), 6816812
	insert into StateCourtCounty select (select top 1 id from County where name = 'Travis'), 6816813
	insert into StateCourtCounty select (select top 1 id from County where name = 'Travis'), 6816814
	insert into StateCourtCounty select (select top 1 id from County where name = 'Grimes'), 1002
	insert into StateCourtCounty select (select top 1 id from County where name = 'Grimes'), 1071
	insert into StateCourtCounty select (select top 1 id from County where name = 'Guadalupe'), 1063
	insert into StateCourtCounty select (select top 1 id from County where name = 'Hamilton'), 1047
	insert into StateCourtCounty select (select top 1 id from County where name = 'Hardeman'), 1122
	insert into StateCourtCounty select (select top 1 id from County where name = 'Collin'), 60062
	insert into StateCourtCounty select (select top 1 id from County where name = 'Collin'), 60063
	insert into StateCourtCounty select (select top 1 id from County where name = 'Grimes'), 60065
	insert into StateCourtCounty select (select top 1 id from County where name = 'Travis'), 6816815
	insert into StateCourtCounty select (select top 1 id from County where name = 'Travis'), 6816816
	insert into StateCourtCounty select (select top 1 id from County where name = 'Travis'), 6816817
	insert into StateCourtCounty select (select top 1 id from County where name = 'Travis'), 6816818
	insert into StateCourtCounty select (select top 1 id from County where name = 'Travis'), 6816819
	insert into StateCourtCounty select (select top 1 id from County where name = 'Johnson'), 7110103
	insert into StateCourtCounty select (select top 1 id from County where name = 'Kerr'), 8360352
	insert into StateCourtCounty select (select top 1 id from County where name = 'Llano'), 8360353
	insert into StateCourtCounty select (select top 1 id from County where name = 'Ellis'), 9285276
	insert into StateCourtCounty select (select top 1 id from County where name = 'Dawson'), 1054
	insert into StateCourtCounty select (select top 1 id from County where name = 'ValVerde'), 1011
	insert into StateCourtCounty select (select top 1 id from County where name = 'Robertson'), 1010
	insert into StateCourtCounty select (select top 1 id from County where name = 'Walker'), 1071
	insert into StateCourtCounty select (select top 1 id from County where name = 'Walker'), 1002
	insert into StateCourtCounty select (select top 1 id from County where name = 'Coleman'), 1114
	insert into StateCourtCounty select (select top 1 id from County where name = 'Brown'), 15098083
	insert into StateCourtCounty select (select top 1 id from County where name = 'McCulloch'), 1034
	insert into StateCourtCounty select (select top 1 id from County where name = 'Comal'), 60060
	insert into StateCourtCounty select (select top 1 id from County where name = 'Midland'), 1022
	insert into StateCourtCounty select (select top 1 id from County where name = 'Midland'), 1058
	insert into StateCourtCounty select (select top 1 id from County where name = 'Midland'), 1097
	insert into StateCourtCounty select (select top 1 id from County where name = 'Midland'), 60064
	insert into StateCourtCounty select (select top 1 id from County where name = 'Gregg'), 60066
	insert into StateCourtCounty select (select top 1 id from County where name = 'Lampasas'), 215215
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bexar'), 1013
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bexar'), 1024
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bexar'), 1029
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bexar'), 1053
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bexar'), 1055
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bexar'), 1073
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bexar'), 1074
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bexar'), 1095
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bexar'), 1106
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bexar'), 1107
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bexar'), 1118
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bexar'), 1127
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bexar'), 1005
	insert into StateCourtCounty select (select top 1 id from County where name = 'Bexar'), 757757
	insert into StateCourtCounty select (select top 1 id from County where name = 'Denton'), 1026
	insert into StateCourtCounty select (select top 1 id from County where name = 'Denton'), 1031
	insert into StateCourtCounty select (select top 1 id from County where name = 'Denton'), 1042
	insert into StateCourtCounty select (select top 1 id from County where name = 'Denton'), 1090
	insert into StateCourtCounty select (select top 1 id from County where name = 'Denton'), 1092
	insert into StateCourtCounty select (select top 1 id from County where name = 'Denton'), 1101
	insert into StateCourtCounty select (select top 1 id from County where name = 'Denton'), 274275
	insert into StateCourtCounty select (select top 1 id from County where name = 'Jefferson'), 5121118
	insert into StateCourtCounty select (select top 1 id from County where name = 'Jefferson'), 5121119
	insert into StateCourtCounty select (select top 1 id from County where name = 'Parker'), 3702708

end		
