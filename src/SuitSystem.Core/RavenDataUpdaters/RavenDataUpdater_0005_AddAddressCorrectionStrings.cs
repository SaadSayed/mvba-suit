using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0005_AddAddressCorrectionStrings : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0005_AddAddressCorrectionStrings(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		public void Update()
		{
			Console.WriteLine(GetType().Name+" starts...");

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				var businessNameStringMatches = new DataloadAddressMappingStrings
				{
					FieldType = GetDataloadAddressBusinessStringMatches.Key,
					StringMatches = GetBusinessNameMatches().ToList()
				};
				session.Store(businessNameStringMatches);

				var careOfNameStringMatches = new DataloadAddressMappingStrings
				{
					FieldType = GetDataloadAddressCareOfStringMatches.Key,
					StringMatches = GetAddressCareOfStringMatches().ToList()
				};
				session.Store(careOfNameStringMatches);

				var streetStringMatches = new DataloadAddressMappingStrings
				{
					FieldType = GetDataloadAddressStreetStringMatches.Key,
					StringMatches = GetAddressStreetMatches().ToList()
				};
				session.Store(streetStringMatches);

				var commentStringMatches = new DataloadAddressMappingStrings
				{
					FieldType = GetDataloadAddressCommentStringMatches.Key,
					StringMatches = GetAddressCommentStringMatches().ToList()
				};
				session.Store(commentStringMatches);

				var undeliverableStringMatches = new DataloadAddressMappingStrings
				{
					FieldType = GetDataloadAddressUndeliverableStringMatches.Key,
					StringMatches = GetUndeliverableStringMatches().ToList()
				};
				session.Store(undeliverableStringMatches);

				var foreignAddressMappingStrings = new DataloadAddressMappingStrings
				{
					FieldType = GetDataloadAddressForeignAddressStringMatches.Key,
					StringMatches = GetForeignAddressMatches().ToList()
				};
				session.Store(foreignAddressMappingStrings);

				session.SaveChanges("initialize address correction strings");
			}

			Console.WriteLine("ends...");
		}

		private static IEnumerable<StringMatch> GetBusinessNameMatches()
		{
			yield return new StringMatch { Text = "401(k) ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "aka ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "bank of america", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "dba ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "dba:", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "d/b/a ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "f/b/o ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "fbo ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "bk of america", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "first state bank", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "frost bank", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "prob ct", MatchType = StringMatchType.StartsWith };

			yield return new StringMatch { Text = "24 hour", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "401k", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "applied", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "century 21", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "comptroller", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "diesel", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "EASTLAND NATL", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "enterprises", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " etal ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "heirs", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "inmate", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "limited liability", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "MOBILE HOME PARK", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "m/h park", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "mgmt", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "natl bank", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "oil & gas", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "properties", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "receiver", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "revocable trust", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "rv park", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "real estate", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "royalty owner", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "services", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "ST OF TEX", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "ST OF TX", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "STATE OF TEX", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "studio", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "tx comp of ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "STATE UNCLAIMED", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "UNCLAIMED ACC", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "UNCLAIMED FUND", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "UNCLAIMED PROP", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " inc ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " llc", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " llp", MatchType = StringMatchType.Contains };

			yield return new StringMatch { Text = " corp", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " energy co", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " inc", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " llc", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " ltd", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " photography", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " (decd)", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " dec'd", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " decd", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = "desi mart", MatchType = StringMatchType.EndsWith };

			yield return new StringMatch { Text = @"20\d{2}.*trust", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = "[a-z] corporation", MatchType = StringMatchType.RegularExpression };

		}

		private static IEnumerable<StringMatch> GetAddressCareOfStringMatches()
		{
			yield return new StringMatch { Text = "attn", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "department", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "property tax", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = @"\%\s*[a-z]", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"^c[\\/][O0]\s*[a-z]", MatchType = StringMatchType.RegularExpression };
		}

		private static IEnumerable<StringMatch> GetAddressCommentStringMatches()
		{
			yield return new StringMatch { Text = "@gmail", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " filed", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " inmate ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " sold ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " to forward", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "abstract", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "abandoned", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "addr", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "address", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "applied", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "b/a per ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "box closed", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "deceased", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "december", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "do not", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "doesn't", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "expired", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "february", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "HOME EQUITY", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "in susp per ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "IN SUSPENCE", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "incorrect", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "last known", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "longer owns", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "mvba", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "no adrs ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "no longer ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "not their", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "not trace", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "november", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "passed away", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "per d/o", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "per oper", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "ph call", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "refused", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "reject", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "remove", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "REPO'D", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "request", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "responsible for", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "retd", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "same adrs", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "see notes", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "september", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "sheriffs sale", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "suit #", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "suspense", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "tax certificate ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "tax stmt ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "taclb ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "temp away", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "this is", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "transfer to", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "transferred to", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "tru irrv", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "u n k n o w n", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "unable", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "uncollectable", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "undel'", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "unk add ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "unknonw", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "unknow", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "unleased", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "unlocated", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "unsigned", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "UNTRACEABLE", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "us treasury", MatchType = StringMatchType.Contains };

			yield return new StringMatch { Text = "200 accts with", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = ":", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "*use", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "a/c #", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "act#", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "add rem", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "asgnd to", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "b/a ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "bankrupt", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "carried @", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "case #", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "cause ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "dated ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "dno ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "due to ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "escheat", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "in susp", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "lease ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "mot @", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "n/a per ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "n@", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "non deliverable", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "not@", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "not ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "no add ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "no cause ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "nt @", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "nt at ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "nt@", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "per ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "see ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "to ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "u/a", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "unk ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "unk:", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "unresolved", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "use #", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "vlb ", MatchType = StringMatchType.StartsWith };

			yield return new StringMatch { Text = "d-roll", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "d roll", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "insf add", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "moved", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "no mail receptacle", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "no such number", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "refused", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "return to sender", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "split-out", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "unclaimed", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "\"unclaimed property\"", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "unk", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "UNKNOW", MatchType = StringMatchType.Is };

			yield return new StringMatch { Text = " doi", MatchType = StringMatchType.EndsWith };

			yield return new StringMatch { Text = "[^0-9] per ", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"^series [0-9a-z\-]+$", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"^use \d+$", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"^#\d{6,}$", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"^\d{4}-\d{4}$", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"\d{1,2}/\d{1,2}/\d{2,4}", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"\d{1,4}-\d{1,4}-\d{2,4}", MatchType = StringMatchType.RegularExpression, Comment = "date or id number"};
		}

		private static IEnumerable<StringMatch> GetForeignAddressMatches()
		{
			yield return new StringMatch { Text = "bangkok", MatchType = StringMatchType.Contains, Comment = "Thailand"};
			yield return new StringMatch { Text = "blandford forum", MatchType = StringMatchType.Contains, Comment = "UK"};
			yield return new StringMatch { Text = "caithness", MatchType = StringMatchType.Contains, Comment = "UK"};
			yield return new StringMatch { Text = "calgary", MatchType = StringMatchType.Contains, Comment = "Canada"};
			yield return new StringMatch { Text = "canada", MatchType = StringMatchType.Contains, Comment = "Canada"};
			yield return new StringMatch { Text = "channel isles", MatchType = StringMatchType.Contains, Comment = "UK"};
			yield return new StringMatch { Text = "county mayo", MatchType = StringMatchType.Contains, Comment= "Ireland" };
			yield return new StringMatch { Text = "den haag", MatchType = StringMatchType.Contains, Comment= "Netherlands" };
			yield return new StringMatch { Text = "goldiwil", MatchType = StringMatchType.Contains, Comment= "Switzerland" };
			yield return new StringMatch { Text = "esperance", MatchType = StringMatchType.Contains, Comment= "Western Australia" };
			yield return new StringMatch { Text = "grand cayman", MatchType = StringMatchType.Contains, Comment= "Cayman Islands" };
			yield return new StringMatch { Text = "great britain", MatchType = StringMatchType.Contains, Comment = "UK"};
			yield return new StringMatch { Text = "im westerfeld", MatchType = StringMatchType.Contains, Comment = "Germany"};
			yield return new StringMatch { Text = "japan", MatchType = StringMatchType.Contains, Comment = "Japan"};
			yield return new StringMatch { Text = "KILMACANOGUE", MatchType = StringMatchType.Contains, Comment = "Ireland"};
			yield return new StringMatch { Text = "medicine hat", MatchType = StringMatchType.Contains, Comment = "Canada"};
			yield return new StringMatch { Text = "montreal", MatchType = StringMatchType.Contains, Comment = "Canada"};
			yield return new StringMatch { Text = "okinawa", MatchType = StringMatchType.Contains, Comment = "Japan"};
			yield return new StringMatch { Text = "port stanley", MatchType = StringMatchType.Contains, Comment = "Ontario, Canada"};
			yield return new StringMatch { Text = "puerto vallarte", MatchType = StringMatchType.Contains, Comment = "Mexico"};
			yield return new StringMatch { Text = "PHILLIPINES", MatchType = StringMatchType.Contains, Comment = "PHILLIPINES"};
			yield return new StringMatch { Text = "russian federation", MatchType = StringMatchType.Contains, Comment = "Russia"};
			yield return new StringMatch { Text = "sao francisco", MatchType = StringMatchType.Contains, Comment = "Brazil"};
			yield return new StringMatch { Text = "saskatoon", MatchType = StringMatchType.Contains, Comment = "Canada"};
			yield return new StringMatch { Text = "south africa", MatchType = StringMatchType.Contains, Comment = "SA"};
			yield return new StringMatch { Text = "suisse", MatchType = StringMatchType.Contains, Comment = "Switzerland"};
			yield return new StringMatch { Text = "taiwan", MatchType = StringMatchType.Contains, Comment = "Taiwan"};
			yield return new StringMatch { Text = "tamaulipas", MatchType = StringMatchType.Contains, Comment = "Mexico"};
			yield return new StringMatch { Text = "taunton somerset", MatchType = StringMatchType.Contains, Comment = "UK"};
			yield return new StringMatch { Text = "toronto", MatchType = StringMatchType.Contains, Comment = "Canada"};
			yield return new StringMatch { Text = "united king", MatchType = StringMatchType.Contains, Comment = "UK"};
			yield return new StringMatch { Text = "u.k.", MatchType = StringMatchType.Contains, Comment = "UK"};
			yield return new StringMatch { Text = "yomitan son", MatchType = StringMatchType.Contains, Comment = "Okinawa Japan"};
			yield return new StringMatch { Text = " ab ", MatchType = StringMatchType.Contains, Comment = "Alberta, Canada"};
			yield return new StringMatch { Text = " bc ", MatchType = StringMatchType.Contains, Comment = "Canada"};
			yield return new StringMatch { Text = " england ", MatchType = StringMatchType.Contains, Comment= "UK" };
			yield return new StringMatch { Text = " nl mex", MatchType = StringMatchType.Contains, Comment = "Mexico"};
			yield return new StringMatch { Text = " rue d", MatchType = StringMatchType.Contains, Comment = "French"};
			yield return new StringMatch { Text = " sk cana", MatchType = StringMatchType.Contains, Comment = "Canada"};
			yield return new StringMatch { Text = " strasse ", MatchType = StringMatchType.Contains, Comment = "German"};
			yield return new StringMatch { Text = " usvi ", MatchType = StringMatchType.Contains, Comment = "Virgin Islands"};
			yield return new StringMatch { Text = " uk ", MatchType = StringMatchType.Contains, Comment = "UK"};
			yield return new StringMatch { Text = "-ken ", MatchType = StringMatchType.Contains, Comment = "Japan"};
			yield return new StringMatch { Text = "-shi ", MatchType = StringMatchType.Contains, Comment = "Japan"};

			yield return new StringMatch { Text = "county clare", MatchType = StringMatchType.EndsWith, Comment = "Ireland"};
			yield return new StringMatch { Text = "ippines", MatchType = StringMatchType.EndsWith, Comment = "Philippines"};
			yield return new StringMatch { Text = "viet nam", MatchType = StringMatchType.EndsWith, Comment = "Vietnam"};
			yield return new StringMatch { Text = "westmeath", MatchType = StringMatchType.EndsWith, Comment = "Ireland"};
			yield return new StringMatch { Text = " alb", MatchType = StringMatchType.EndsWith, Comment = "Alberta, Canada"};
			yield return new StringMatch { Text = " australia", MatchType = StringMatchType.EndsWith, Comment = "Australia"};
			yield return new StringMatch { Text = " bahrain", MatchType = StringMatchType.EndsWith, Comment = "Bahrain"};
			yield return new StringMatch { Text = " b.c", MatchType = StringMatchType.EndsWith, Comment = "Canada"};
			yield return new StringMatch { Text = " bc", MatchType = StringMatchType.EndsWith, Comment = "Canada"};
			yield return new StringMatch { Text = " cebu", MatchType = StringMatchType.EndsWith, Comment = "Philippines"};
			yield return new StringMatch { Text = " france", MatchType = StringMatchType.EndsWith, Comment = "France"};
			yield return new StringMatch { Text = " dorset", MatchType = StringMatchType.EndsWith, Comment = "UK"};
			yield return new StringMatch { Text = " echandens", MatchType = StringMatchType.EndsWith, Comment = "Switzerland"};
			yield return new StringMatch { Text = " england", MatchType = StringMatchType.EndsWith, Comment = "UK"};
			yield return new StringMatch { Text = " finland", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " guernsey", MatchType = StringMatchType.EndsWith, Comment = "UK"};
			yield return new StringMatch { Text = " ireland", MatchType = StringMatchType.EndsWith, Comment = "Ireland"};
			yield return new StringMatch { Text = " korea", MatchType = StringMatchType.EndsWith, Comment = "South Korea"};
			yield return new StringMatch { Text = " kuesnacht", MatchType = StringMatchType.EndsWith, Comment = "Switzerland"};
			yield return new StringMatch { Text = " lausanne", MatchType = StringMatchType.EndsWith, Comment = "Switzerland"};
			yield return new StringMatch { Text = " london", MatchType = StringMatchType.EndsWith, Comment = "UK"};
			yield return new StringMatch { Text = " madrid", MatchType = StringMatchType.EndsWith, Comment = "Spain"};
			yield return new StringMatch { Text = " mumbai", MatchType = StringMatchType.EndsWith, Comment = "India"};
			yield return new StringMatch { Text = " ns", MatchType = StringMatchType.EndsWith, Comment = "Nova Scotia, Canada"};
			yield return new StringMatch { Text = " ontaril", MatchType = StringMatchType.EndsWith, Comment = "Ontario, Canada"};
			yield return new StringMatch { Text = " pq", MatchType = StringMatchType.EndsWith, Comment = "Quebec, Canada"};
			yield return new StringMatch { Text = " qc", MatchType = StringMatchType.EndsWith, Comment = "Quebec, Canada"};
			yield return new StringMatch { Text = " slough", MatchType = StringMatchType.EndsWith, Comment = "UK"};
			yield return new StringMatch { Text = " sk", MatchType = StringMatchType.EndsWith, Comment = "Canada"};
			yield return new StringMatch { Text = " uk", MatchType = StringMatchType.EndsWith, Comment = "UK"};
			yield return new StringMatch { Text = " wycombe", MatchType = StringMatchType.EndsWith, Comment = "UK"};
			yield return new StringMatch { Text = " zumikon", MatchType = StringMatchType.EndsWith, Comment = "Switzerland"};
			yield return new StringMatch { Text = ",sk", MatchType = StringMatchType.EndsWith, Comment = "Canada"};
			yield return new StringMatch { Text = "-ku", MatchType = StringMatchType.EndsWith, Comment = "Canada"};

			yield return new StringMatch { Text = "avenue de", MatchType = StringMatchType.StartsWith, Comment = "French"};
			yield return new StringMatch { Text = "avenida ", MatchType = StringMatchType.StartsWith, Comment = "Spanish"};
			yield return new StringMatch { Text = "bc, ", MatchType = StringMatchType.StartsWith, Comment = "Canada"};
			yield return new StringMatch { Text = "bermuda ", MatchType = StringMatchType.StartsWith, Comment = "Bermuda"};
			yield return new StringMatch { Text = "BIRKDALE MERSEYS", MatchType = StringMatchType.StartsWith, Comment = "UK"};
			yield return new StringMatch { Text = "brechlin ", MatchType = StringMatchType.StartsWith, Comment = "Ontario"};
			yield return new StringMatch { Text = "calle ", MatchType = StringMatchType.StartsWith, Comment = "Spanish"};
			yield return new StringMatch { Text = "chestermere ab", MatchType = StringMatchType.StartsWith, Comment = "Canada"};
			yield return new StringMatch { Text = "FARIDABAD", MatchType = StringMatchType.StartsWith, Comment = "India"};
			yield return new StringMatch { Text = "flat  ", MatchType = StringMatchType.StartsWith, Comment = "UK"};
			yield return new StringMatch { Text = "HIGASHINADA-KU", MatchType = StringMatchType.StartsWith, Comment = "Japan"};
			yield return new StringMatch { Text = "HOVEDGADEN ", MatchType = StringMatchType.StartsWith, Comment = "Denmark"};
			yield return new StringMatch { Text = "kitchener ", MatchType = StringMatchType.StartsWith, Comment = "Ontario"};
			yield return new StringMatch { Text = "locse ", MatchType = StringMatchType.StartsWith, Comment = "Hungary"};
			yield return new StringMatch { Text = "medellin  ", MatchType = StringMatchType.StartsWith, Comment = "Colombia"};
			yield return new StringMatch { Text = "mississauga ", MatchType = StringMatchType.StartsWith, Comment = "Ontario"};
			yield return new StringMatch { Text = "netherlands ", MatchType = StringMatchType.StartsWith, Comment = "Netherlands"};
			yield return new StringMatch { Text = "ru d", MatchType = StringMatchType.StartsWith, Comment = "French"};
			yield return new StringMatch { Text = "rua ", MatchType = StringMatchType.StartsWith, Comment = "Portuguese"};
			yield return new StringMatch { Text = "rue d", MatchType = StringMatchType.StartsWith, Comment = "French"};
			yield return new StringMatch { Text = "uk  ", MatchType = StringMatchType.StartsWith, Comment = "UK"};
			yield return new StringMatch { Text = "via ", MatchType = StringMatchType.StartsWith, Comment = "Italian"};
			yield return new StringMatch { Text = "weiherweg ", MatchType = StringMatchType.StartsWith, Comment = "Germany"};
			yield return new StringMatch { Text = "zambales ", MatchType = StringMatchType.StartsWith, Comment = "Philippines"};

			yield return new StringMatch { Text = "ab", MatchType = StringMatchType.Is, Comment = "Alberta, Canada"};
			yield return new StringMatch { Text = "calgary", MatchType = StringMatchType.Is, Comment = "Alberta, Canada"};
			yield return new StringMatch { Text = "channel islands", MatchType = StringMatchType.Is, Comment = "UK"};
			yield return new StringMatch { Text = "central america", MatchType = StringMatchType.Is, Comment = "Central America"};
			yield return new StringMatch { Text = "EL PUERTO DE SANTA MARIA", MatchType = StringMatchType.Is, Comment = "Spain"};
			yield return new StringMatch { Text = "england", MatchType = StringMatchType.Is, Comment = "UK"};
			yield return new StringMatch { Text = "GIBRALTAR", MatchType = StringMatchType.Is, Comment = "Gibraltar"};
			yield return new StringMatch { Text = "hongkong", MatchType = StringMatchType.Is, Comment = "China"};
			yield return new StringMatch { Text = "hong kong", MatchType = StringMatchType.Is, Comment = "China"};
			yield return new StringMatch { Text = "herefordshire", MatchType = StringMatchType.Is, Comment = "UK"};
			yield return new StringMatch { Text = "ir", MatchType = StringMatchType.Is, Comment = "Ireland"};
			yield return new StringMatch { Text = "kamloops", MatchType = StringMatchType.Is, Comment = "BC Canada"};
			yield return new StringMatch { Text = "kanhangad", MatchType = StringMatchType.Is, Comment = "India"};
			yield return new StringMatch { Text = "korea", MatchType = StringMatchType.Is, Comment = "Korea"};
			yield return new StringMatch { Text = "mexico", MatchType = StringMatchType.Is, Comment = "Mexico"};
			yield return new StringMatch { Text = "mexico df", MatchType = StringMatchType.Is, Comment = "Mexico"};
			yield return new StringMatch { Text = "morin-heights", MatchType = StringMatchType.Is, Comment = "Canada"};
			yield return new StringMatch { Text = "montreal", MatchType = StringMatchType.Is, Comment = "Quebec, Canada"};
			yield return new StringMatch { Text = "mx", MatchType = StringMatchType.Is, Comment = "Mexico"};
			yield return new StringMatch { Text = "oshawa", MatchType = StringMatchType.Is, Comment = "Mexico"};
			yield return new StringMatch { Text = "palma de mallorca", MatchType = StringMatchType.Is, Comment = "Spain"};
			yield return new StringMatch { Text = "RIO DE JANEIRO", MatchType = StringMatchType.Is, Comment = "Brazil"};
			yield return new StringMatch { Text = "riyadh", MatchType = StringMatchType.Is, Comment = "Saudi Arabia"};
			yield return new StringMatch { Text = "selangor", MatchType = StringMatchType.Is, Comment = "Malaysia"};
			yield return new StringMatch { Text = "sweden", MatchType = StringMatchType.Is};
			yield return new StringMatch { Text = "switzerland", MatchType = StringMatchType.Is};
			yield return new StringMatch { Text = "uk", MatchType = StringMatchType.Is, Comment = "UK"};
			yield return new StringMatch { Text = "winnepeg", MatchType = StringMatchType.Is, Comment = "Canada"};

//			yield return new StringMatch { Text = @"^[A-Z ]\s+\d+$", MatchType = StringMatchType.RegularExpression, Comment = "STREET then NUMBER"};
			yield return new StringMatch { Text = @"[A-Z]{1,2}\d[A-Z\d]? ?\d[A-Z]{2}$", MatchType = StringMatchType.RegularExpression, Comment = "UK postal code"}; // https://stackoverflow.com/a/51885364/102536
			yield return new StringMatch { Text = "[ABCEGHJ-NPRSTVXY][0-9][ABCEGHJ-NPRSTV-Z]( |-)?[0-9][ABCEGHJ-NPRSTV-Z][0-9]", MatchType = StringMatchType.RegularExpression, Comment = "Canadian postal code"}; // https://stackoverflow.com/a/43903635/102536

			foreach (var country in Country.GetAll().Where(x => x != Country.UnitedStates && x != Country.Unknown))
			{
				yield return new StringMatch { Text = country.Description, MatchType = StringMatchType.EndsWith, Comment = country.Description};
			}
			foreach (var state in State.GetAll().Where(x => x.Country != Country.UnitedStates && x != State.Unknown))
			{
				yield return new StringMatch { Text = state.Description, MatchType = StringMatchType.Contains, Comment = state.Description};
			}
		}

		private static IEnumerable<StringMatch> GetAddressStreetMatches()
		{
			yield return new StringMatch { Text = "apartment ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "apt ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "apt.", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "bldg ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "box ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "chalet ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "drawer ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "highway ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "ih ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "lot ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "mail stop ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "millegan r", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "ofc ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "one ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "p o ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "p o. ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "p.o ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "p.o. ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "p. o. ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "po ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "po. ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "pobox", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "psc ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "rm ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "route ", MatchType = StringMatchType.StartsWith};
			yield return new StringMatch { Text = "rr ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "rt ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "six ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "spc ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "ste ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "suite ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "ste. ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "trailer ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "trlr ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "two ", MatchType = StringMatchType.StartsWith };
			yield return new StringMatch { Text = "unit ", MatchType = StringMatchType.StartsWith };

			yield return new StringMatch { Text = " apt ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " ave ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " ct ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " highway ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " hwy ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " parkway", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " park ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " pl ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " pmb ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " road ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " suite ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " trl ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = " ste ", MatchType = StringMatchType.Contains };
			yield return new StringMatch { Text = "avenue", MatchType = StringMatchType.Contains };

			yield return new StringMatch { Text = " alley", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " av", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " ave", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " bldg", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " blvd", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " cir", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " county courthouse", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " ct", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " dr", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " drive", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " expressway", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " floor", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " ln", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " loop", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " mhp", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " park", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " pass", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " pkwy", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " pl", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " rd", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " road", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " st", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " street", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " terrace", MatchType = StringMatchType.EndsWith };
			yield return new StringMatch { Text = " way", MatchType = StringMatchType.EndsWith };

			yield return new StringMatch { Text = "a", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "b", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "c", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "d", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "e", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "f", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "g", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "h", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "i", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "j", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "k", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "l", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "m", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "n", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "o", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "p", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "post office", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "q", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "r", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "s", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "t", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "u", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "v", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "w", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "x", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "y", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "z", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "1", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "2", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "3", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "4", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "5", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "6", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "7", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "8", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "9", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "blvd", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "drive", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "dr", MatchType = StringMatchType.Is };			
			yield return new StringMatch { Text = "expressway", MatchType = StringMatchType.Is };			
			yield return new StringMatch { Text = "general delivery", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "st", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "rd", MatchType = StringMatchType.Is };
			yield return new StringMatch { Text = "road", MatchType = StringMatchType.Is };

			yield return new StringMatch { Text = "[a-z] cv$", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"^[A-Z ]+\s+\d+$", MatchType = StringMatchType.RegularExpression, Comment = "foreign: STREET then NUMBER"};
			yield return new StringMatch { Text = @"^(\d+(\w)?|one|two|three|four|five|six)(-)?(\s+(n|s|e|w|\d+(st|nd|rd|th)))?(\s+|-)\w", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"^sh\d+\s", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"^\d(-|\s+)?\w", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"^#\d+ [a-z]", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"^fl(r)?\s+\d+$", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"[a-z]\d+$", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"[a-z]\s+#\d+$", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"\d{2,5}(-|\s+)?[a-z]", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"^#\d{1,5}$", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"^#\s*\w+$", MatchType = StringMatchType.RegularExpression };
			yield return new StringMatch { Text = @"(apt|box|cmr|cr|fm|no|pmb|room|sl|space|ste|suite)\s*#?\s*\d", MatchType = StringMatchType.RegularExpression };
		}

		private static IEnumerable<StringMatch> GetUndeliverableStringMatches()
		{
			var undeliverableEqualsVariants = new[]{
				"(UNKNOWN 2015)",
				"(UNKNOWN 2016)",
				"*RET",
				"**RET",
				"***RET",
				"*RET MAIL-UNKNOWN",
				"addr unknown",
				"current addr unknown",
				"LAST ADDRESS - RETURNED TO SENDER",
				"PER RETURN MAIL 5/29/98",
				"STATEMENT RETURNED",
				"UNKN0WN 2011",
				"UNKNOWN (2017)",
				"UNKNOWN 2-1-96",
				"UNKNOWN 2-1-96,",
				"UNKNOWN 2010--2011",
				"UNKNOWN 2015-207",
				"UNKNOWN 98-2012",
				"UNKNOWN ADDR 2-2-2018",
				"UNKNOWN ADDR",
				"UNKNOWN OWNER 2011-2012",
				"UNKNOWN OWNER 2012",
				"UNKNOWN OWNER 2013",
				"unknown owner address",
				"unknown owner",
				"UNKNOWN T/NR 12/92",
				"unkown address",
				"VACANT",
			}.OrderByDescending(x=>x.Length).ToArray();
			foreach (var variant in undeliverableEqualsVariants)
			{
				yield return new StringMatch{Text = variant, MatchType = StringMatchType.Is};
			}
			var undeliverableEqualsVariantsToRemove = new[]{
				"NO ADDRESS",
				"not @ this adrs",
				"not there",
				"RET D MAIL", // causes bad data in L092S2
				"unknown address",
				"(UNKNOWN)",
				"unknown7",
				"unkowm",
			}.OrderByDescending(x=>x.Length).ToArray();
			foreach (var variant in undeliverableEqualsVariantsToRemove)
			{
				yield return new StringMatch{Text = variant, MatchType = StringMatchType.Is, RemoveIt = true};
			}
			var undeliverableContains = new[]{
				"ADD UNK",
				"ATTEMPTED",
				"BAD ADD",
				"DELIVERABLE",
				"MAIL RET",
				"RET`D MAIL",
				"RET'D",
				"retn'd",
				"RETD MAIL",
				"returned",
				"RT'D MAIL",
				"RTN'D MAIL",
				"unk per",
			}.OrderByDescending(x=>x.Length).ToArray();
			foreach (var variant in undeliverableContains)
			{
				yield return new StringMatch{Text = variant, MatchType = StringMatchType.Contains};
			}

			foreach (var variant in new[]
			{
				@"RET \d{1,2}(/\d{2,4}){0,2}?$",
				@"^RETD?[ -]\d{1,2}[-/]\d{2,4}$",
				@"ADDR UNK \d{1,2}/\d{2}",
				@"ADDR UNK \d{2}-\d{2}-\d{2}",
				@"ADDR UNKN \d{1,2}/\d{2}",
				@"RET[ '`]D?( MAIL)? \d{1,2}/\d{2,4}",
				@"RTN?D \d{1,2}/\d{2}",
				@"U[KNOW]+N \d{4}",
				@"U[KNOW]+N \d{4}[ -]\d{4}",
				@"U[KNOW]+N \d{1,2}[/-]\d{2}",
				@"^MR[ -]?\d{4}$",
				@"^\d{4}[ -]MR$",
				@"^MR[ -]?\d{4}\s+\(",
				@"^\d{4}[ -]?MR\s+\(",
				@"^\d{4}[ -]MR$",
			})
			{
				yield return new StringMatch{Text = variant, MatchType = StringMatchType.RegularExpression};
			}

			foreach (var variant in new[]
			{
				"**undel**",
				"unk",
				"*undel*",
				"\"undel\"",
				"undeliverable",
			})
			{
				yield return new StringMatch{Text = variant, MatchType = StringMatchType.Is, RemoveIt=true};
			}

			foreach (var variant in new[]
			{
				"**undel**",
				"*undel*",
				"\"undel\"",
			})
			{
				yield return new StringMatch{Text = variant, MatchType = StringMatchType.Contains, RemoveIt=true};
			}

			foreach (var variant in new[]
			{
				"^U[KNOW]{3,}$",
				@"\*+lka\*+",
				"^["+Regex.Escape("x0 :.,*;O<>-")+"]+$", 
			})
			{
				yield return new StringMatch{Text = variant, MatchType = StringMatchType.RegularExpression, RemoveIt=true};
			}
		}
		public bool CanBeReRun => false;
	}
}