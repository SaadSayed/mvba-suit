using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;

using EtlGate;

using MediatR;

using NameParsing;

using Newtonsoft.Json.Linq;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.PostDocumentGenerationEvents;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Tests.Subcutaneous.Logs
{
    [TestFixture]
    public class When_asked_to_compare_dataload_owners_and_report_changed_ones
    {
        [Test][Retry(2)]
        [Ignore("manual")]
        public void Given_a_directory_path__should_determine_file_pairs_match_owners_and_output_changed_accounts()
        {
            // this directory contains current dataload file, and 2018 dataload file for each jurisdiction
            const string path = @"C:\projects\mvba-suit\src\SuitSystem.Web\Files\Dataload\temp";
            var files = Directory.GetFiles(path);
            // file name example: mapout_L001_2018L_Primary.txt
            // we want to group on the jurisdiction code
            var grouped = files
                .Where(x => x.Contains("mapout"))
                .GroupBy(x => new FileInfo(x).Name.Split('_')[1])
                .Where(x => x.Count() == 2)
                .ToList();
            var toWrite = new List<string>();
            foreach (var group in grouped)
            {
                var file1 = group.First();
                var file2 = group.Last();
                Console.WriteLine(new FileInfo(file2).Name);
                // get all the account numbers from the first file
                var file1Lines = ReadFromMapoutFile.ReadFrom(File.OpenRead(file1)).GroupBy(x => x.AccountNumber).ToDictionary(x => x.First().AccountNumber);
                var file2Lines = ReadFromMapoutFile.ReadFrom(File.OpenRead(file2))
                    // ReSharper disable once AssignNullToNotNullAttribute
                    .Where(x => file1Lines.ContainsKey(x.AccountNumber))
                    .GroupBy(x => x.AccountNumber)
                    .ToDictionary(x => x.First().AccountNumber);
                foreach (var key in file2Lines.Keys.OrderBy(x => x)) // read from file2lines because it is already filtered against AccountNumber in file1lines
                {
                    var line1 = file1Lines[key].First();
                    var line2 = file2Lines[key].First();
                    // now we want to know if the person's name or address changed, ignoring case
                    if ((line1.Name1 ?? "").Replace(" ", "").Equals((line2.Name1 ?? "").Replace(" ", ""), StringComparison.CurrentCultureIgnoreCase) &&
                        (line1.Name2 ?? "").Replace(" ", "").Equals((line2.Name2 ?? "").Replace(" ", ""), StringComparison.CurrentCultureIgnoreCase) &&
                        ((line1.MailingAddress is null && line2.MailingAddress is null) ||
                         (!(line1.MailingAddress is null) && !(line2.MailingAddress is null) &&
                          line1.MailingAddress.IsValid.Equals(line2.MailingAddress.IsValid) &&
                          (line1.MailingAddress.CareOf ?? "").Equals(line2.MailingAddress.CareOf ?? "", StringComparison.CurrentCultureIgnoreCase) &&
                          (line1.MailingAddress.Street ?? "").Equals(line2.MailingAddress.Street ?? "", StringComparison.CurrentCultureIgnoreCase) &&
                          (line1.MailingAddress.City ?? "").Equals(line2.MailingAddress.City ?? "", StringComparison.CurrentCultureIgnoreCase) &&
                          (line1.MailingAddress.State ?? "").Equals(line2.MailingAddress.State ?? "", StringComparison.CurrentCultureIgnoreCase) &&
                          (line1.MailingAddress.ZipCode ?? "").Equals(line2.MailingAddress.ZipCode ?? "", StringComparison.CurrentCultureIgnoreCase) &&
                          (line1.MailingAddress.ZipPlus ?? "").Equals(line2.MailingAddress.ZipPlus ?? "", StringComparison.CurrentCultureIgnoreCase))))
                    {
                        continue;
                    }

                    // name or address was different, write the jurisdiction and account number
                    toWrite.Add(line1.JurisdictionCode + "_" + line1.AccountNumber
                                + "\t" + (line1.Name1 ?? "") + "|" + (line1.Name2 ?? "") + "|" + (line1.MailingAddress?.ToString().Replace("\r\n", " ") ?? "")
                                + "\t" + (line2.Name1 ?? "") + "|" + (line2.Name2 ?? "") + "|" + (line2.MailingAddress?.ToString().Replace("\r\n", " ") ?? ""));
                }
            }

            var outputFile = Path.Combine(path, "result.txt");
            File.WriteAllLines(outputFile, toWrite);
            Console.Error.WriteLine("Wrote " + toWrite.Count + " accounts to " + outputFile);
        }
    }

    [TestFixture]
    public class LogFileUtility
    {
        public class CaseInfo
        {
            public int Id { get; set; }
            public DateTime? JudgmentDate { get; set; }
            public string JudgmentType { get; set; }
        }

        private static Dictionary<string, int> GetLoginNameToIdLookup()
        {
            var loginNames = new Dictionary<string, int>
            {
                { "aaguilar", 7050 },
                { "aanthony", 7127 },
                { "achaplin", 15762748 },
                { "aeridy", 7013 },
                { "aeridy2", 7179 },
                { "afontana", 7143 },
                { "aherald", 16234218 },
                { "aramos", 62043984 },
                { "astevens", 7095 },
                { "awatts", 7183 },
                { "awood", 7086 },
                { "aworsham", 38700663 },
                { "bbowen", 7070 },
                { "bbruce", 7102 },
                { "bcanas", 7061 },
                { "bclyde", 7182 },
                { "bdameron", 7139 },
                { "bhartsfield", 7134 },
                { "BHARTSFIELD2", 7110 },
                { "bhoward", 7049 },
                { "blittle", 63950887 },
                { "blopez", 7078 },
                { "bmansfield", 7030 },
                { "bryant", 7028 },
                { "bwheaton", 7047 },
                { "cadkins", 29601572 },
                { "cathey", 7067 },
                { "ccraigen", 7177 },
                { "cdunham", 7108 },
                { "chammons", 44548504 },
                { "cindy", 7012 },
                { "cknight", 8427419 },
                { "clehrmann", 7129 },
                { "cmccann", 7164 },
                { "cminjarez", 64852788 },
                { "cmorgan", 7065 },
                { "cpietsch", 9354345 },
                { "csanford", 7064 },
                { "cshaw", 49245196 },
                { "csheppard", 7151 },
                { "csmith", 7091 },
                { "csnyder", 7126 },
                { "ctello", 7161 },
                { "cveselka", 7141 },
                { "cwhitehead", 7048 },
                { "dan", 7155 },
                { "danderson", 7098091 },
                { "dbain", 52739688 },
                { "dchilders", 62043982 },
                { "dcurnock", 7084 },
                { "dee", 7077 },
                { "denise", 7015 },
                { "dgibbins", 7172 },
                { "dgoff", 7135 },
                { "dgraves", 7018 },
                { "dhowell", 7152 },
                { "dhutto", 7025 },
                { "diana", 7014 },
                { "dmcdaniel", 7057 },
                { "dsegovia", 44548505 },
                { "dwayne", 7010 },
                { "eappleton", 7072 },
                { "ehammons", 52958906 },
                { "eldon", 7185 },
                { "emcafee", 7162 },
                { "eowens", 7169 },
                { "ewipff", 7098 },
                { "fmuguerza", 7076 },
                { "gbrown", 7130 },
                { "gcole", 7158 },
                { "ggonzales", 7051 },
                { "gil", 7115 },
                { "gmontague", 7165 },
                { "gsims", 38700662 },
                { "hallen", 7113 },
                { "hquackenbush", 34551517 },
                { "jack", 7009 },
                { "javier", 7118 },
                { "jbiscotto", 7105 },
                { "jbrewington", 7088 },
                { "jcaraway", 7149 },
                { "jcassady", 7094 },
                { "jchrz", 7137 },
                { "jcigainero", 64852789 },
                { "jdameron", 7140 },
                { "jdutton", 7007 },
                { "jfurnace", 7109 },
                { "jgonzalez", 7052 },
                { "jgutierrez", 7054 },
                { "jkeller", 7157 },
                { "jlee", 7159 },
                { "jmansfield", 7029 },
                { "jmcentire", 7032 },
                { "jmoore", 7166 },
                { "jmorgan", 7062 },
                { "jmurray", 62356294 },
                { "jnixon", 30444414 },
                { "joconnell", 7123 },
                { "jsagebiel", 7063 },
                { "jsingleton", 7122 },
                { "jstoops", 7138 },
                { "jstorm", 16913897 },
                { "jwaldrup", 66308242 },
                { "jwarren", 7055 },
                { "jweir", 7176 },
                { "jwiggins", 35663628 },
                { "jzuehlke", 7112 },
                { "kallen", 7069 },
                { "karen", 7036 },
                { "kbrown", 7104 },
                { "kcoats", 7021 },
                { "kfaust", 7144 },
                { "khudgins", 7083 },
                { "kirk", 7124 },
                { "kmorriss", 7035 },
                { "ksoldinger", 47316269 },
                { "ktreadway", 15762747 },
                { "kwhigham", 7033 },
                { "kwoody", 7107 },
                { "lbaca", 7132 },
                { "lbarnes", 7128 },
                { "lcardenas", 7082 },
                { "lcorgey", 7071 },
                { "ldelgado", 7085 },
                { "lee", 7116 },
                { "lfox", 7114 },
                { "lherald", 7146 },
                { "lhilliard", 31016987 },
                { "liz", 7016 },
                { "lmarkland", 7160 },
                { "lnino", 27967940 },
                { "lori", 7026 },
                { "lparrent", 7099 },
                { "lroesle", 7068 },
                { "lvaughn", 7147 },
                { "lvinklarek", 38700664 },
                { "mbrast", 7131 },
                { "mbuckley", 7133 },
                { "mhahn", 7038 },
                { "michael", 7121 },
                { "michelle", 7023 },
                { "mlucatero", 19108089 },
                { "monty", 7180 },
                { "mroberts", 51873822 },
                { "msalinas", 7011 },
                { "msnider", 7106 },
                { "mtepper", 7100 },
                { "mthompson", 7170 },
                { "mtrevino", 7092 },
                { "MVBA", 4662658 },
                { "mvbadevl", 7027 },
                { "mvbalegal", 7040 },
                { "mvbauser", 7041 },
                { "mwilliams", 7096 },
                { "myeager", 7037 },
                { SuitSystem.Core.Common.Messaging.Constants.DataloadUserLoginName, 7024 },
                { "nreyes", 7059 },
                { "nstaha", 7087 },
                { "omoore", 7103 },
                { "patricia", 7008 },
                { "pholloway", 7020 },
                { "phooper", 7148 },
                { "pporter", 7171 },
                { "ppratt", 7173 },
                { "preeder", 7174 },
                { "pthompson", 7046 },
                { "rblanton", 52739687 },
                { "rharvey", 7145 },
                { "rkonieczny", 7101 },
                { "rkuntz", 7111 },
                { "rmalatek", 7058 },
                { "robert", 7119 },
                { "rrajanala", 7042 },
                { "rrice", 7089 },
                { "rwade", 7181 },
                { "scarabajal", 7097 },
                { "sclaxton", 62043983 },
                { "scott", 7150 },
                { "serrisuriz", 7090 },
                { "shall", 7167 },
                { "shawna", 7017 },
                { "sheree", 7060 },
                { "sherring", 7080 },
                { "sinderman", 7153 },
                { "slundeen", 7175 },
                { "smansveld", 7074 },
                { "smiles", 7034 },
                { "smott", 7120 },
                { "soates", 7168 },
                { "spendas", 39948909 },
                { "spratt", 7039 },
                { "sragsdale", 7043 },
                { "sramon", 7044 },
                { "sshetty", 7154 },
                { "ssmith", 7117 },
                { "stimmermann", 48822774 },
                { "sue", 7056 },
                { "susie", 7019 },
                { "sveselka", 7125 },
                { "swhigham", 7184 },
                { "tanya", 7031 },
                { "tcarr", 7136 },
                { "tcowart", 7073 },
                { "teamCityAgent", 5947942 },
                { "tgonzales", 7081 },
                { "tgregory", 7093 },
                { "thampton", 43749706 },
                { "thartsfield", 7079 },
                { "tholland", 7053 },
                { "tjanik", 31016986 },
                { "tjones", 7156 },
                { "tlabelle", 36192156 },
                { "tleday", 39948910 },
                { "troberts", 7045 },
                { "vickie", 7163 },
                { "vshuffield", 7075 },
                { "vwalker", 7066 },
                { "wbinford", 7022 },
                { "wfincher", 7142 },
                { "wgrove", 21933912 },
                { "wshepherd", 7178 },
                { "zdameron", 27067040 }
            };
            // select '{ "'+loginname+'", '+cast(id as varchar(10))+'},' from [user] order by LoginName
            return loginNames;
        }

        private static void HandleBankruptcyPropertyAccountModel(string requestJson)
        {
            Console.WriteLine(requestJson);
        }

        private static void HandleNewBankruptcyTractModel(string requestJson)
        {
            Console.WriteLine(requestJson);
        }

        public class LogInfo
        {
            public LogInfo(string filePath)
            {
                var fileName = Path.GetFileNameWithoutExtension(filePath);
                var parts = fileName.Split('.');
                if (parts.Length != 3)
                {
                    Console.Error.WriteLine("** "+filePath);
                }
                var startTimeParts = parts[0].Split('_');
                var actionParts = parts[1].Split('_');
                var endTimeParts = parts[2].Split('_');
                Start = ConvertToDateTime(startTimeParts, filePath);
                Stop = ConvertToDateTime(endTimeParts.Skip(2).Take(3).ToArray(), filePath);
                Action = actionParts[2] + " " + actionParts[3];
                Who = actionParts[1];
            }

            public string Action { get; }

            public DateTime Start { get; }
            public DateTime Stop { get; }
            public string Who { get; }

            private static DateTime ConvertToDateTime(IList<string> fileStringDateTime, string filePath)
            {
                if (fileStringDateTime[0].StartsWith("at"))
                {
                    fileStringDateTime[0] = fileStringDateTime[0].Substring(2); // atyyyyMMdd
                }
                if (!fileStringDateTime.All(x => int.TryParse(x, out _)))
                {
                    Console.Error.WriteLine("** "+filePath);
                }

                var year = fileStringDateTime[0].Substring(0, 4);
                var month = fileStringDateTime[0].Substring(4, 2);
                var day = fileStringDateTime[0].Substring(6, 2);
                var hour = fileStringDateTime[1].Substring(0, 2);
                var minute = fileStringDateTime[1].Substring(2, 2);
                var second = fileStringDateTime[1].Substring(4, 2);
                var millisecond = fileStringDateTime[2];
                return new DateTime(
                    int.Parse(year),
                    int.Parse(month),
                    int.Parse(day),
                    int.Parse(hour),
                    int.Parse(minute),
                    int.Parse(second),
                    int.Parse(millisecond)
                );
            }
        }

        public class LogStat
        {
            public LogStat(IGrouping<string, LogInfo> logInfos)
            {
                Action = logInfos.Key;
                var timings = logInfos
                    .Select(x => new
                    {
                        Item = x,
                        Time = (x.Stop - x.Start).TotalMilliseconds
                    })
                    .OrderByDescending(x => x.Time)
                    .ToList();
                Count = timings.Count;
                var totalTime = timings.Sum(x => x.Time);
                Average = new TimeSpan(0, 0, 0, 0, (int)(totalTime / Count));
                Median = new TimeSpan(0, 0, 0, 0, (int)timings[Count / 2].Time);
                Max = new TimeSpan(0, 0, 0, 0, (int)timings.First().Time);
                TotalTime = new TimeSpan(0, 0, 0, 0, (int)totalTime);
                var meanDifference = timings.Select(x => (x.Time - Average.TotalMilliseconds) * (x.Time - Average.TotalMilliseconds))
                    .Sum() / Count;
                StandardDeviation = new TimeSpan(0, 0, 0, 0, (int)Math.Sqrt(meanDifference));
                WhoWorst = timings[0].Item.Who;
            }

            public string Action { get; }

            public TimeSpan Average { get; }
            public int Count { get; }
            public TimeSpan Max { get; }
            public TimeSpan Median { get; }
            public TimeSpan StandardDeviation { get; }
            public TimeSpan TotalTime { get; }
            public string WhoWorst { get; }
        }

        private static void WriteSql(BankruptcyTractModel request)
        {
            var accountNumber = request.AccountNumber;
            var legalDescription = request.LegalDescription.Trim().EscapeSqlSpecials().Replace("\r", "' + CHAR(13) + '").Replace("\n", "' + CHAR(10) + '");
            var sql = $"update bankruptcypropertyaccount set LegalDescription = '{legalDescription}' where AccountNumber = '{accountNumber}' and LegalDescription is not null and AccountNumber not in ('005100005300003903100', '017210005400001903100', '017210005400004903100', '069000200000005903101', 'R000031768', 'R000031769') ";
            Console.WriteLine(sql.Replace("+ '' +", "+"));
        }

        private static Dictionary<string, string> GetCountyLookup()
        {
            // select id, name from County
            const string data = @"2002	Anderson
2003	Bandera
2004	Hardin
2005	Harris
2006	Harrison
2007	Hartley
2008	Haskell
2009	Hays
2010	Hemphill
2011	Henderson
2012	Hidalgo
2013	Hill
2014	Bastrop
2015	Hockley
2016	Hood
2017	Hopkins
2018	Houston
2019	Howard
2020	Hudspeth
2021	Hunt
2022	Hutchinson
2023	Irion
2024	Jack
2025	Baylor
2026	Jackson
2027	Jasper
2028	Jeff Davis
2029	Jefferson
2030	Jim Hogg
2031	JimWells
2032	Johnson
2033	Jones
2034	Karnes
2035	Kaufman
2036	Bee
2037	Kendall
2038	Kenedy
2039	Kent
2040	Kerr
2041	Kimble
2042	King
2043	Kinney
2044	Kleberg
2045	Knox
2046	LaSalle
2047	Bell
2048	Lamar
2049	Lamb
2050	Lampasas
2051	Lavaca
2052	Lee
2053	Leon
2054	Liberty
2055	Limestone
2056	Lipscomb
2057	LiveOak
2058	Bexar
2059	Llano
2060	Loving
2061	Lubbock
2062	Lynn
2063	Madison
2064	Marion
2065	Martin
2066	Mason
2067	Matagorda
2068	Maverick
2069	Blanco
2070	McCulloch
2071	McLennan
2072	McMullen
2073	Medina
2074	Menard
2075	Midland
2076	Milam
2077	Mills
2078	Mitchell
2079	Montague
2080	Borden
2081	Montgomery
2082	Moore
2083	Morris
2084	Motley
2085	Nacogdoches
2086	Navarro
2087	Newton
2088	Nolan
2089	Nueces
2090	Ochiltree
2091	Bosque
2092	Oldham
2093	Orange
2094	PaloPinto
2095	Panola
2096	Parker
2097	Parmer
2098	Pecos
2099	Polk
2100	Potter
2101	Presidio
2102	Bowie
2103	Rains
2104	Randall
2105	Reagan
2106	Real
2107	RedRiver
2108	Reeves
2109	Refugio
2110	Roberts
2111	Robertson
2112	Rockwall
2113	Andrews
2114	Brazoria
2115	Runnels
2116	Rusk
2117	Sabine
2118	SanAugustine
2119	SanJacinto
2120	SanPatricio
2121	SanSaba
2122	Schleicher
2123	Scurry
2124	Shackelford
2125	Brazos
2126	Shelby
2127	Sherman
2128	Smith
2129	Somervell
2130	Starr
2131	Stephens
2132	Sterling
2133	Stonewall
2134	Sutton
2135	Swisher
2136	Brewster
2137	Tarrant
2138	Taylor
2139	Terrell
2140	Terry
2141	Throckmorton
2142	Titus
2143	TomGreen
2144	Travis
2145	Trinity
2146	Tyler
2147	Briscoe
2148	Upshur
2149	Upton
2150	Uvalde
2151	ValVerde
2152	Van Zandt
2153	Victoria
2154	Walker
2155	Waller
2156	Ward
2157	Washington
2158	Brooks
2159	Webb
2160	Wharton
2161	Wheeler
2162	Wichita
2163	Wilbarger
2164	Willacy
2165	Williamson
2166	Wilson
2167	Winkler
2168	Wise
2169	Brown
2170	Wood
2171	Yoakum
2172	Young
2173	Zapata
2174	Zavala
2175	dummy
2176	Burleson
2177	Burnet
2178	Caldwell
2179	Calhoun
2180	Angelina
2181	Callahan
2182	Cameron
2183	Camp
2184	Carson
2185	Cass
2186	Castro
2187	Chambers
2188	Cherokee
2189	Childress
2190	Clay
2191	Aransas
2192	Cochran
2193	Coke
2194	Coleman
2195	Collin
2196	Collingsworth
2197	Colorado
2198	Comal
2199	Comanche
2200	Concho
2201	Cooke
2202	Archer
2203	Coryell
2204	Cottle
2205	Crane
2206	Crockett
2207	Crosby
2208	Culberson
2209	Dallam
2210	Dallas
2211	Dawson
2212	DeafSmith
2213	Armstrong
2214	Delta
2215	Denton
2216	DeWitt
2217	Dickens
2218	Dimmit
2219	Donley
2220	Duval
2221	Eastland
2222	Ector
2223	Edwards
2224	Atascosa
2225	ElPaso
2226	Ellis
2227	Erath
2228	Falls
2229	Fannin
2230	Fayette
2231	Fisher
2232	Floyd
2233	Foard
2234	Fort Bend
2235	Austin
2236	Franklin
2237	Freestone
2238	Frio
2239	Gaines
2240	Galveston
2241	Garza
2242	Gillespie
2243	Glasscock
2244	Goliad
2245	Gonzales
2246	Bailey
2247	Gray
2248	Grayson
2249	Gregg
2250	Grimes
2251	Guadalupe
2252	Hale
2253	Hall
2254	Hamilton
2255	Hansford
2256	Hardeman";

            return data.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(line => line.Split('\t'))
                .ToDictionary(parts => parts[0], parts => parts[1]);
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Replace_county_ids_in_script()
        {
            const string script = @"	insert into Clerk select 3003, 51, 'District Clerk', 'Ms.', 'Janice Staples', 2002, NULL, '500 N. Church Street, Room #18', 'Palestine', 'tx', '75801', '2923', '(903) 723-7443', NULL, NULL, NULL
	insert into Clerk select 3004, 137, 'County Clerk', 'Ms.', 'Wanda Burke', 2002, NULL, 'Courthouse 500 N. Church Street', 'Palestine', 'tx', '75801', NULL, '(903) 723-7432', NULL, NULL, NULL
	insert into Clerk select 3005, 106, 'County Clerk', NULL, 'Glenda Alston', 2004, NULL, 'PO Box 38', 'Kountze', 'tx', '77625', '0038', '(409) 246-5185', NULL, '(409) 246-3208', NULL
	insert into Clerk select 3006, 81, 'District Clerk', 'Ms.', 'Pam Hartt', 2004, NULL, 'PO Box 2997', 'Kountze', 'tx', '77625', '2997', '(409) 246-5150', NULL, NULL, NULL
	insert into Clerk select 3007, 171, 'District Clerk', 'Ms.', 'Mellinda Craig', 2006, NULL, '200 W. Houston Street, Ste. 234', 'Marshall', 'tx', '75670', '4027', '(903) 935-8409', NULL, '(903) 927-1918', NULL
	insert into Clerk select 3008, 151, 'County Clerk', 'Ms.', 'Patsy Cox', 2006, NULL, 'PO Box 1365', 'Marshall', 'tx', '75671', NULL, '(903) 935-4858', NULL, '(903) 935-4877', NULL
	insert into Clerk select 3009, 62, 'District Clerk', 'Ms.', 'Penny Anderson', 2008, NULL, 'PO Box 27', 'Haskell', 'tx', '79521', '0027', '(940) 864-2030', NULL, '(940) 864-6164', NULL
	insert into Clerk select 3010, 154, 'County Clerk', 'Ms.', 'Rhonda Moeller', 2008, NULL, 'PO Box 725', 'Haskell', 'tx', '79521', NULL, '(940) 864-2451', NULL, '(940) 864-6164', NULL
	insert into Clerk select 3011, 16, 'District Clerk', 'Ms.', 'Beverly Crumley', 2009, NULL, '712 S. Stagecoach Trail, Suite 2211', 'San Marcos', 'tx', '78666', '6257', '(512) 393-7660', NULL, NULL, NULL
	insert into Clerk select 3012, 136, 'County Clerk', 'Ms.', 'Liz Gonzalez', 2009, NULL, '712 South Stagecoach Trail, Suite 2008', 'San Marcos', 'tx', '78666', '6073', '(512) 393-7330', NULL, '(512) 393-7332', NULL
	insert into Clerk select 3013, 115, 'County Clerk', 'Ms.', 'Gwen Moffeit', 2011, NULL, 'PO Box 632', 'Athens', 'tx', '75751', NULL, '(903) 675-6140', NULL, '(903) 675-6105', NULL
	insert into Clerk select 3014, 4, 'District Clerk', 'Ms.', 'Jean Godwin', 2011, NULL, 'Courthouse 100 E. Tyler Street', 'Athens', 'tx', '75751', NULL, '(903) 675-6150', NULL, NULL, NULL
	insert into Clerk select 3015, 17, 'District Clerk', 'Ms.', 'Angelia Orr', 2013, NULL, 'P.O. Box 634', 'Hillsboro', 'tx', '76645', '0634', '(254) 582-4042', NULL, '(254) 582-4035', NULL
	insert into Clerk select 3016, 158, 'County Clerk', 'Ms.', 'Nicole Tanner', 2013, NULL, 'PO Box 398', 'Hillsboro', 'tx', '76645', '0398', '(254) 582-4030', NULL, '(254) 582-4003', NULL
	insert into Clerk select 3017, 156, 'County Clerk', 'Ms.', 'Rose Pietsch', 2014, NULL, 'PO Box 577', 'Bastrop', 'tx', '78602', NULL, '(512) 332-7234', NULL, '(512) 332-7241', NULL
	insert into Clerk select 3018, 15, 'District Clerk', 'Ms.', 'Sarah Loucks', 2014, NULL, 'PO Box 770', 'Bastrop', 'tx', '78602', NULL, '(512) 332-7244', NULL, '(512) 332-7249', NULL
	insert into Clerk select 3019, 78, 'District Clerk', 'Ms.', 'Sue Blackley', 2028, NULL, 'PO Box 398', 'Fort Davis', 'tx', '79734', NULL, '(432) 426-3251', NULL, '(432) 426-3760', NULL
	insert into Clerk select 3020, 164, 'County Clerk', 'Ms.', 'Sue Blackley', 2028, NULL, 'PO Box 398', 'Fort Davis', 'tx', '79734', NULL, '(432) 426-3251', NULL, '(432) 426-3760', NULL
	insert into Clerk select 3021, 173, 'County Clerk', 'Ms.', 'Carolyn Guidry', 2029, NULL, 'P.O. Box 1151', 'Beaumont', 'tx', '77704', '1151', '(409) 835-8475', NULL, '(409) 839-2394', NULL
	insert into Clerk select 3022, 172, 'District Clerk', 'Ms.', 'Lolita Ramos', 2029, NULL, '1001 Pearl Street, Suite 203', 'Beaumont', 'tx', '77701', '3551', '(409) 835-8580', NULL, '(409) 835-8527', NULL
	insert into Clerk select 3023, 148, 'County Clerk', 'Ms.', 'Noemi Salinas', 2030, NULL, 'PO Box 878', 'Hebbronville', 'tx', '78361', NULL, '(361) 527-4031', NULL, '(361) 527-5843', NULL
	insert into Clerk select 3024, 56, 'District Clerk', 'Ms.', 'Noemi Salinas', 2030, NULL, 'PO Box 878', 'Hebbronville', 'tx', '78361', NULL, '(361) 527-4031', NULL, '(361) 527-5843', NULL
	insert into Clerk select 3025, 139, 'County Clerk', 'Ms.', 'Julia McCray', 2033, NULL, 'PO Box 552', 'Anson', 'tx', '79501', '0552', '(915) 823-3762', NULL, '(915) 823-4223', NULL
	insert into Clerk select 3026, 54, 'District Clerk', 'Ms.', 'Lacey Hansen', 2033, NULL, 'PO Box 308', 'Anson', 'tx', '79501', '0308', '(915) 823-3731', NULL, '(915) 823-4200', NULL
	insert into Clerk select 3027, 133, 'County Clerk', 'Ms.', 'Laura Hughes', 2035, NULL, '100 W. Mulberry Street', 'Kaufman', 'tx', '75142', NULL, '(972) 932-4331', '101', '(972) 962-8018', NULL
	insert into Clerk select 3028, 67, 'District Clerk', 'Ms.', 'Sandra Featherston', 2035, NULL, '100 W. Mulberry', 'Kaufman', 'tx', '75142', NULL, '(972) 932-4331', '214', '(972) 932-1337', NULL
	insert into Clerk select 3029, 101, 'County Clerk', 'Ms.', 'Darlene Herrin', 2037, NULL, '201 E. San Antonio St., Ste. 127', 'Boerne', 'tx', '78006', NULL, '(830) 249-9343', NULL, '(830) 249-3472', NULL
	insert into Clerk select 3030, 77, 'District Clerk', 'Ms.', 'Shirley Stehling', 2037, NULL, '201 Courthouse 201 E. San Antonio Street', 'Boerne', 'tx', '78006', NULL, '(830) 249-9343', NULL, '(830) 249-1763', NULL
	insert into Clerk select 3031, 152, 'County Clerk', 'Ms.', 'Rena Jones', 2039, NULL, 'PO Box 9', 'Jayton', 'tx', '79528', '0009', '(806) 237-3881', NULL, '(806) 237-2632', NULL
	insert into Clerk select 3032, 64, 'District Clerk', 'Ms.', 'Rena Jones', 2039, NULL, 'PO Box 9', 'Jayton', 'tx', '79528', '0009', '(806) 237-3881', NULL, '(806) 237-2632', NULL
	insert into Clerk select 3033, 124, 'County Clerk', 'Ms.', 'Jannett Pieper', 2040, NULL, '700 Main Street, Ste. 122', 'Kerrville', 'tx', '78028', '5389', '(830) 792-2255', NULL, '(830) 792-2274', NULL
	insert into Clerk select 3034, 40, 'District Clerk', 'Ms.', 'Linda Uecker', 2040, NULL, '700 Main Street, Ste. 236', 'Kerrville', 'tx', '78028', NULL, '(830) 792-2287', NULL, '(830) 257-8262', NULL
	insert into Clerk select 3035, 26, 'District Clerk', 'Ms.', 'Haydee Torrez', 2041, NULL, 'Courthouse 501 Main Street', 'Junction', 'tx', '76849', '4763', '(915) 446-3353', NULL, '(915) 446-2986', NULL
	insert into Clerk select 3036, 117, 'County Clerk', 'Ms.', 'Haydee Torrez', 2041, NULL, 'Courthouse 501 Main Street', 'Junction', 'tx', '76849', '4763', '(915) 446-3353', NULL, '(915) 446-2986', NULL
	insert into Clerk select 3037, 39, 'District Clerk', 'Ms.', 'Linda Lewis', 2042, NULL, 'PO Box 135', 'Guthrie', 'tx', '79236', '0135', '(806) 596-4412', NULL, '(806) 596-4464', NULL
	insert into Clerk select 3038, 138, 'County Clerk', 'Ms.', 'Linda Lewis', 2042, NULL, 'PO Box 135', 'Guthrie', 'tx', '79236', '0135', '(806) 596-4412', NULL, '(806) 596-4464', NULL
	insert into Clerk select 3039, 159, 'County Clerk', 'Ms.', 'Diana Ramirez', 2044, NULL, 'PO Box 1327', 'Kingsville', 'tx', '78364', '1327', '(361) 595-8548', NULL, '(361) 593-1355', NULL
	insert into Clerk select 3040, 49, 'District Clerk', 'Ms.', 'Martha Soliz', 2044, NULL, 'PO Box 312', 'Kingsville', 'tx', '78364', '0312', '(361) 595-8561', NULL, '(361) 595-8525', NULL
	insert into Clerk select 3041, 155, 'County Clerk', 'Ms.', 'Annette Offutt', 2045, NULL, 'PO Box 196', 'Benjamin', 'tx', '79505', '0196', '(940) 459-2441', NULL, '(940) 459-2005', NULL
	insert into Clerk select 3042, 65, 'District Clerk', 'Ms.', 'Annette Offutt', 2045, NULL, 'PO Box 196', 'Benjamin', 'tx', '79505', '0196', '(940) 459-2441', NULL, '(940) 459-2005', NULL
	insert into Clerk select 3043, 73, 'District Clerk', 'Ms.', 'Shelia Norman', 2047, NULL, 'PO Box 909', 'Belton', 'tx', '76513', '0909', '(254) 933-5197', NULL, '(254) 993-5199', NULL
	insert into Clerk select 3044, 168, 'County Clerk', 'Ms.', 'Shelley Coston', 2047, NULL, 'PO Box 480', 'Belton', 'tx', '76513', '0480', '(254) 933-5165', NULL, '(254) 933-5176', NULL
	insert into Clerk select 3045, 95, 'County Clerk', 'Ms.', 'Carla McEachern', 2053, NULL, 'PO Box 98', 'Centerville', 'tx', '75833', '0098', '(903) 536-2352', NULL, '(903) 536-2431', NULL
	insert into Clerk select 3046, 23, 'District Clerk', 'Ms.', 'Diane Davis', 2053, NULL, 'P.O. Box 39', 'Centerville', 'tx', '75833', NULL, '(903) 536-2227', NULL, '(903) 536-5058', NULL
	insert into Clerk select 3047, 107, 'County Clerk', 'Ms.', 'Delia Sellers', 2054, NULL, 'PO Box 369', 'Liberty', 'tx', '77575', NULL, '(936) 336-4671', NULL, '(936) 334-8174', NULL
	insert into Clerk select 3048, 52, 'District Clerk', 'Ms.', 'Melodie Gilmore', 2054, NULL, '1923 Sam Houston, Room 303', 'Liberty', 'tx', '77575', NULL, '(936) 336-4685', NULL, '(936) 336-4640', NULL
	insert into Clerk select 3049, 61, 'District Clerk', 'Ms.', 'Carol Jenkins', 2055, NULL, 'PO Box 230', 'Groesbeck', 'tx', '76642', NULL, '(254) 729-3206', NULL, '(254) 729-2960', NULL
	insert into Clerk select 3050, 165, 'County Clerk', 'Ms.', 'Peggy Beck', 2055, NULL, 'PO Box 350', 'Groesbeck', 'tx', '76642', '0350', '(254) 729-5504', NULL, '(254) 729-2951', NULL
	insert into Clerk select 3051, 63, 'District Clerk', 'Ms.', 'Donna McKinney', 2058, NULL, 'Cadena-Reeves Justice Tower 300 Dolorosa Suite 217', 'San Antonio', 'tx', '78205', NULL, '(210) 335-2544', NULL, '(210) 335-2651', NULL
	insert into Clerk select 3052, 114, 'County Clerk', NULL, 'Gerry Rickhoff', 2058, NULL, '100 Dolorosa Street, Room 108', 'San Antonio', 'tx', '78205', '3083', '(210) 335-2216', NULL, '(210) 335-2197', NULL
	insert into Clerk select 3053, 91, 'County Clerk', 'Ms.', 'Bette Hoy', 2059, NULL, 'PO Box 40', 'Llano', 'tx', '78643', '0040', '(915) 247-4455', NULL, '(915) 247-2406', NULL
	insert into Clerk select 3054, 22, 'District Clerk', 'Ms.', 'Joyce Gillow', 2059, NULL, '832 Ford Street', 'Llano', 'tx', '78643', NULL, '(325) 247-5036', NULL, '(325) 248-0492', NULL
	insert into Clerk select 3055, 69, 'District Clerk', 'Ms.', 'Sandra Laws', 2062, NULL, 'PO Box 939', 'Tahoka', 'tx', '79373', NULL, '(806) 561-4274', NULL, '(806) 561-4151', NULL
	insert into Clerk select 3056, 166, 'County Clerk', 'Ms.', 'Susan Tipton', 2062, NULL, 'PO Box 937', 'Tahoka', 'tx', '79373', '0937', '(940) 561-4750', NULL, '(940) 561-4988', NULL
	insert into Clerk select 3057, 86, 'County Clerk', 'Mr.', 'Andy Harwell', 2071, NULL, 'PO Box 1727', 'Waco', 'tx', '76703', '1727', '(254) 757-5078', NULL, '(254) 757-5146', NULL
	insert into Clerk select 3058, 33, 'District Clerk', 'Ms.', 'Karen Matkin', 2071, NULL, 'PO Box 2451', 'Waco', 'tx', '76703', NULL, '(254) 757-5057', NULL, '(254) 757-5060', NULL
	insert into Clerk select 3059, 83, 'District Clerk', 'Mr.', 'Ross Bush', 2075, NULL, '500 N. Loraine Street, Third Floor', 'Midland', 'tx', '79701', NULL, '(432) 688-4500', NULL, '(432) 688-4934', NULL
	insert into Clerk select 3060, 162, 'County Clerk', 'Ms.', 'Cheryl Becker', 2075, NULL, '500 N. Loraine Street, 4th Floor', 'Midland', 'tx', '79701', NULL, '(432) 688-4401', NULL, '(432) 688-8973', NULL
	insert into Clerk select 3061, 131, 'County Clerk', 'Ms.', 'Barbara Vansa', 2076, NULL, '107 W. Main', 'Cameron', 'tx', '76520', NULL, '(254) 697-7049', NULL, '(254) 697-7055', NULL
	insert into Clerk select 3062, 7, 'District Clerk', 'Ms.', 'Cindy Fechner', 2076, NULL, '102 S. Fannin, Suite 5', 'Cameron', 'tx', '76520', NULL, '(254) 697-7052', NULL, '(254) 697-7056', NULL
	insert into Clerk select 3063, 105, 'County Clerk', 'Ms.', 'Debby Carlock', 2078, NULL, '349 Oak Street, Room 103', 'Colorado City', 'tx', '79512', NULL, '(915) 728-3481', NULL, '(915) 728-5322', NULL
	insert into Clerk select 3064, 71, 'District Clerk', 'Ms.', 'Sharon Hammond', 2078, NULL, '349 Oak Street, Room 302', 'Colorado City', 'tx', '79512', NULL, '(325) 728-5918', NULL, NULL, NULL
	insert into Clerk select 3065, 3, 'District Clerk', 'Ms.', 'Barbara Adamick', 2081, NULL, 'PO Box 2985', 'Conroe', 'tx', '77305', '2985', '(936) 539-7855', NULL, '(936) 538-8179', NULL
	insert into Clerk select 3066, 140, 'County Clerk', 'Mr.', 'Mark Turnbull', 2081, NULL, 'PO Box 959', 'Conroe', 'tx', '77305', '0959', '(936) 539-7885', NULL, '(936) 760-6990', NULL
	insert into Clerk select 3067, 46, 'District Clerk', 'Ms.', 'Marilyn Greer', 2086, NULL, 'PO Box 1439', 'Corsicana', 'tx', '75151', '1439', '(903) 654-3040', NULL, '(903) 654-3088', NULL
	insert into Clerk select 3068, 92, 'County Clerk', 'Ms.', 'Sherry Dowd', 2086, NULL, 'PO Box 423', 'Corsicana', 'tx', '75151', '0423', '(903) 654-3035', NULL, '(903) 872-7329', NULL
	insert into Clerk select 3069, 11, 'District Clerk', 'Ms.', 'Bree Allen', 2087, NULL, 'PO Box 535', 'Newton', 'tx', '75966', NULL, '(409) 379-3951', NULL, '(409) 379-9087', NULL
	insert into Clerk select 3070, 143, 'County Clerk', 'Ms.', 'Mary Cobb', 2087, NULL, 'PO Box 484', 'Newton', 'tx', '75966', NULL, '(409) 379-5341', NULL, '(409) 379-9049', NULL
	insert into Clerk select 3071, 149, 'County Clerk', 'Ms.', 'Patricia McGowan', 2088, NULL, '108A Courthouse 100 E. 3rd Street', 'Sweetwater', 'tx', '79556', NULL, '(325) 235-2462', NULL, '(325) 236-9416', NULL
	insert into Clerk select 3072, 79, 'District Clerk', 'Ms.', 'Patti Neill', 2088, NULL, '100 E. 3rd Street, Ste. 200', 'Sweetwater', 'tx', '79556', NULL, '(325) 235-2111', NULL, '(325) 236-6380', NULL
	insert into Clerk select 3073, 94, 'County Clerk', 'Ms.', 'Betty Outlaw', 2091, NULL, 'PO Box 617', 'Meridian', 'tx', '76665', '0617', '(254) 435-2591', NULL, '(254) 435-2152', NULL
	insert into Clerk select 3074, 68, 'District Clerk', NULL, 'Juanita Miller', 2091, NULL, 'P.O. Box 674', 'Meridian', 'tx', '76665', '0674', '(254) 435-2334', NULL, NULL, NULL
	insert into Clerk select 3075, 129, 'County Clerk', 'Ms.', 'Judy Deerfield', 2098, NULL, 'Courthouse 103 W. Callaghan Street', 'Fort Stockton', 'tx', '79735', NULL, '(432) 336-7555', NULL, '(432) 336-7557', NULL
	insert into Clerk select 3076, 41, 'District Clerk', 'Ms.', 'Lisa Villarreal', 2098, NULL, 'Judicial Building 400 S. Nelson Street', 'Fort Stockton', 'tx', '79735', NULL, '(432) 336-3503', NULL, '(432) 336-6437', NULL
	insert into Clerk select 3077, 93, 'County Clerk', 'Ms.', 'Virginia Pallarez', 2101, NULL, 'PO Box 789', 'Marfa', 'tx', '79843', NULL, '(432) 729-4812', NULL, '(432) 729-4313', NULL
	insert into Clerk select 3078, 13, 'District Clerk', 'Ms.', 'Virginia Pallarez', 2101, NULL, 'PO Box 789', 'Marfa', 'tx', '79843', NULL, '(432) 729-4812', NULL, '(432) 729-4313', NULL
	insert into Clerk select 3079, 8, 'District Clerk', 'Ms.', 'Billy Branson', 2102, NULL, '710 James Bowie Dr', 'New Boston', 'tx', '75570', NULL, '(903) 628-6775', NULL, '(903) 628-6761', NULL
	insert into Clerk select 3080, 169, 'County Clerk', 'Ms.', 'Denise Thornburg', 2102, NULL, '710 James Bowie Dr', 'New Boston', 'tx', '75570', NULL, '(903) 628-6742', NULL, '(903) 628-6729', NULL
	insert into Clerk select 3081, 89, 'County Clerk', 'Ms.', 'Bella Rubio', 2106, NULL, 'PO Box 750', 'Leakey', 'tx', '78873', NULL, '(830) 232-5202', NULL, '(830) 232-6888', NULL
	insert into Clerk select 3082, 5, 'District Clerk', 'Ms.', 'Bella Rubio', 2106, NULL, 'PO Box 750', 'Leakey', 'tx', '78873', NULL, '(830) 232-5202', NULL, '(830) 232-6888', NULL
	insert into Clerk select 3083, 108, 'County Clerk', 'Ms.', 'Dianne Florez', 2108, NULL, 'PO Box 867', 'Pecos', 'tx', '79772', NULL, '(915) 445-5467', NULL, '(915) 445-3997', NULL
	insert into Clerk select 3084, 58, 'District Clerk', 'Ms.', 'Pat Tarin', 2108, NULL, 'PO Box 848', 'Pecos', 'tx', '79772', NULL, '(432) 445-2714', NULL, '(432) 445-7455', NULL
	insert into Clerk select 3085, 66, 'District Clerk', 'Ms.', 'Ruby Garcia', 2109, NULL, 'PO Box 736', 'Refugio', 'tx', '78377', NULL, '(361) 526-2721', NULL, NULL, NULL
	insert into Clerk select 3086, 121, 'County Clerk', 'Ms.', 'Ruby Garcia', 2109, NULL, 'PO Box 736', 'Refugio', 'tx', '78377', '0736', '(361) 526-2721', NULL, '(361) 526-5942', NULL
	insert into Clerk select 3087, 177, 'District Clerk', 'Ms.', 'Barbara Axtell', 2111, NULL, 'P.O. Box 250', 'Franklin', 'tx', '77856', NULL, '(979) 828-3636', NULL, NULL, NULL
	insert into Clerk select 3088, 110, 'County Clerk', 'Ms.', 'Elesa Ocker', 2115, NULL, 'PO Box 189', 'Ballilnger', 'tx', '76821', '0189', '(325) 365-2720', NULL, '(325) 365-3408', NULL
	insert into Clerk select 3089, 44, 'District Clerk', 'Ms.', 'Tammy Burleson', 2115, NULL, 'PO Box 166', 'Ballinger', 'tx', '76821', '0166', '(325) 365-2638', NULL, '(325) 365-9229', NULL
	insert into Clerk select 3090, 98, 'County Clerk', 'Ms.', 'Cathy Lee', 2124, NULL, 'PO Box 2109', 'Albany', 'tx', '76430', '8004', '(325) 762-2232', NULL, '(325) 762-3966', NULL
	insert into Clerk select 3091, 18, 'District Clerk', 'Ms.', 'Cheri Hawkins', 2124, NULL, 'PO Box 2109', 'Albany', 'tx', '76430', '8004', '(325) 762-2232', NULL, '(325) 762-3966', NULL
	insert into Clerk select 3092, 130, 'County Clerk', 'Ms.', 'Karen McQueen', 2125, NULL, '300 E. 26th Street, Ste. 120', 'Bryan', 'tx', '77803', NULL, '(979) 361-4124', NULL, '(979) 361-4125', NULL
	insert into Clerk select 3093, 45, 'District Clerk', 'Mr.', 'Marc Hamlin', 2125, NULL, '216 Courthouse 300 E. 26th Street', 'Bryan', 'tx', '77803', NULL, '(979) 361-4230', NULL, NULL, NULL
	insert into Clerk select 3094, 127, 'County Clerk', 'Ms.', 'Judy Carnes', 2128, NULL, 'PO Box 1018', 'Tyler', 'tx', '75710', NULL, '(903) 535-0630', NULL, '(903) 535-0684', NULL
	insert into Clerk select 3095, 42, 'District Clerk', 'Ms.', 'Lois Rogers', 2128, NULL, '100 N. Broadway, Suite 204', 'Tyler', 'tx', '75702', NULL, '(903) 535-0666', NULL, '(903) 535-0683', NULL
	insert into Clerk select 3096, 76, 'District Clerk', 'Ms.', 'Christie Coapland', 2131, NULL, 'Courthouse 200 W. Walker Street', 'Breckenridge', 'tx', '76424', NULL, '(254) 559-3151', NULL, '(254) 559-8127', NULL
	insert into Clerk select 3097, 118, 'County Clerk', 'Ms.', 'Jackie Ensey', 2131, NULL, 'Courthouse 200 W. Walker Street', 'Breckenridge', 'tx', '76424', NULL, '(254) 559-3700', NULL, '(254) 559-9645', NULL
	insert into Clerk select 3098, 80, 'District Clerk', 'Ms.', 'Veronica Hernandez', 2134, NULL, '300 E. Oak Street, Ste. 3', 'Sonora', 'tx', '76950', NULL, '(915) 387-3815', NULL, '(915) 387-6028', NULL
	insert into Clerk select 3099, 170, 'County Clerk', 'Ms.', 'Veronica Hernandez', 2134, NULL, '300 E. Oak Street, Ste. 3', 'Sonora', 'tx', '76950', NULL, '(915) 387-3815', NULL, '(915) 387-6028', NULL
	insert into Clerk select 3100, 90, 'County Clerk', 'Ms.', 'Berta Martinez', 2136, NULL, 'PO Box 119', 'Alpine', 'tx', '79831', NULL, '(432) 837-3366', NULL, '(432) 837-6217', NULL
	insert into Clerk select 3101, 32, 'District Clerk', 'Ms.', 'JoAnn Salgado', 2136, NULL, 'PO Drawer 1024', 'Alpine', 'tx', '79831', '1024', '(432) 837-6216', NULL, '(432) 837-6217', NULL
	insert into Clerk select 3102, 123, 'County Clerk', 'Mr.', 'Larry Bevill', 2138, NULL, '300 Oak Street', 'Abilene', 'tx', '79602', NULL, '(325) 674-1202', NULL, '(325) 674-1279', NULL
	insert into Clerk select 3103, 60, 'District Clerk', 'Ms.', 'Patricia Henderson', 2138, NULL, 'Courthouse 300 Oak Street', 'Abilene', 'tx', '79602', NULL, '(325) 674-1316', NULL, '(325) 674-1307', NULL
	insert into Clerk select 3104, 48, 'District Clerk', 'Ms.', 'Martha Allen', 2139, NULL, 'PO Drawer 410', 'Sanderson', 'tx', '79848', NULL, '(915) 345-2391', NULL, '(915) 345-3653', NULL
	insert into Clerk select 3105, 142, 'County Clerk', 'Ms.', 'Martha Allen', 2139, NULL, 'PO Drawer 410', 'Sanderson', 'tx', '79848', NULL, '(915) 345-2391', NULL, '(915) 345-3653', NULL
	insert into Clerk select 3106, 87, 'County Clerk', 'Ms.', 'Kim Carter', 2140, NULL, '500 W. Main Street, Room 105', 'Brownfield', 'tx', '79316', '4398', '(806) 637-8551', NULL, '(803) 637-4874', NULL
	insert into Clerk select 3107, 55, 'District Clerk', 'Ms.', 'Paige Lindsey', 2140, NULL, '500 W. Main Street, Room 209E', 'Brownfield', 'tx', '79316', '4335', '(806) 637-4202', NULL, '(806) 637-1333', NULL
	insert into Clerk select 3108, 1, 'District Clerk', 'Ms.', 'Amalia Rodriquez-Mendoza', 2144, NULL, 'PO Box 679003', 'Austin', 'tx', '78767', '9003', '(512) 854-9457', NULL, '(512) 854-9549', NULL
	insert into Clerk select 3109, 100, 'County Clerk', 'Ms.', 'Dana DeBeauvoir', 2144, NULL, 'PO Box 1748', 'Austin', 'tx', '78767', '1748', '(512) 854-9219', NULL, '(512) 854-4689', NULL
	insert into Clerk select 3110, 14, 'District Clerk', 'Ms.', 'Carolyn Parrott', 2148, NULL, 'PO Box 950', 'Gilmer', 'tx', '75644', '0950', '(903) 843-5031', NULL, '(903) 843-3540', NULL
	insert into Clerk select 3111, 153, 'County Clerk', 'Ms.', 'Robin Rodenberg', 2148, NULL, 'PO Box 730', 'Gilmer', 'tx', '75644', '0730', '(903) 843-4015', NULL, '(903) 843-5492', NULL
	insert into Clerk select 3112, 178, 'District Clerk', 'Ms.', 'Luz Balderas', 2151, NULL, 'P.O. Box 1544', 'Del Rio', 'tx', '78841', NULL, '(830) 774-7538', NULL, NULL, NULL
	insert into Clerk select 3113, 111, 'County Clerk', 'Ms.', 'Elizabeth Everitt', 2152, NULL, '121 E. Dallas Street, Room 202', 'Canton', 'tx', '75103', NULL, '(903) 567-6503', NULL, '(903) 567-6722', NULL
	insert into Clerk select 3114, 53, 'District Clerk', 'Ms.', 'Karen Wilson', 2152, NULL, '121 E. Dallas, Room 302', 'Canton', 'tx', '75103', NULL, '(903) 567-6576', NULL, '(903) 567-1283', NULL
	insert into Clerk select 3115, 120, 'County Clerk', 'Mr.', 'James Patton', 2154, NULL, 'PO Box 210', 'Huntsville', 'tx', '77342', '0210', '(936) 436-4922', NULL, '(936) 436-4928', NULL
	insert into Clerk select 3116, 6, 'District Clerk', 'Ms.', 'Robyn Flowers', 2154, NULL, '1100 University Ave., Ste. 209', 'Huntsville', 'tx', '77340', NULL, '(936) 436-4972', NULL, '(936) 436-4973', NULL
	insert into Clerk select 3117, 12, 'District Clerk', 'Ms.', 'Brenda Peterson', 2163, NULL, '1700 Wilbarger Room 33', 'Vernon', 'tx', '76384', NULL, '(940) 553-3411', NULL, '(940) 553-2316', NULL
	insert into Clerk select 3118, 113, 'County Clerk', 'Ms.', 'Jana Kennon', 2163, NULL, '1700 Wilbarger Street, Room 15', 'Vernon', 'tx', '76384', NULL, '(940) 552-5486', NULL, NULL, NULL
	insert into Clerk select 3119, 10, 'District Clerk', 'Ms.', 'Lisa David', 2165, NULL, 'PO Box 24', 'Georgetown', 'tx', '78627', NULL, '(512) 943-1212', NULL, '(512) 943-1222', NULL
	insert into Clerk select 3120, 146, 'County Clerk', 'Ms.', 'Nancy Rister', 2165, NULL, 'PO Box 18', 'Georgetown', 'tx', '78627', NULL, '(512) 943-1515', NULL, '(512) 943-1616', NULL
	insert into Clerk select 3121, 20, 'District Clerk', 'Ms.', 'Casie Walker', 2177, NULL, '1701 E. Polk Room 90', 'Burnet', 'tx', '78611', NULL, '(512) 756-5450', NULL, '(512) 756-5023', NULL
	insert into Clerk select 3122, 122, 'County Clerk', 'Ms.', 'Janet Parker', 2177, NULL, '220 S. Pierce Street', 'Burnet', 'tx', '78611', '3189', '(512) 756-5406', NULL, '(512) 756-5410', NULL
	insert into Clerk select 3123, 141, 'County Clerk', 'Ms.', 'Anita Fricke', 2179, NULL, '211 S. Ann Street', 'Port Lavaca', 'tx', '77979', NULL, '(361) 553-4411', NULL, '(361) 553-4420', NULL
	insert into Clerk select 3124, 57, 'District Clerk', 'Ms.', 'Pamela Hartgrove', 2179, NULL, '211 S. Ann Street', 'Port Lavaca', 'tx', '77979', NULL, '(361) 553-4630', NULL, '(361) 553-4637', NULL
	insert into Clerk select 3125, 125, 'County Clerk', 'Ms.', 'Donna Bell', 2181, NULL, '104 Courthouse 100 W. 4th Street', 'Baird', 'tx', '79504', '5300', '(325) 854-5815', NULL, '(325) 854-5816', NULL
	insert into Clerk select 3126, 72, 'District Clerk', 'Ms.', 'Sharon Owens', 2181, NULL, '303 Courthouse 100 W. 4th Street', 'Baird', 'tx', '79504', '5396', '(325) 854-5825', NULL, '(325) 854-5826', NULL
	insert into Clerk select 3127, 9, 'District Clerk', 'Mr.', 'Bobby Scherer', 2187, NULL, 'PO Drawer NN', 'Anahuac', 'tx', '77514', NULL, '(409) 267-8276', NULL, NULL, NULL
	insert into Clerk select 3128, 147, 'County Clerk', 'Ms.', 'Susan Roshto', 2187, NULL, 'PO Box 728', 'Anahuac', 'tx', '77514', NULL, '(409) 267-8314', NULL, '(409) 267-4453', NULL
	insert into Clerk select 3129, 47, 'District Clerk', 'Ms.', 'Janet Gates', 2188, NULL, '135 S. Main Street', 'Rusk', 'tx', '75785', NULL, '(903) 683-6908', NULL, NULL, NULL
	insert into Clerk select 3130, 135, 'County Clerk', 'Ms.', 'Janet Gates', 2188, NULL, 'PO Drawer 420', 'Rusk', 'tx', '75785', NULL, '(903) 683-6908', NULL, '(903) 683-5391', NULL
	insert into Clerk select 3131, 50, 'District Clerk', 'Ms.', 'Mary Grim', 2193, NULL, 'PO Box 150', 'Robert Lee', 'tx', '76945', '0150', '(325) 453-2631', NULL, '(325) 453-2650', NULL
	insert into Clerk select 3132, 144, 'County Clerk', 'Ms.', 'Mary Grim', 2193, NULL, 'PO Box 150', 'Robert Lee', 'tx', '76945', NULL, '(325) 453-2631', NULL, '(325) 453-2650', NULL
	insert into Clerk select 3133, 179, 'District Clerk', 'Ms.', 'Margie Mayo', 2194, NULL, '100 Live Oak, Suite 201', 'Coleman', 'tx', '76834', NULL, '(325) 625-2568', NULL, NULL, NULL
	insert into Clerk select 3134, 119, 'County Clerk', 'Ms.', 'Stacey Kemp', 2195, NULL, '2300 Bloomdale Road, Suite 2104', 'McKinney', 'tx', '75071', NULL, '(972) 548-4244', NULL, '(972) 547-5731', NULL
	insert into Clerk select 3135, 25, 'District Clerk', 'Ms.', 'Andrea Thompson', 2195, NULL, '2100 Bloomdale Road, Suite 10353', 'McKinney', 'tx', '75071', NULL, '(972) 548-4320', NULL, '(972) 548-4697', NULL
	insert into Clerk select 3136, 126, 'County Clerk', 'Ms.', 'Joy Streater', 2198, NULL, '101 Courthouse Annex 150 N. Seguin Street', 'New Braunfels', 'tx', '78130', NULL, '(830) 620-5513', NULL, '(830) 620-3410', NULL
	insert into Clerk select 3137, 35, 'District Clerk', 'Ms.', 'Kathy Faulkner', 2198, NULL, '304 Courthouse Annex 150 N. Seguin St.', 'New Braunfels', 'tx', '78130', NULL, '(830) 221-1250', NULL, NULL, NULL
	insert into Clerk select 3138, 36, 'District Clerk', 'Ms.', 'Brenda Dickey', 2199, NULL, 'PO Box 206', 'Comanche', 'tx', '76442', '0206', '(325) 356-2342', NULL, NULL, NULL
	insert into Clerk select 3139, 157, 'County Clerk', 'Ms.', 'Ruby Lesley', 2199, NULL, 'Comanche County Courthouse 101 W. Central', 'Comanche', 'tx', '76442', NULL, '(325) 356-2655', NULL, '(325) 356-3710', NULL
	insert into Clerk select 3140, 59, 'District Clerk', 'Ms.', 'Susan Hughes', 2201, NULL, '101 South Dixon', 'Gainesville', 'tx', '76240', NULL, '(940) 668-5450', NULL, NULL, NULL
	insert into Clerk select 3141, 88, 'County Clerk', 'Ms.', 'Barbara Simpson', 2203, NULL, 'PO Box 237', 'Gatesville', 'tx', '76528', NULL, '(254) 865-5911', NULL, '(254) 865-8631', NULL
	insert into Clerk select 3142, 29, 'District Clerk', 'Ms.', 'Janice Gray', 2203, NULL, 'P.O. Box 4', 'Gatesville', 'tx', '76528', '0004', '(254) 865-5911', NULL, NULL, NULL
	insert into Clerk select 3143, 103, 'County Clerk', 'Ms.', 'Debbi Puckett', 2206, NULL, 'PO Drawer C', 'Ozona', 'tx', '76943', NULL, '(915) 392-2022', NULL, '(915) 392-3742', NULL
	insert into Clerk select 3144, 21, 'District Clerk', 'Ms.', 'Debbi Puckett', 2206, NULL, 'PO Drawer C', 'Ozona', 'tx', '76943', NULL, '(325) 392-2022', NULL, '(325) 392-3742', NULL
	insert into Clerk select 3145, 109, 'County Clerk', 'Mr.', 'John Warren', 2210, NULL, '500 Main Street, 2nd Floor', 'Dallas', 'tx', '75202', NULL, '(214) 653-7441', NULL, '(214) 653-7176', NULL
	insert into Clerk select 3146, 31, 'District Clerk', 'Mr.', 'Gary Fitzsimmons', 2210, NULL, 'Tax Court - 6th Floor, 600 Commerce Street', 'Dallas', 'tx', '75202', '4606', '(214) 653-7149', NULL, '(214) 653-6634', NULL
	insert into Clerk select 3147, 99, 'County Clerk', 'Ms.', 'Cynthia Mitchell', 2215, NULL, 'PO Box 2187', 'Denton', 'tx', '76202', '2187', '(940) 349-2016', NULL, '(940) 349-5024', NULL
	insert into Clerk select 3148, 74, 'District Clerk', 'Ms.', 'Sherri Addelstein', 2215, NULL, 'PO Box 2146', 'Denton', 'tx', '76202', '2146', '(940) 349-2200', NULL, '(940) 349-2201', NULL
	insert into Clerk select 3149, 43, 'District Clerk', 'Ms.', 'Carol Brittain', 2221, NULL, '100 W. Main, Suite 206', 'Eastland', 'tx', '76448', NULL, '(254) 629-2664', NULL, NULL, NULL
	insert into Clerk select 3150, 97, 'County Clerk', 'Ms.', 'Cathy Jentho', 2221, NULL, 'PO Box 110', 'Eastland', 'tx', '76448', '0110', '(254) 629-1583', NULL, '(254) 629-8125', NULL
	insert into Clerk select 3151, 70, 'District Clerk', 'Ms.', 'Joanna Baker', 2223, NULL, 'PO Box 184', 'Rocksprings', 'tx', '78880', NULL, '(830) 683-2235', NULL, NULL, NULL
	insert into Clerk select 3152, 161, 'County Clerk', 'Ms.', 'Sarah McNealy', 2223, NULL, 'PO Box 184', 'Rocksprings', 'tx', '78880', NULL, '(830) 683-2235', NULL, '(830) 683-5376', NULL
	insert into Clerk select 3153, 132, 'County Clerk', 'Ms.', 'Diane Gonzales', 2224, NULL, '# 1 Courthouse Circle, Ste. 102', 'Jourdanton', 'tx', '78026', NULL, '(830) 767-2511', '11', '(830) 769-1021', NULL
	insert into Clerk select 3154, 30, 'District Clerk', 'Ms.', 'Margaret Littleton', 2224, NULL, 'One Courthouse, Circle Drive Suite 4B', 'Jourdanton', 'tx', '78026', NULL, '(830) 769-3011', NULL, '(830) 769-1332', NULL
	insert into Clerk select 3155, 116, 'County Clerk', 'Ms.', 'Gwinda Jones', 2227, NULL, '100 W. Washington', 'Stephenville', 'tx', '76401', NULL, '(254) 965-1482', NULL, '(254) 965-5732', NULL
	insert into Clerk select 3156, 84, 'District Clerk', 'Ms.', 'Wanda Pringle', 2227, NULL, '112 College Street Courthouse Annex', 'Stephenville', 'tx', '76401', NULL, '(254) 965-1486', NULL, '(254) 965-7156', NULL
	insert into Clerk select 3157, 112, 'County Clerk', 'Ms.', 'Frances Braswell', 2228, NULL, 'PO Box 458', 'Marlin', 'tx', '76661', NULL, '(254) 883-1408', NULL, '(254) 883-1406', NULL
	insert into Clerk select 3158, 37, 'District Clerk', 'Mr.', 'Larry Hoelscher', 2228, NULL, 'PO Box 229', 'Marlin', 'tx', '76661', '0229', '(254) 883-1419', NULL, NULL, NULL
	insert into Clerk select 3159, 96, 'County Clerk', 'Ms.', 'Carolyn Roberts', 2230, NULL, 'PO Box 59', 'La Grange', 'tx', '78945', '0059', '(979) 968-3251', NULL, '(979) 968-8531', NULL
	insert into Clerk select 3160, 82, 'District Clerk', 'Ms.', 'Virginia Wied', 2230, NULL, 'Courthouse 151 N. Washington St.', 'La Grange', 'tx', '78945', NULL, '(979) 968-3548', NULL, NULL, NULL
	insert into Clerk select 3161, 175, 'County Clerk', 'Ms.', 'Ginger Mingan', 2232, NULL, '100 Main, Room 101', 'Floydada', 'tx', '79235', NULL, '(806) 983-4900', NULL, '(806) 983-2400', NULL
	insert into Clerk select 3162, 176, 'District Clerk', 'Ms.', 'Patty Davenport', 2232, NULL, '105 S. Main, Room 207', 'Floydada', 'tx', '79235', NULL, '(806) 983-4923', NULL, NULL, NULL
	insert into Clerk select 3163, 163, 'County Clerk', 'Ms.', 'Pat Aydelott', 2233, NULL, 'PO Box 539', 'Crowell', 'tx', '79227', '0539', '(940) 684-1365', NULL, '(940) 684-1947', NULL
	insert into Clerk select 3164, 75, 'District Clerk', 'Ms.', 'Pat Aydelott', 2233, NULL, 'PO Box 539', 'Crowell', 'tx', '79227', '0539', '(940) 684-1365', NULL, '(940) 684-1814', NULL
	insert into Clerk select 3165, 28, 'District Clerk', 'Ms.', 'Janet Chappell', 2237, NULL, 'PO Box 722', 'Fairfield', 'tx', '75840', '0722', '(903) 389-2534', NULL, NULL, NULL
	insert into Clerk select 3166, 145, 'County Clerk', 'Ms.', 'Linda Jarvis', 2237, NULL, 'P.O. Box 1010', 'Fairfield', 'tx', '75840', NULL, '(903) 389-2636', NULL, '(903) 389-9925', NULL
	insert into Clerk select 3167, 24, 'District Clerk', 'Ms.', 'Latonia Wilson', 2240, NULL, '600 59th Street, Room 4001', 'Galveston', 'tx', '77551', '2388', '(409) 766-2424', NULL, '(409) 766-2292', NULL
	insert into Clerk select 3168, 150, 'County Clerk', 'Ms.', 'Mary Daigle', 2240, NULL, 'PO Box 2450', 'Galveston', 'tx', '77553', '2450', '(409) 766-2212', NULL, '(409) 770-5133', NULL
	insert into Clerk select 3169, 19, 'District Clerk', 'Ms.', 'Kelley Ashmore', 2248, NULL, '200 S. Crockett Street, Suite 120A', 'Sherman', 'tx', '75090', NULL, '(903) 813-4352', NULL, '(903) 870-0609', NULL
	insert into Clerk select 3170, 160, 'County Clerk', 'Ms.', 'Wilma Bush', 2248, NULL, '100 W. Houston Street, Ste. 17', 'Sherman', 'tx', '75090', NULL, '(903) 813-4243', NULL, '(903) 870-0829', NULL
	insert into Clerk select 3171, 2, 'District Clerk', NULL, 'Barbara Duncan', 2249, NULL, '334 Courthouse 101 E. Methvin Street', 'Longview', 'tx', '75606', NULL, '(903) 237-2663', NULL, '(903) 236-8474', NULL
	insert into Clerk select 3172, 134, 'County Clerk', 'Ms.', 'Gladyce Carver', 2249, NULL, 'PO Box 3049', 'Longview', 'tx', '75606', '3049', '(903) 236-8430', NULL, '(903) 237-2574', NULL
	insert into Clerk select 3173, 102, 'County Clerk', 'Mr.', 'David Paskett', 2250, NULL, 'PO Box 209', 'Anderson', 'tx', '77830', '0209', '(936) 873-2111', NULL, '(936) 873-3308', NULL
	insert into Clerk select 3174, 85, 'District Clerk', 'Ms.', 'Gay Wells', 2250, NULL, 'P.O. Box 234', 'Anderson', 'tx', '77830', '0234', '(936) 873-2111', NULL, '(936) 873-2609', NULL
	insert into Clerk select 3175, 27, 'District Clerk', 'Ms.', 'Debra Crow', 2251, NULL, '308 Courthouse 101 E. Court Street', 'Seguin', 'tx', '78155', NULL, '(830) 303-4188', '241', '(830) 303-1943', NULL
	insert into Clerk select 3176, 167, 'County Clerk', 'Ms.', 'Teresa Kiel', 2251, NULL, '211 W. Court Street', 'Seguin', 'tx', '78155', NULL, '(830) 303-4188', NULL, '(830) 401-0300', NULL
	insert into Clerk select 3177, 104, 'County Clerk', 'Ms.', 'Debbie Rudolph', 2254, NULL, '104 E. Main', 'Hamilton', 'tx', '76531', NULL, '(254) 386-3518', NULL, '(254) 386-8727', NULL
	insert into Clerk select 3178, 38, 'District Clerk', 'Ms.', 'Leoma Larance', 2254, NULL, 'Courthouse 101 E. Main', 'Hamilton', 'tx', '76531', NULL, '(254) 386-3417', NULL, NULL, NULL
	insert into Clerk select 3179, 34, 'District Clerk', 'Ms.', 'Ellen London', 2256, NULL, 'PO Box 30', 'Quanah', 'tx', '79252', '0030', '(940) 663-2901', NULL, '(940) 663-5161', NULL
	insert into Clerk select 3180, 128, 'County Clerk', 'Ms.', 'Ellen London', 2256, NULL, 'PO Box 30', 'Quanah', 'tx', '79252', '0030', '(940) 663-2901', NULL, '(940) 663-5161', NULL
	insert into Clerk select 216216, 180, 'County Clerk', 'Ms.', 'Connie Hartmann', 2050, NULL, 'PO Box 347', 'Lampasas', 'tx', '76550', '0347', '(512) 556-8271', NULL, '(512) 556-8270', NULL
	insert into Clerk select 216217, 181, 'District Clerk', 'Ms.', 'Terri Cox', 2050, NULL, 'PO Box 327', 'Lampasas', 'tx', '76550', NULL, '(512) 556-8271', NULL, '(512) 556-9463', NULL
	insert into Clerk select 15039024, 182, 'County Clerk', 'Ms.', 'Stacey Mendoza', 2194, NULL, '100 W. Live Oak, Ste. 105', 'Coleman', 'tx', '76834', NULL, '(325) 625-2889', NULL, '(325) 625-2889', NULL
	insert into Clerk select 15039025, 183, 'District Clerk', 'Ms.', 'Jan Brown', 2169, NULL, '200 South Broadway, Ste. 216', 'Brownwood', 'tx', '76801', NULL, '(325) 646-5514', NULL, NULL, NULL
	insert into Clerk select 15039026, 184, 'County Clerk', 'Ms.', 'Sharon Ferguson', 2169, NULL, '200 South Broadway, Ste. 101', 'Brownwood', 'tx', '76801', NULL, '(325) 643-2594', NULL, NULL, NULL
	insert into Clerk select 15859844, 185, 'District Clerk', 'Ms.', 'Michelle Pitcox', 2070, NULL, '199 Courthouse Square, RM 103', 'Brady', 'tx', '76825', NULL, '(325) 597-0733', NULL, NULL, NULL
	insert into Clerk select 15859845, 186, 'County Clerk', 'Ms.', 'Tina Smith', 2070, NULL, '101 N. High', 'Brady', 'tx', '76825', NULL, '(325) 597-2400', '2', NULL, NULL
";

            var countyLookup = GetCountyLookup();
            foreach (var line in script.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                foreach (var newLine in from keyValuePair in countyLookup
                         let searchString = "', " + keyValuePair.Key + ", "
                         where line.Contains(searchString)
                         select line.Replace(searchString, "', (select top 1 Id from County where name = '" + keyValuePair.Value + "'), "))
                {
                    Console.WriteLine(newLine);
                }
            }
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Find_wanted_NFRC_messages_to_rerun()
        {
            // use the following query to find them all
            /*
select distinct c.ControlNumber+'.'+cast(d.id as varchar)
from EFileTexasDocument d
join EFileTexasDocumentFiling f on d.EFileTexasDocumentFiling_id = f.Id
join EFileTexasCaseFilingEnvelope e on f.EFileTexasCaseFilingEnvelope_id = e.Id
join [case] c on e.Case_id = c.Id
where f.DateCompleted is null
and f.FilingStatusCode = 'submitted'
             */

            // use the following pattern if Aeridy provides a list
            /*
select distinct c.ControlNumber+'.'+cast(d.id as varchar)
from EFileTexasDocument d
join EFileTexasDocumentFiling f on d.EFileTexasDocumentFiling_id = f.Id
join EFileTexasCaseFilingEnvelope e on f.EFileTexasCaseFilingEnvelope_id = e.Id
join [case] c on e.Case_id = c.Id
where c.ControlNumber in ('CBKLHJ', 'DLYHVB', 'SDDPDX', 'CRBXYP', 'YGDFJC', 'KJXMTH')
and e.FilingEnvelopeId in (77332032, 78481620, 78487330, 78525525, 78606204, 78668786)
             */

            // ReSharper disable StringLiteralTypo
            var controlNumberWithDocumentIdList = @"BBCYHV.201932737
BBCYHV.201932738
BCLSKZ.203186141
BCLSKZ.203186143
BCRHMM.203121026
BCRHMM.203121027
CKSFDB.203005962
CKSFDB.203005963
CWVZCX.203186013
CWVZCX.203186014
CWWSHB.202508361
DMCYGS.203186118
DWKXWP.201932734
DWKXWP.201932735
FBXPCQ.203186123
FNFYHN.200566466
FNFYHN.200566467
HQVLDX.203186139
HQVLDX.203186142
KDYLPB.203186047
KDYLPB.203186048
KFRWLX.202120943
KKBSTN.203186103
KLCQFY.203121088
KLCQFY.203121090
KVNSDR.203121113
LBPFSD.203121092
LBPFSD.203121093
LCPGQH.203186082
LCPGQH.203186083
LSYDKN.203005979
LSYDKN.203005980
LTYNPB.203186126
LTYNPB.203186127
MCSDPH.203155969
MCSDPH.203155970
MGXVWK.203186062
MGXVWK.203186064
MZYRXR.203186100
MZYRXR.203186101
NKDLYW.200662541
NKKDWY.203186116
NKKDWY.203186117
NLRLTQ.203121097
NLRLTQ.203121098
NPZHBL.203186136
NWMRWX.203121105
NXJLCB.203186134
NXJLCB.203186135
NXMQNG.203186140
PRTDQF.203120942
QKPGLV.203186137
QKPGLV.203186138
QSKVYB.203186132
QSKVYB.203186133
RKRDHQ.203186066
RKRDHQ.203186067
RNLPWK.200770572
RNLPWK.201633754
RNLPWK.201633755
RPYSZB.203121087
RPYSZB.203121089
RPYSZB.203121091
RSJWQY.203186099
SLWHVQ.203186128
SLWHVQ.203186129
SYYRHC.203186102
THKYFG.203186144
TKRYXV.203120919
TKRYXV.203120923
TKRYXV.203120924
TKRYXV.203120926
TNGMWJ.203186130
TNGMWJ.203186131
TSWDWR.203186145
TVVRTX.203186146
TWGRRH.203186030
TWGRRH.203186031
VJPDNG.203186119
VJPDNG.203186120
VJPDNG.203186121
VJPDNG.203186122
VJSKHK.203186113
VJSKHK.203186114
WNBJVH.203120939
WNBJVH.203121080
WQXZSQ.203121109
WSQDPG.203186147
XKWNTD.203186026
XKWNTD.203186027
XKWNTD.203186028
XKWNTD.203186029
XMHDBQ.203186060
YGDMFW.203186055
YKJCVD.203186148
YKJCVD.203186149
YKYFZN.203186072
YKYFZN.203186073
YNXNYY.203186080
YTJNHZ.203186109
YTJNHZ.203186110
ZMRZKK.203091890
ZQMHDC.203186042
ZQMHDC.203186043".Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var documentIdsList = controlNumberWithDocumentIdList.Select(x => x.Split('.')[1]).ToList();
            // ReSharper restore StringLiteralTypo
            var files = Directory.GetFiles(@"c:\temp\logs", "*.data");
            Directory.CreateDirectory(@"c:\temp\logs\nfrc");
            var numChecked = 0;
            var numFound = 0;
            foreach (var file in files)
            {
                var content = File.ReadAllLines(file);
                var binaryDescriptionLines = content.Where(x => x.Contains("BinaryDescriptionText")).ToList();
                if (binaryDescriptionLines.Count == 0)
                {
                    Console.WriteLine("* no BinaryDescriptionText in " + Path.GetFileName(file));
                }
                else
                {
                    if (documentIdsList.Any(x=> binaryDescriptionLines.Any(y=>y.Contains(x)))) // i.e. <nc:BinaryDescriptionText>22-0580-T368.nonsuit.202412321.pdf</nc:BinaryDescriptionText>
                    {
                        File.Copy(file, Path.Combine(@"c:\temp\logs\nfrc", Path.GetFileName(file)), true);
                        numFound++;
                        if (file.EndsWith(".data"))
                        {
                            var requestFile = file.Replace(".data", ".request");
                            File.Copy(requestFile, Path.Combine(@"c:\temp\logs\nfrc", Path.GetFileName(requestFile)), true);
                        }
                    }

                    foreach (var fileLine in binaryDescriptionLines)
                    {
                        var parts = fileLine.Split('.'); // i.e.  23-0102-T480.Misc.201099931.pdf
                        if (parts.Length == 4)
                        {
                            if (int.TryParse(parts[2], out _)) // this is the field we use in EFileTexasCaseFilingResponseMessageHandler
                            {
                                continue;
                            }
                        }
                        Console.WriteLine("* bad BinaryDescriptionText " + fileLine+" in "+Path.GetFileName(file));
                    }
                }

                numChecked++;
                if (numChecked % 100 == 0)
                {
                    Console.WriteLine("checked " + numChecked + " - " + 100 * numChecked / files.Length + "% -- found: " + numFound);
                }
            }
            Console.WriteLine("checked " + numChecked + " - " + 100 * numChecked / files.Length + "% -- found: " + numFound);
        }

        [Ignore("manual")]
        [Test][Retry(2)]
        public void Audit_UpdateCaseEventRecordAsync_messages_already_in_db()
        {
            /*

            select Id, [event], document, CreateDate, EventDate, REPLACE(REPLACE(details, char(10), 'NEWLINE'), char(13), 'NEWLINE'), ReferenceId, Case_id, CreatedBy_id
            from [CaseEvent]
            where ([EVENT] = 'documentcreated' or
                [event] = 'defendantdismissed' or
                [event] = 'defendantreleased' or
                [event] = 'tractdismissed' or
                [event] = 'tractreleased')
                and CreateDate > '2021-11-18 23:59:59'
            order by CreateDate desc


                -- Usage steps:
                --  1 get required message archive files from \\fsa\Shares2\DEV\iMPACT\iMPACT.Messages.Archive
                --  2 extract message files with:  c:\temp\logs>"c:\Program Files\7-Zip\7z.exe" e *.7z *UpdateCaseEventRecordAsync*
                --  3 run the query above against prod db (I rdp over to do it)
                --  4 save the results as TAB DELIMITED file (due to embedded , in fields) named document_created.csv
                --  5 copy the file to your box in C:\temp\logs\
                --  6 run this unit test.  It will remove message files for data that is already in the database.
                --  7 copy remaining message files to \\suitwebprd\WebSites\SuitSystem.Messages\temp
                --  8 rdp to prod
                --  9 restart the message processor
                -- 10 move the message files to c:\websites\SuitSystem.Messages
                -- 11 after the messages are processed, remove them from c:\websites\SuitSystem.Messages\Archive

                -- you can repeat this process to verify that the messages loaded by starting at step 3
             */
            var cases = new Dictionary<int, Case>();

            var dbItemsByCase = new Dictionary<int, List<CaseEvent>>();
            int lineNumber = 1;
            foreach (var line in File.ReadAllLines(@"C:\temp\logs\document_created.csv"))
            {
                var parts = line.Replace("NEWLINE", "").Replace("NULL", "").Split('\t');
                try
                {
                    var @event = new CaseEvent();
                    @event.Event = SuitCaseEventType.GetFor(parts[1]);
                    @event.Document = DocumentType.GetFor(parts[2]);
                    @event.CreateDate = DateTime.Parse(parts[3]);
                    @event.Details = parts[5];
                    @event.ReferenceId = string.IsNullOrEmpty(parts[6]) ? (int?)null : int.Parse(parts[6]);
                    @event.Case = GetOrCreateCase(int.Parse(parts[7]));
                    if (!dbItemsByCase.TryGetValue(@event.Case.Id, out var events))
                    {
                        events = new List<CaseEvent>();
                        dbItemsByCase.Add(@event.Case.Id, events);
                    }

                    events.Add(@event);
                }
                catch (Exception exception)
                {
                    Console.Error.WriteLine("line number: " + lineNumber);
                    foreach (var part in parts)
                        Console.Error.WriteLine(part);
                    Console.WriteLine(exception);
                    Assert.Fail();
                }

                lineNumber++;
            }

            const string logFileDir = @"c:\temp\logs";
            var files = Directory.GetFiles(logFileDir, "*.data");

            foreach (var file in files)
            {
                try
                {
                    UpdateCaseEventRecordAsync.Request request;
                    using (var stream = File.OpenRead(file))
                    {
                        request = JsonReaderWriter.DeserializeFromJsonStream<UpdateCaseEventRecordAsync.Request>(stream);
                    }

                    if (!dbItemsByCase.TryGetValue(request.CaseId, out var events))
                    {
                        continue;
                    }

                    if (!string.IsNullOrEmpty(request.Details))
                    {
                        request.Details = request.Details.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join("");
                    }

                    request.Details = request.Details ?? "";
                    var caseEventType = SuitCaseEventType.GetFor(request.CaseEventTypes.Single());
                    var documentType = DocumentType.GetFor(request.DocumentType);
                    if (UpdateCaseEventRecordAsync.IsDuplicate(caseEventType, documentType, request.ReferenceId, request.CreateDate, request.Details, events))
                    {
                        File.Delete(file);
                        File.Delete(file.Replace(".data", ".request"));
                    }
                }
                catch (Exception exception)
                {
                    Console.Error.WriteLine("file:" + file);
                    Console.WriteLine(exception);
                    throw;
                }
            }

            return;

            Case GetOrCreateCase(int id)
            {
                if (cases.TryGetValue(id, out var @case))
                {
                    return @case;
                }

                @case = new Case { Id = id };
                cases.Add(id, @case);

                return @case;
            }
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Get_document_generation_times()
        {
            const string logFileDir = @"c:\temp\logs";
            var files = Directory.GetFiles(logFileDir, "*.request");
            var differences = new List<TimeSpan>();
            var fileDates = new List<DateTime>();
            foreach (var file in files)
            {
                var createDate = File.GetLastWriteTime(file);
                var parts = Path.GetFileNameWithoutExtension(file).Split('_');
                var requestDate = new DateTime(int.Parse(parts[0].Substring(0, 4)), int.Parse(parts[0].Substring(4, 2)), int.Parse(parts[0].Substring(6, 2)), int.Parse(parts[1].Substring(0, 2)), int.Parse(parts[1].Substring(2, 2)), int.Parse(parts[1].Substring(4, 2)));
                var difference = createDate - requestDate;
                fileDates.Add(requestDate);
                differences.Add(difference);
            }

            var minDate = fileDates.Min();
            var maxDate = fileDates.Max();
            Console.WriteLine("First file date: " + minDate);
            Console.WriteLine("Last file date: " + maxDate);
            Console.WriteLine("Total documents generated: " + differences.Count);

            var minDifference = differences.Min();
            Console.WriteLine("Fastest: " + minDifference.TotalSeconds + " seconds");
            var maxDifference = differences.Max();
            Console.WriteLine("Slowest: " + maxDifference.TotalSeconds + " seconds");
            differences.Sort();
            var medianDifference = differences[differences.Count / 2];
            Console.WriteLine("Median: " + medianDifference.TotalSeconds + " seconds");
            var averageDifference = differences.Sum(x => x.TotalSeconds) / differences.Count;
            Console.WriteLine("Average: " + averageDifference + " seconds");
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Compare_Answer_logs_to_answers_from_db()
        {
            const string logDir = @"c:\temp\logs\";
            var files = Directory.GetFiles(logDir, "*.log")
                .Where(x => !x.Contains("error"))
                .Where(x => x.Contains("Answer_Save"));

            var dbData = File.ReadAllLines(Path.Combine(logDir, "allanswers.csv"))
                .Select(x => x.Split(','))
                .Select(x => new AnswerModel
                {
                    CaseId = int.Parse(x[0]),
                    AnswerDate = x.Last() == "NULL" ? (DateTime?)null : DateTime.Parse(x.Last()),
                    Attorney = new AttorneyAngularModel
                    {
                        Name = string.Join(", ", x.Skip(1).Take(x.Length - 3)) == "NULL" ? null : string.Join(", ", x.Skip(1).Take(x.Length - 3)),
                        BarNumber = x[x.Length - 2] == "NULL" ? null : x[x.Length - 2]
                    }
                })
                .ToLookup(x => x.CaseId);

            foreach (var file in files)
            {
                var detail = JsonReaderWriter.DeserializeFromJsonFile<LogAction>(file);
                AnswerModel model;
                if (!(detail.ModelJson is null))
                {
                    model = JsonReaderWriter.DeserializeFromJsonString<AnswerModel>(detail.ModelJson);
                }
                else if (!(detail.Model is null))
                {
                    try
                    {
                        model = (AnswerModel)detail.Model;
                    }
                    catch
                    {
                        var content = File.ReadAllText(file);
                        var start = content.IndexOf("\"Model\":", StringComparison.CurrentCulture) + "\"Model\":".Length;
                        var end = content.IndexOf("\"ModelJson\":", StringComparison.CurrentCulture);
                        var json = content.Substring(start, end - start).Trim().TrimEnd(',');
                        model = JsonReaderWriter.DeserializeFromJsonString<AnswerModel>(json);
                    }
                }
                else
                {
                    continue;
                }

                var caseId = model.CaseId;
                var name = model.Attorney.Name;
                var barNumber = model.Attorney.BarNumber;
//				var answerdate = model.AnswerDate;
                if (name is null && barNumber is null)
                {
                    continue;
                }

                var parsedName = (name ?? "").Replace("(", " ").Replace(")", " ").Replace("\"", " ").ParseName();

                var dbEntriesForCase = dbData[caseId].ToList();
                if (!dbEntriesForCase.Any())
                {
                    Console.WriteLine(file + " - case " + caseId + " has no answers");
                    continue;
                }

                var match = dbEntriesForCase
                    .Where(x =>
                    {
                        Debug.Assert(x.Attorney.Name != null, "x.Attorney.Name != null");
                        return !(x.Attorney is null) && (x.Attorney.BarNumber == barNumber || (!(name is null) && !string.IsNullOrEmpty(parsedName.Surname) && !string.IsNullOrEmpty(x.Attorney.Name) && x.Attorney.Name.Replace("(", " ").Replace(")", " ").Replace("\"", " ").ParseName().Surname.Equals(parsedName.Surname, StringComparison.CurrentCultureIgnoreCase)));
                    })
                    .ToList();
                if (!match.Any())
                {
                    var defendants = model.AnswerDefendants.Select(x => x.Id.ToString()).Join(", ");
                    var attorneys = dbEntriesForCase.Select(x => x.Attorney.Name).Distinct().Join(" - ");
                    Console.WriteLine(file + " - no entries for attorney " + name + " bar# " + barNumber + " case " + caseId + " defendants " + defendants + " attorneys " + attorneys);
                }
            }
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void delete_log_files_that_do_not_contain_a_particular_value()
        {
            var userActionList = Directory.GetFiles(@"c:\projects\mvba-suit\src\SuitSystem.Logs\", "*.log")
                .Select(file =>
                {
                    var fileName = Path.GetFileNameWithoutExtension(file);
                    var nameIndex = fileName.IndexOfAny("abcdefghijklmnopqrstuvwxyz".ToArray());
                    var statusIndex = fileName.IndexOf('.', nameIndex);
                    var userAction = fileName.Substring(nameIndex, statusIndex - nameIndex);
                    var userNameEnd = userAction.IndexOf('_');
                    return new
                    {
                        Name = userAction.Substring(0, userNameEnd),
                        Action = userAction.Substring(userNameEnd + 1),
                        Date = file.Substring(0, 8),
                        File = file
                    };
                });

            foreach (var action in userActionList)
            {
                var content = File.ReadAllText(action.File);
                if (!content.Contains("18021025") && !content.Contains("17926948"))
                {
                    File.Delete(action.File);
                }
            }
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Dump_bankruptcy_user_paths_to_GraphViz_notation()
        {
            var userActionList = Directory.GetFiles(@"c:\projects\mvba-suit\src\SuitSystem.Logs\")
                .Select(Path.GetFileNameWithoutExtension)
                .OrderBy(x => x)
                //.Where(file => file.StartsWith("20120404"))
                .Select(file =>
                {
                    var nameIndex = file.IndexOfAny("abcdefghijklmnopqrstuvwxyz".ToArray());
                    var statusIndex = file.IndexOf('.', nameIndex);
                    var userAction = file.Substring(nameIndex, statusIndex - nameIndex);
                    var userNameEnd = userAction.IndexOf('_');
                    return new
                    {
                        Name = userAction.Substring(0, userNameEnd),
                        Action = userAction.Substring(userNameEnd + 1),
                        Date = file.Substring(0, 8)
                    };
                })
                .GroupBy(x => x.Name)
                .ToList();

            var bankruptcyPeople = new[] { "kmorriss", "denise", "vickie", "sragsdale" };

            var actionsToIgnore = new HashSet<string>
            {
                "Case_GetCourtsForCounty",
                "Case_IsCaseInActiveWorkingSet",
                "BankruptcyCase_PopulateBankruptcyCase",
                "BankruptcyCase_GetCourtDistrictsForState",
                "BankruptcyCase_GetCourtDivisionsForStateAndDistrict",
                "Address_GetAccumailedAddress"
            };

            foreach (var userActions in userActionList.Where(x => bankruptcyPeople.Contains(x.Key)))
            {
                var previous = userActions.Key;
                var nodesSeen = new HashSet<string>();
                var nodes = new List<string>();
                var routes = new Dictionary<string, int>();
                var previousDate = "";

                foreach (var action in userActions.Select(x => x))
                {
                    var date = action.Date;
                    if (date != previousDate)
                    {
                        previous = userActions.Key;
                        previousDate = date;
                    }

                    var current = userActions.Key + "_" + action.Action;
                    if (actionsToIgnore.Contains(action.Action))
                    {
                        continue;
                    }

                    if (!nodesSeen.Contains(action.Action))
                    {
                        nodes.Add("\t" + current + " [ label=\"" + action.Action + "\"];");
                        nodesSeen.Add(action.Action);
                    }

                    var route = "\t" + previous + " -> " + current + "";
                    if (!routes.TryGetValue(route, out var timesRouteTaken))
                    {
                        routes[route] = 1;
                    }
                    else
                    {
                        routes[route] = 1 + timesRouteTaken;
                    }

                    previous = current;
                }

                Console.WriteLine("digraph paths {");
                Console.WriteLine("\t" + userActions.Key + " [ label=\"" + userActions.Key + "\"];");
                foreach (var node in nodes)
                {
                    Console.WriteLine(node);
                }

                var mostTraveledRoute = routes.Max(x => x.Value);
                const int maxLineWidth = 25;
                var scale = Math.Max(1, mostTraveledRoute / maxLineWidth);
                foreach (var route in routes)
                {
                    Console.WriteLine(route.Key + " [ fontcolor = \"blue\" penwidth = " + Math.Max(1, route.Value / scale) + " label = \"" + route.Value + " time" + (route.Value != 1 ? "s" : "") + "\" ];");
                }

                Console.WriteLine("}");
            }
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void extract_all_pacer_data_from_log_files()
        {
            var userActionList = Directory.GetFiles(@"c:\projects\mvba-suit\src\SuitSystem.Logs\", "*.log")
                .Select(file =>
                {
                    var fileName = Path.GetFileNameWithoutExtension(file);
                    var nameIndex = fileName.IndexOfAny("abcdefghijklmnopqrstuvwxyz".ToArray());
                    var statusIndex = fileName.IndexOf('.', nameIndex);
                    var userAction = fileName.Substring(nameIndex, statusIndex - nameIndex);
                    var userNameEnd = userAction.IndexOf('_');
                    return new
                    {
                        Name = userAction.Substring(0, userNameEnd),
                        Action = userAction.Substring(userNameEnd + 1),
                        Date = file.Substring(0, 8),
                        File = file
                    };
                });

            var index = 1;
            foreach (var action in userActionList)
            {
                if (action.Action.Contains("BankruptcyCase_SaveNew"))
                {
                    var content = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = true }.DeserializeFromFile<LogAction>(action.File);

                    var request = (BankruptcyCaseEditAngularModel)content.Model;
                    var path = Path.GetDirectoryName(action.File);
                    var fileName = "pacer_" + index.ToString().PadLeft(4, '0') + ".txt";
                    index++;
// ReSharper disable once AssignNullToNotNullAttribute
                    var outFileName = Path.Combine(path, fileName);
                    File.WriteAllText(outFileName, request.PacerSummary);
                }

                File.Delete(action.File);
            }
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Find_dates_Clerks_changed()
        {
            const string dir = @"C:\temp\logs\";

            var files = Directory.GetFiles(dir, "*.log");

            foreach (var file in files)
            {
                var action = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = true }.DeserializeFromFile<LogAction>(file);
                var model = (ClerkModel)action.Model;
                Console.WriteLine("update Clerk set DateLastUpdated = '" + action.ActionDate + "' where Id=" + model.Id);
            }
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Find_dates_LawOfficers_changed()
        {
            const string dir = @"C:\temp\logs\";

            var files = Directory.GetFiles(dir, "*.log");

            foreach (var file in files)
            {
                var action = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = true }.DeserializeFromFile<LogAction>(file);
                var model = (LawOfficerAngularModel)action.Model;
                Console.WriteLine("update LawOfficer set DateLastUpdated = '" + action.ActionDate + "' where Id=" + model.Id);
            }
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Find_entries_affecting_a_specific_tract()
        {
            const string dir = @"C:\projects\mvba-suit\src\SuitSystem.Logs";
            const string accountNumber = "G00831";

            var files = Directory.GetFiles(dir).OrderBy(x => x).ToList();

            foreach (var file in files)
            {
                var json = File.ReadAllText(file);
                if (!json.Contains(accountNumber))
                {
                    continue;
                }

                Console.WriteLine("Found in file " + file);
                var action = JsonReaderWriter.DeserializeFromJsonFile<LogAction>(file);
                var type = Type.GetType(action.ModelType);
                Debug.Assert(type != null, nameof(type) + " != null");
                if (type.Name == nameof(BankruptcyTractModel))
                {
                    HandleNewBankruptcyTractModel(action.ModelJson);
                }
                else if (type.Name == nameof(PropertyAccountModel))
                {
                    HandleBankruptcyPropertyAccountModel(action.ModelJson);
                }

                Console.WriteLine("----------------------------------------");
            }
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Get_Judgment_info_from_Case_save_logs()
        {
            const string dir = @"D:\impactlogs\";
            var files = Directory.GetFiles(dir, "*.log").Reverse().ToList();
            var sb = new List<string>();
            foreach (var file in files)
            {
                var action = JsonReaderWriter.DeserializeFromJsonFile<LogAction>(file);
                CaseInfo model;
                if (!(action.ModelJson is null))
                {
                    model = JsonReaderWriter.DeserializeFromJsonString<CaseInfo>(action.ModelJson);
                }
                else if (!(action.Model is null))
                {
                    dynamic actionModel = (JObject)action.Model;
                    model = new CaseInfo
                    {
                        Id = actionModel.Id,
                        JudgmentDate = actionModel.JudgmentDate,
                        JudgmentType = actionModel.JudgmentType
                    };
                }
                else
                {
                    continue;
                }

                if (!model.JudgmentDate.HasValue || model.JudgmentType is null || model.Id == 0)
                {
                    continue;
                }

                sb.Add("update [Case] set JudgmentDate = '" + model.JudgmentDate.Value.ToString("d") + "' where Id=" + model.Id + " and JudgmentDate is null and JudgmentType = '" + model.JudgmentType + "'");
            }

            File.WriteAllLines(@"D:\impactlogs\jd\script.sql", sb.Distinct());
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Get_legal_description_from_all_new_tracts()
        {
            const string dir = @"C:\projects\mvba-suit\src\SuitSystem.Logs";

            var files = Directory.GetFiles(dir).OrderBy(x => x).ToList();

            foreach (var file in files.Where(x => x.Contains("NewBankruptcyTract_Save")))
            {
                var action = JsonReaderWriter.DeserializeFromJsonFile<LogAction>(file);
                var request = JsonReaderWriter.DeserializeFromJsonString<BankruptcyTractModel>(action.ModelJson);
                WriteSql(request);
            }
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Get_log_runtime_stats()
        {
            const string logDir = @"c:\temp\logs\";
            var files = Directory.GetFiles(logDir, "2*.log")
                .Where(x => !x.Contains("error"))
                .Where(x => !x.Contains("failure"))
                .ToList();
            var records = files
                .Select(x => new LogInfo(x));
            var groupedByAction = records.GroupBy(x => x.Action).Select(x => new LogStat(x));

            var header = "Action\tCount\tTotal Seconds\tAverage\tMedian\tStd Dev\tMax\tWho Max";
            var lines = new List<string>
            {
                header.Replace("\t",",")
            };
            Console.WriteLine(header);
            foreach (var action in groupedByAction.OrderByDescending(x => x.Median))
            {
                var line = action.Action + "\t" + action.Count + "\t" + action.TotalTime.TotalSeconds + "\t" + action.Average.TotalSeconds + "\t" + action.Median.TotalSeconds + "\t" + action.StandardDeviation.TotalSeconds + "\t" + action.Max.TotalSeconds + "\t" + action.WhoWorst;
                if (lines.Count < 11)
                {
                    Console.WriteLine(line);
                }

                lines.Add(line.Replace("\t",","));
            }

            var date = files[0].Split('_')[0].Split('\\').Last();
            var timingsCsv = @"c:\temp\logs\action_timings_"+ date + ".csv";
            File.WriteAllLines(timingsCsv, lines);
            Console.WriteLine("Wrote full timings to "+ timingsCsv);
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Get_PACER_data_from_Create_Bankruptcy_Case_request()
        {
            const string file = @"c:\projects\mvba-suit\src\SuitSystem.Logs\20120709_133936_117.4396_vickie_BankruptcyCase_SaveNew.success.log";

            var action = JsonReaderWriter.DeserializeFromJsonFile<LogAction>(file);

            var request = JsonReaderWriter.DeserializeFromJsonString<BankruptcyCaseEditAngularModel>(action.ModelJson);
            Console.WriteLine(request.PacerSummary);
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Get_search_bankruptcies_for_suits_info()
        {
            var lastActions = Directory.GetFiles(@"C:\temp\log\")
                .Where(x => x.EndsWith(".log"))
                .OrderBy(x => x)
                .ToList();
            var id = 1;
            var loginNames = GetLoginNameToIdLookup();

            using (var caseInfo = File.CreateText(@"C:\temp\caseinfo.txt"))
            {
                using (var caseEvents = File.CreateText(@"C:\temp\caseevents.txt"))
                {
                    var dateTime = new DateTime(2015, 08, 20, 18, 55, 00);
                    foreach (var lastAction in lastActions)
                    {
                        var filePath = lastAction;
                        var action = JsonReaderWriter.DeserializeFromJsonFile<LogAction>(filePath);
                        var date = action.ActionDate;
                        if (DateTime.Parse(date) < dateTime)
                        {
                            continue;
                        }

                        var who = action.LoginName;
//						loginNames.Add(who);
                        SuitCaseModel model;
                        if (!(action.ModelJson is null))
                        {
                            model = JsonReaderWriter.DeserializeFromJsonString<SuitCaseModel>(action.ModelJson);
                        }
                        else if (!(action.Model is null))
                        {
                            dynamic obj = action.Model;
                            model = new SuitCaseModel
                            {
                                Id = (int)obj.Id.Value,
                                DefendantSearchTerms = obj.DefendantSearchTerms.Value
                            };
                        }
                        else
                        {
                            Console.WriteLine("file " + filePath + " has no model.");
                            continue;
                        }

                        var caseId = model.Id;
                        var searchTerms = model.DefendantSearchTerms;
                        if (!(searchTerms is null))
                        {
                            var userId = loginNames.TryGetValue(who, out var name) ? name.ToString() : "(select top 1 id from [user] where loginname = '" + who + "')";
                            var line = "insert into CaseEvent select " + id + ",'bankruptciessearched','none','" + date + "','" + date + "','" + searchTerms.Replace("'", "''") + "',null," + caseId + ", " + userId;
                            caseEvents.WriteLine(line.Replace("'", "''"));
                            id++;
                        }

                        {
                            var line = "update [case] set BankruptciesLastChecked = '" + date + "' where id = " + caseId + " and (BankruptciesLastChecked is null or BankruptciesLastChecked < '" + date + "')";
                            caseInfo.WriteLine(line.Replace("'", "''"));
                        }
                    }
                }
            }
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Get_search_suits_for_bankruptcies_info()
        {
            var lastActions = Directory.GetFiles(@"C:\temp\log\")
                .Where(x => x.EndsWith(".log"))
                .OrderBy(x => x)
                .ToList();
            var id = 1;
            var loginNames = GetLoginNameToIdLookup();

            using (var caseInfo = File.CreateText(@"C:\temp\bankruptcycaseinfo.txt"))
            {
                using (var caseEvents = File.CreateText(@"C:\temp\bankruptcycaseevents.txt"))
                {
                    foreach (var lastAction in lastActions)
                    {
                        var filePath = lastAction;
                        var action = JsonReaderWriter.DeserializeFromJsonFile<LogAction>(filePath);
                        var date = action.ActionDate;
                        var who = action.LoginName;

                        BankruptcyCaseViewModel model;
                        if (!(action.ModelJson is null))
                        {
                            model = JsonReaderWriter.DeserializeFromJsonString<BankruptcyCaseViewModel>(action.ModelJson);
                        }
                        else if (!(action.Model is null))
                        {
                            dynamic obj = action.Model;
                            model = new BankruptcyCaseViewModel
                            {
                                Id = obj.Id.Value,
                                DebtorSearchTerms = obj.DebtorSearchTerms.Value
                            };
                        }
                        else
                        {
                            Console.WriteLine("file " + filePath + " has no model.");
                            continue;
                        }

                        var bankruptcyCaseId = model.Id;
                        var searchTerms = model.DebtorSearchTerms;
                        if (!(searchTerms is null))
                        {
                            var line = "insert into BankruptcyCaseEvent select " + id + ",'suitssearched','none','" + date + "','" + date + "','" + searchTerms.Replace("'", "''") + "',null," + bankruptcyCaseId + ", " + loginNames[who];
                            caseEvents.WriteLine(line.Replace("'", "''"));
                        }

                        {
                            var line = "update BankruptcyCase set SuitsLastChecked = '" + date + "' where id = " + bankruptcyCaseId + " and (SuitsLastChecked is null or SuitsLastChecked < '" + date + "')";
                            caseInfo.WriteLine(line.Replace("'", "''"));
                        }
                        id++;
                    }
                }
            }
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Get_sql_for_bankruptcy_case_update_taxes_TaxesLastChecked_date()
        {
            // export *updatebankruptcytaxes_Edit* from all log archives
            const string dir = @"c:\temp\logs\";
            var outFileName = Path.Combine(dir, "0043_set_BankruptcyCase_TaxesLastChecked.sql");
            File.Delete(outFileName);
            var kv = new List<KeyValuePair<long, DateTime>>();
            foreach (var f in Directory.GetFiles(dir, "*updatebankruptcytaxes_Edit*"))
            {
                var action = JsonReaderWriter.DeserializeFromJsonFile<LogAction>(f);
                if (action.ModelJson is null && action.Model is null)
                {
                    continue;
                }

                var model = action.ModelJson ?? action.Model;

                if (model is null)
                {
                    continue;
                }

                long caseId;
                if (model is long || model is int)
                {
                    caseId = Convert.ToInt64(model);
                }
                else if (!long.TryParse((string)model, out caseId))
                {
                    continue;
                }

                kv.Add(new KeyValuePair<long, DateTime>(caseId, DateTime.Parse(action.ActionDate)));
            }

            var outfile = File.OpenWrite(outFileName);
            using (var writer = new StreamWriter(outfile))
            {
                foreach (var grp in kv.GroupBy(x => x.Key).Select(x => x.OrderByDescending(y => y.Value).First()).GroupBy(x => x.Value.Date))
                {
                    var ids = grp.Select(x => x.Key).Join(", ");
                    var sqlDate = grp.Key.Year + "/" + grp.Key.Month.ToString().PadLeft(2, '0') + "/" + grp.Key.Day.ToString().PadLeft(2, '0');
                    writer.WriteLine("update [bankruptcycase] set TaxesLastChecked = '" + sqlDate + "' where id in (" + ids + ") and (TaxesLastChecked is null or TaxesLastChecked < '" + sqlDate + "')");
                }
            }
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Get_sql_for_case_update_taxes_TaxesLastChecked_date()
        {
            // export *updatetaxes_Edit* from all log archives
            const string dir = @"c:\temp\logs\";
            var outFileName = Path.Combine(dir, "0042_set_Case_TaxesLastChecked.sql");
            File.Delete(outFileName);
            var kv = new List<KeyValuePair<long, DateTime>>();
            foreach (var f in Directory.GetFiles(dir, "*updatetaxes_Edit*"))
            {
                var action = JsonReaderWriter.DeserializeFromJsonFile<LogAction>(f);
                if (action.ModelJson is null && action.Model is null)
                {
                    continue;
                }

                var model = action.ModelJson ?? action.Model;

                if (model is null)
                {
                    continue;
                }

                long caseId;
                if (model is long || model is int)
                {
                    caseId = Convert.ToInt64(model);
                }
                else if (!long.TryParse((string)model, out caseId))
                {
                    continue;
                }

                kv.Add(new KeyValuePair<long, DateTime>(caseId, DateTime.Parse(action.ActionDate)));
            }

            var outfile = File.OpenWrite(outFileName);
            using (var writer = new StreamWriter(outfile))
            {
                foreach (var grp in kv.GroupBy(x => x.Key).Select(x => x.OrderByDescending(y => y.Value).First()).GroupBy(x => x.Value.Date))
                {
                    var ids = grp.Select(x => x.Key).Join(", ");
                    var sqlDate = grp.Key.Year + "/" + grp.Key.Month.ToString().PadLeft(2, '0') + "/" + grp.Key.Day.ToString().PadLeft(2, '0');
                    writer.WriteLine("update [case] set TaxesLastChecked = '" + sqlDate + "' where id in (" + ids + ") and (TaxesLastChecked is null or TaxesLastChecked < '" + sqlDate + "')");
                }
            }
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Get_sql_to_update_bankruptcy_statistic_entries_where_the_event_date_does_not_match_the_create_date()
        {
            var mediator = IoCUtility.GetInstance<IMediator>();
            const string dir = @"c:\projects\mvba-suit\src\SuitSystem.Logs\";
            foreach (var file in Directory.GetFiles(dir, "*BankruptcyDocumentGeneration_Gen*"))
            {
                LogAction action;
                try
                {
                    action = JsonReaderWriter.DeserializeFromJsonFile<LogAction>(file);
                }
                catch (Exception exception)
                {
                    Console.WriteLine("failed to deserialize file " + file + "\n" + exception);
                    throw;
                }

                if (action.ModelJson is null)
                {
                    continue;
                }

                var request = JsonReaderWriter.DeserializeFromJsonString<BankruptcyDocumentsModel>(action.ModelJson);

                //Console.WriteLine(file);

                var caseId = request.DocumentSelectorModel.Id;
                if (!request.SignYear.HasValue)
                {
                    continue;
                }

                var createDate = DateTime.Parse(action.ActionDate);

                var pattern = "MMM ";
                if (createDate.Day < 10)
                {
                    pattern += " ";
                }

                pattern += "d yyyy ";
                if (createDate.Hour < 10 || (createDate.Hour > 12 && createDate.Hour < 22))
                {
                    pattern += " ";
                }

                pattern += "h:mmtt";
                var createDateStr = createDate.ToString(pattern);

                var signMonth = mediator.Send(new GetMonth.Request(request.SignMonth)).Result.MonthNumber;
                if (createDate.Year == request.SignYear && createDate.Month == signMonth && createDate.Day == request.SignDay)
                {
                    continue;
                }

                Console.WriteLine(
                    "update BankruptcyStatistic set EventDate = '" + signMonth + "/" + request.SignDay + "/" + request.SignYear + @"'
-- select cast(createdate as nvarchar), * from BankruptcyStatistic
where bankruptcycase_id = " + caseId + " and cast(createdate as nvarchar) = '" + createDateStr + "' -- " + createDate);
            }
        }

//		[Test][Retry(2)]
//		[Ignore("manual")]
//		public void Add_CauseNumber_and_JudgmentDates_to_Enterprise_TractSold_and_TractBidInTrust_last_action_messages()
//		{
//			var propertyAccountIdToCaseInfoLookup = LoadPropertyAccountIdToCaseInfoLookup();
//			var lastActions = Directory.GetFiles(@"C:\projects\mvba-suit\src\Enterprise.Messages\")
//				.Where(x => x.EndsWith(".data"))
//				.OrderBy(x => x)
//				.ToList();
//
//			foreach (var lastAction in lastActions)
//			{
//				var filePath = lastAction;
//				var json = File.ReadAllText(filePath);
//				if (!(json.Contains(@"""Event"": ""Tract Sold") || json.Contains(@"Event"": ""Tract Bid in Trust")))
//				{
//					File.Delete(filePath);
//					File.Delete(filePath.Replace(".data", ".request"));
//					continue;
//				}
//				if (!json.Contains(@"""CauseNumber"": null"))
//				{
//					File.Delete(filePath);
//					File.Delete(filePath.Replace(".data", ".request"));
//					continue;
//				}
//
//				var action = JsonReaderWriter.DeserializeFromJsonFile<LastAction>(filePath);
//				if (propertyAccountIdToCaseInfoLookup.ContainsKey(action.Id))
//				{
//					if (!(action.JudgmentDate is null) || !(action.JudgmentFromYear is null) || !(action.JudgmentToYear is null))
//					{
//						Console.WriteLine(action.Event);
//					}
//					var caseInfo = propertyAccountIdToCaseInfoLookup[action.Id];
//					action.CauseNumber = caseInfo.CauseNumber;
//					action.JudgmentDate = caseInfo.JudgmentDate;
//					action.JudgmentFromYear = caseInfo.JudgmentFromYear;
//					action.JudgmentToYear = caseInfo.JudgmentToYear;
//				}
//				else
//				{
//					File.Delete(filePath);
//					File.Delete(filePath.Replace(".data", ".request"));
//					continue;
//				}
//				JsonReaderWriter.SerializeToFile(action, filePath);
//			}
//		}

//		[Test][Retry(2)]
//		[Ignore("manual")]
//		public void Add_CauseNumber_to_Enterprise_Case_Filed_last_action_messages()
//		{
//			var propertyAccountIdToCaseInfoLookup = LoadPropertyAccountIdToCaseInfoLookup();
//			var lastActions = Directory.GetFiles(@"C:\projects\mvba-suit\src\Enterprise.Messages\")
//				.Where(x => x.EndsWith(".data"))
//				.OrderBy(x => x)
//				.ToList();
//
//			foreach (var lastAction in lastActions)
//			{
//				var filePath = lastAction;
//				var json = File.ReadAllText(filePath);
//				if (!json.Contains(@"""Event"": ""Suit Filed"))
//				{
//					File.Delete(filePath);
//
//					File.Delete(filePath.Replace(".data", ".request"));
//					continue;
//				}
//				if (!json.Contains(@"""CauseNumber"": null"))
//				{
//					File.Delete(filePath);
//					File.Delete(filePath.Replace(".data", ".request"));
//					continue;
//				}
//
//				var action = JsonReaderWriter.DeserializeFromJsonFile<LastAction>(filePath);
//				if (propertyAccountIdToCaseInfoLookup.ContainsKey(action.Id))
//				{
//					action.CauseNumber = propertyAccountIdToCaseInfoLookup[action.Id].CauseNumber;
//				}
//				else
//				{
//					File.Delete(filePath);
//					File.Delete(filePath.Replace(".data", ".request"));
//					continue;
//				}
//				JsonReaderWriter.SerializeToFile(action, filePath);
//			}
//		}

        [Test][Retry(2)]
        [Ignore("manual")]
        [SuppressMessage("ReSharper", "IdentifierTypo")]
        public void Read_svclog_tokenized()
        {
            const string path = @"C:\temp\logs\trace2.svclog";
            // make wanted empty if you want all NFRCs instead of specific ones
            var wanted = new HashSet<string>
            {
                "BBCVDB", "BBDTYK", "BHLRST", "BMZJMP", "BNBTDH", "BTNSTX", "BVJYXX", "BWDLGY", "CJLNCZ", "CLHRHC",
                "CMHQGF", "CQVNLN", "CTBFJL", "CVDQDX", "CWZXQD", "DDFVLJ", "DDKYFT", "DLFKTR", "DNYLNH", "DSVZHQ",
                "DTLGFR", "DVPQBY", "DXTSXR", "FBZZSP", "FPYGLL", "FQBLPB", "FYZPFP", "FZVFKH", "GBMMJS", "GDXRVK",
                "GKKZXQ", "GLHNLW", "GPHNRW", "GVNYVC", "GVRJLQ", "HMSFZH", "HRYCYM", "HWYMVB", "HZLYLS", "JKJDMJ",
                "JLQRQT", "JMHWBW", "JMMXDQ", "JNQFHS", "JNWHWH", "JTCDLM", "JTPHNM", "JXXLWX", "KJQYVY", "KJTNPG",
                "KKPYPY", "KLKHSH", "KLZHSQ", "KNQHMG", "KPZMWN", "KRWMFM", "KSDYVY", "KSJFFZ", "KVRGTQ", "KWVTLB",
                "LBYGVH", "LCDQML", "LCLHKC", "LHLBJX", "LHQBSS", "LJLJRR", "LJQXQJ", "LQJQLZ", "LRJPTY", "LYTPLT",
                "MDBKJM", "MGBVYK", "MHJBKF", "MKBQQQ", "MQHYFC", "MRHJGJ", "MVNCVC", "NDWDWC", "NHFVJD", "NMTXLW",
                "PBGCYR", "PBKTKQ", "PCQDFF", "PRJQXJ", "QBGLTQ", "QFYKPM", "QHMXNV", "QJZBLJ", "QLZYGJ", "QRSMLY",
                "QVRZQR", "QWJMQY", "RGBDBD", "RRKHXP", "RZMTHK", "SDMMXC", "SGTLXF", "SRKGMF", "TQBNWH", "TQQYJX",
                "TQRBPS", "TRKYYV", "VCLNCM", "VCMVQB", "VMHFYR", "VRBPMB", "VTMYLD", "VTPBVD", "VZHDRR", "VZJCTK",
                "WDWBMF", "WGBCZM", "WJBBZX", "WMLXDM", "WPLPXL", "WYWRJT", "XJFDLS", "XLQMJH", "XMJSZH", "XMQCLB",
                "XPPPRF", "XWCMTX", "XXTQMN", "XZBNBB", "YBFPNQ", "YDJHZM", "YFHHPM", "YGMBJZ", "YHDRBC", "YNXPBS",
                "YRCXVD", "YWJCFV", "ZCSNXC", "ZFGKSZ", "ZJQLRK", "ZQBWQV", "ZVVHTT", "ZXMZQZ", "ZXYMMH", "ZYFFCW",
                "ZZJLPD"
            };

            var tokenizer = new StreamTokenizer();
            var stringBuilder = new StringBuilder();
            var collecting = false;
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                foreach (var token in tokenizer.Tokenize(stream, "<NotifyFilingReviewCompleteRequestMessage", "</NotifyFilingReviewCompleteRequestMessage>"))
                {
                    if (token is DataToken)
                    {
                        if (collecting)
                        {
                            stringBuilder.Append(token.Value);
                        }

                        continue;
                    }

                    if (token is SpecialToken)
                    {
                        switch (token.Value)
                        {
                            case "<NotifyFilingReviewCompleteRequestMessage":
                                stringBuilder.Length = 0;
                                stringBuilder.Append(token.Value);
                                collecting = true;
                                continue;
                            case "</NotifyFilingReviewCompleteRequestMessage>":
                                collecting = false;
                                stringBuilder.Append(token.Value);
                                var text = stringBuilder.ToString();
                                var filingIdStart = text.IndexOf("DocumentFileControlID>", StringComparison.CurrentCulture);
                                filingIdStart += "DocumentFileControlID>".Length;
                                var filingIdEnd = text.IndexOf("<", filingIdStart, StringComparison.CurrentCulture);
                                var filingId = text.Substring(filingIdStart, filingIdEnd - filingIdStart);
                                var caseControlNumber = filingId.Split('.')[1];
                                if (wanted.Count > 0 && !wanted.Contains(caseControlNumber))
                                {
                                    continue;
                                }

                                var dateStart = text.IndexOf("nc:DateTime>", StringComparison.CurrentCulture) + "nc:DateTime>".Length;
                                var dateEnd = text.IndexOf("<", dateStart, StringComparison.CurrentCulture);
                                var date = DateTime.Parse(text.Substring(dateStart, dateEnd - dateStart));

                                var fileName = "nfrc_" + date.ToString("yyyyMMdd.HHmmss") + "_" + filingId + ".data";
                                File.WriteAllText(Path.Combine(@"C:\temp\logs\", fileName), text);
                                fileName = fileName.Replace(".data", ".request");
                                var header = @"{
  ""$type"": ""SuitSystem.Core.Messaging.MessageRequest, MvbaCore.ThirdParty"",
  ""CreatedBy"": null,
  ""Priority"": 610,
  ""SourceSystem"": 2,
  ""TaskType"": 41,
  ""TimeStamp"": """ + text.Substring(dateStart, dateEnd - dateStart) + @""",
  ""TypeOfData"": ""xml""
}";
                                File.WriteAllText(Path.Combine(@"C:\temp\logs\", fileName), header);

                                continue;
                        }
                    }
                }
            }
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Statistic_download_request()
        {
            const string file = @"C:\projects\mvba-suit\src\SuitSystem.Logs\20120327_120525_050.743_mthompson_Statistic_DownloadDetails.error.log";

            var action = JsonReaderWriter.DeserializeFromJsonFile<LogAction>(file);

            Console.WriteLine(action.ModelJson);
        }
    }
}