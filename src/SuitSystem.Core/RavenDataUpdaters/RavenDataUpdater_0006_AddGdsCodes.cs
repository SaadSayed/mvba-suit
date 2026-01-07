using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0006_AddGdsCodes : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0006_AddGdsCodes(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		public void Update()
		{
			Console.WriteLine(GetType().Name+" starts...");

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				foreach (var jurisdictionKey in new[]
				{
					"L047", "L072", "L092S1", "L092S2"
				})
				{
					var subjurisdictionCodes = GetSubjurisdictionCodes(jurisdictionKey).ToList();
					var commentCodes = GetCommentCodes(jurisdictionKey).ToList();
					var holdCodes = GetHoldCodes(jurisdictionKey).ToList();
					var propertyTypeCodes = GetPropertyTypeCodes(jurisdictionKey).ToList();
					var bankruptcyMappingCodes = GetBankruptcyCodes(jurisdictionKey).ToList();
					var causeMappingCodes = GetCauseCodes(jurisdictionKey).ToList();
					var paidIndicatorCodes = GetPaidIndicatorCodes(jurisdictionKey).ToList();
					var cancelIndicatorCodes = GetCancelIndicatorCodes().ToList();
					var map = new JurisdictionDataloadMappingCodes
					{
						JurisdictionKey = jurisdictionKey,
						SubjurisdictionMappingCodes = subjurisdictionCodes,
						CommentMappingCodes = commentCodes,
						HoldMappingCodes = holdCodes,
						PropertyTypeMappingCodes = propertyTypeCodes,
						BankruptcyMappingCodes = bankruptcyMappingCodes,
						PaidIndicatorCodes = paidIndicatorCodes,
						CancelIndicatorCodes = cancelIndicatorCodes,
						CauseMappingCodes = causeMappingCodes,
						CommentCodePreCheckReplaceRegex = "[~]",
						HoldCodePrePreCheckReplaceRegex = "[^A-Za-z0-9]",
					};

					session.Store(map);

				}
				session.SaveChanges("initialize gds codes");
			}

			Console.WriteLine("ends...");
		}

		private static IEnumerable<DataloadMappingCode> GetSubjurisdictionCodes(string jurisdictionKey)
		{
			/*
select '				new DataloadMappingCode{JurisdictionKey = "'+client+'", TheirCode = "'+input_value+'", OurCode = '
+(case when output_value = 'null' then 'null, Ignore=true' else +'"'+output_value+'"' end)
+(case when comment is null then '' else +', Comment = "'+REPLACE(comment,'"', '\"')+'"' end)
+'},'
from lookup_tables
where client in ('L047', 'L072', 'L092S1', 'L092S2') and
lookup_table = 'subJur' and input_value <> 'default'
order by client, input_value
			*/
			var codes = new[]
			{
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "CCO", OurCode = "101"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "CCOS", OurCode = "INV"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "CDE", OurCode = "102", Comment = "City of DeLeon"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "CDES", OurCode = "INV"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "CGU", OurCode = "103"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "ECO", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "EDE", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "EGU", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "ESI", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "FMB", OurCode = "RD"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "GCM", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "HCC", OurCode = "CCH"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "HCO", OurCode = "HD"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "HDE", OurCode = "201"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "HDESI", OurCode = "INV"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "SCO", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "SDE", OurCode = "902", Comment = "DeLeon ISD"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "SDES", OurCode = "INV"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "SGU", OurCode = "903"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "SSI", OurCode = "905"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "SXX", OurCode = "ISD"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "TEX", OurCode = "SOT"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "WTD", OurCode = "WD3"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "CDU", OurCode = "101"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "CSV", OurCode = null, Ignore=true, Comment = "City Stephenville"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "EBD", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "EDU", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "EHU", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "ELV", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "EMM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "ESV", OurCode = null, Ignore=true, Comment = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "ETW", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "GER", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MTD", OurCode = "WD3"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "RER", OurCode = "SPC"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SBD", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SDU", OurCode = "902"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SGO", OurCode = "SGO", Comment = "Gordon ISD"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SHU", OurCode = null, Ignore=true, Comment = "908"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SLV", OurCode = null, Ignore=true, Comment = "Lingleville"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SMM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SSA", OurCode = "SSA", Comment = "Santo ISD"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SSV", OurCode = null, Ignore=true, Comment = "Stephenville ISD"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "STW", OurCode = "050"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "TEX", OurCode = "SOT"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "W01", OurCode = "WD1"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "104", OurCode = "104"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "107", OurCode = "107"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "901", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "999", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "904", OurCode = "904"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "999", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "R904", OurCode = "904", Comment = "Rollback acct in subj 904"},
			};
			foreach (var code in codes.Where(x => x.JurisdictionKey == jurisdictionKey))
			{
				yield return code;
			}
		}
		private static IEnumerable<DataloadMappingCode> GetCommentCodes(string jurisdictionKey)
		{
			var codes = new[]
			{
				new DataloadMappingCode { JurisdictionKey = "L072", TheirCode = "5", OurCode = "ROLLBACK"},
				new DataloadMappingCode { JurisdictionKey = "L072", TheirCode = "9", OurCode = "ROLLBACK"},
				new DataloadMappingCode { JurisdictionKey = "L072", TheirCode = "1", OurCode = "ROLLBACK"},
				new DataloadMappingCode { JurisdictionKey = "L072", TheirCode = "10", OurCode = "ROLLBACK"},
				new DataloadMappingCode { JurisdictionKey = "L072", TheirCode = "<J", OurCode = "SUPPLEMENT"},
				new DataloadMappingCode { JurisdictionKey = "L072", TheirCode = "&", OurCode = "SUPPLEMENT"},
				new DataloadMappingCode { JurisdictionKey = "L072", TheirCode = "^", OurCode = "SUPPLEMENT"},
				new DataloadMappingCode { JurisdictionKey = "L072", TheirCode = "`", OurCode = "SUPPLEMENT"},
				new DataloadMappingCode { JurisdictionKey = "L072", TheirCode = "R", OurCode = "ROLLBACK", MatchType = StringMatchType.Contains},
			};
			foreach (var code in codes.Where(x => x.JurisdictionKey == jurisdictionKey))
			{
				yield return code;
			}
		}
		private static IEnumerable<DataloadMappingCode> GetHoldCodes(string jurisdictionKey)
		{
			/*
select '				new DataloadMappingCode{JurisdictionKey = "'+client+'", TheirCode = "'+input_value+'", OurCode = '
+(case when output_value = 'null' then 'null, Ignore=true' else +'"'+output_value+'"' end)
+(case when comment is null then '' else +', Comment = "'+REPLACE(comment,'"', '\"')+'"' end)
+'},'
from lookup_tables
where client in ('L047', 'L072', 'L092S1', 'L092S2') and
lookup_table = 'holdInd' and input_value <> 'default'
order by client, input_value
			 */
			var codes = new[]
			{
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "8", OurCode = null, Ignore=true, Comment = "8 was a temp progamming code/disregard"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "8D", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "8DN", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "8N", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "8Q", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "8QN", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "9", OurCode = null, Ignore=true, Comment = "This is a VIT/Heavy Equipment flag"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "B", OurCode = null, Ignore=true, Comment = "checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "BG", OurCode = null, Ignore=true, Comment = "checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "BN", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "D", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "D8", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "D8N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "DN", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "DNQ", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "DQ", OurCode = "O", Comment = "1/4 pay checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "DQN", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "J", OurCode = null, Ignore=true, Comment = "checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "JD", OurCode = "O", Comment = "judgment with deferral?"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "JDN", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "JN", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "JNQ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "JQ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "JSD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "JU", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "N", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "ND", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "NQ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "PQ", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "PQN", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "Q", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "Q7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "Q8", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "QD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "QDN", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "QN", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "QR", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "R", OurCode = null, Ignore=true, Comment = "disaster relief"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "RM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "S", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "S8", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "SD", OurCode = "O", Comment = "suit with deferral?"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "SDN", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "SDQ", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "SF", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "SFN", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "SN", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "SQ", OurCode = null, Ignore=true, Comment = "checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "SQD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "T", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "'", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "!", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "!S", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "#", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "#J", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "#M", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "#S", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "$", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "$J", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "$M", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "$P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "$S", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "%", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "%M", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "%S", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "&", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "&SM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "(P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "*S", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "/", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "?", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "?M", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "@", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "@J", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "@JM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "@M", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "@OA", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "@S", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "@SM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "^", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "`", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "`B", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "~", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "~JM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "~M", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "~MP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "+", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "+S", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "<", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "<B", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "<J", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "<p", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "<S", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "0", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "0~", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "0J", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "0JM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "0M", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "0S", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "1", OurCode = "Y", Comment = "rollback"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "10", OurCode = "Y", Comment = "rollback"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "15", OurCode = "Y", Comment = "rollback"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "1RB", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "2", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "4", OurCode = "Y", Comment = "Rollback"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "5", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "6", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "7M", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "8", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "9", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "ADD", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "ADJ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "B", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BA", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BA6", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BA7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BA9", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BJ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BK", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BKJ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BKM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BKN", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BKP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BMH", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BN", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BNK", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BNM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BO", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BS", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BSP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "BT", OurCode = null, Ignore=true, Comment = "bk checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "CHG", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "D", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "DE", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "DEL", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "DM", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "DP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "DQ", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "J", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "J&S", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "J0A", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "J7", OurCode = "R", Comment = "judgment = null; 7 = residential homestead"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JB", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JBK", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JD", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JDG", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JJ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JJM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JJP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JMH", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JMP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JMS", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JOA", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JOD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JPM", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JPO", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JS", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JT", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "M", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "'M", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "M7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MB", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MBP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MD", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MH", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MHC", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MHL", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MHP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MJ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MJP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MJS", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MOD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MQ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MS", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MSP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MST", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MT", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "O", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "OA", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "OAB", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "OAD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "OADM", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "OADQ", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "OAM", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "OAMD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "OAS", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "OASD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "OD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "ODM", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "ODP", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "ODQ", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "OP", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "p", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "PB", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "PD", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "PJ", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "PJM", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "PM", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "PMH", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "PMJ", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "PO", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "PS", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "Q", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QB", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QD", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QJ", OurCode = null, Ignore=true, Comment = "1/4 and judgment checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QJOD", OurCode = "O", Comment = "1/4 pay portion checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QMD", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QO", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QOA", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QOAD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QOD", OurCode = "O", Comment = "1/4 pay portion checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QODM", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QOS", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QP", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QPM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QS", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QSD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QSOD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QSP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "QT", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "R", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "R0", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "R1", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "R2", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "R4", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "R5", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "R6", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "R9", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "RB", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "RB0", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "RB5", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "RB6", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "RB7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "RB8", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "S", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "S_M", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "S7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "S9", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SB", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SBK", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SBO", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SD", OurCode = "O", Comment = "suit/deferral"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SF", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SJ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SJM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SJP", OurCode = "P", Comment = "Suit/Judgment/Payout"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SMB", OurCode = null, Ignore=true, Comment = "suit and bankruptcy checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SMH", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SMP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SMS", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SOA", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SOAD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SOD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SPM", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SPO", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SPOD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SQ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SQ7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SQP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SS", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "ST", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "STM", OurCode = null, Ignore=true, Comment = "suit checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "STMS", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "STP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SUP", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SW", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SZ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "T", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "TB", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "TM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "TP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "TS", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "Z", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "7D", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "7DN", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "7DNM", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "7N", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "7NM", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "7QP", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "7QPN", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "7S", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "7SD", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "7SN", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "A", OurCode = null, Ignore=true, Comment = "Disregard per TAC 7/2017"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "B", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "BK", OurCode = null, Ignore=true, Comment = "Bankruptcy checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "BKM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "BKN", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "BKQ", OurCode = null, Ignore=true, Comment = "Bankruptcy & Quarter Pay checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "BKQP", OurCode = null, Ignore=true, Comment = "Bankruptcy and Qtr pay checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "BKQPN", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "BKS", OurCode = null, Ignore=true, Comment = "bankruptcy & suit checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "BS", OurCode = null, Ignore=true, Comment = "bankruptcy with suit"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "D", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "DF", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "DFQ", OurCode = "O", Comment = "(unknown F)"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "DFQP", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "DM", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "DN", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "DNM", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "DQ", OurCode = "O", Comment = "Quarter pay checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "DQP", OurCode = "O", Comment = "Deferral -"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "DQPN", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "DS", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "DU", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "DZ", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "DZN", OurCode = "O", Comment = "deferral/new homestead"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "DZQ", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "DZQN", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "M", OurCode = null, Ignore=true, Comment = "per TAC,ignore, internal supplemental work"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "MM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "N", OurCode = null, Ignore=true, Comment = "new homstead/will go away after elections per Trecia"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "N7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "NM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "NQ", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "NQP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "NS", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "O", OurCode = null, Ignore=true, Comment = "This indicates qtr pay"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "OD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "OD7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "ODN", OurCode = "O", Comment = "quarter pay/deferral/new homestead"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "OM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "OQ", OurCode = "O", Comment = "Quarter pay checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "OU", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "OUN", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "OZ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "PO", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "Q", OurCode = null, Ignore=true, Comment = "Quarter pay"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QB", OurCode = null, Ignore=true, Comment = "qtr pay and bk checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QD", OurCode = "O", Comment = "quartr pay checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QDF", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QDN", OurCode = "O", Comment = "quarter pay/deferral/new homstead"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QDP", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QN", OurCode = null, Ignore=true, Comment = "quarter pay/new homestead"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QP", OurCode = "P", Comment = "quarter pay checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QP7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QP7N", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QPD", OurCode = "O", Comment = "Quarter pay checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QPDN", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QPDNM", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QPM", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QPN", OurCode = null, Ignore=true, Comment = "quarter/payout/new homestead"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QPNM", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QPR", OurCode = null, Ignore=true, Comment = "quarter pay checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QPS", OurCode = "P", Comment = "quarter pay checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "QSD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "s", OurCode = null, Ignore=true, Comment = "Suit flag"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "S", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "S7", OurCode = "R", Comment = "suit checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "S7B", OurCode = "R", Comment = "Suit/BK checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "S7D", OurCode = "R", Comment = "also Over 65 (D)"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "S7DF", OurCode = "O", Comment = "Suit/Deferral/Res HS PO"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "S7DFN", OurCode = "O", Comment = "Suit/Deferral, Res HS/new homestead"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "S7DN", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "S7M", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "S7N", OurCode = "R", Comment = "suit/res HS/new homestead"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "S7NM", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SB", OurCode = null, Ignore=true, Comment = "Suit & Bankruptcy checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SBK", OurCode = null, Ignore=true, Comment = "Suit & Bankruptcy checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SD", OurCode = "O", Comment = "Suit with deferral"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SDF", OurCode = "O", Comment = "Suit/Deferral"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SDF7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SDFN", OurCode = "O", Comment = "suit/deferral(DF)/new homestead"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SDFNM", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SDN", OurCode = "O", Comment = "suit/deferral/new homestead"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SDNM", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SMM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SN", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SN", OurCode = null, Ignore=true, Comment = "suit/new homestead"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SN7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SNM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SP", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SQP", OurCode = "P", Comment = "Suit and Quarter pay checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SQPD", OurCode = "O", Comment = "Suit and quarter pay checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "SZ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "U", OurCode = null, Ignore=true, Comment = "disregard per TAC"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "UN", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "Z", OurCode = null, Ignore=true, Comment = "per TAC, ignore, internal supplemental work"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "Z7", OurCode = "R", Comment = "Z ignore, 7 residential homestead payout"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "ZN", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "ZU", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "ZUN", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "7M", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "7Q", OurCode = "R", Comment = "residential homestead"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "7S", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "7SD", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "7Y", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "7YM", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "B", OurCode = null, Ignore=true, Comment = "Note:  each letter indicates a different status"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "BD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "BM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "BQ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "BY", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "D", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "DB", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "DBQ", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "DM", OurCode = "O", Comment = "D-deferral, M-ignore"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "DO", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "DQ", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "DQY", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "DS", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "DY", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "G", OurCode = "A", Comment = "G does indicate Appraisal District litigation."},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "GM", OurCode = "A", Comment = "G indicates Appr Lit, M address change"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "J", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "JM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "JS", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "JSM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "JX", OurCode = null, Ignore=true, Comment = "X = upcoming tax sale, TAC temp flag"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "JX7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "M", OurCode = null, Ignore=true, Comment = "Indicates an address change."},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "MM", OurCode = null, Ignore=true, Comment = "ignore - address changes"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "MS", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "O", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "OM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "OS", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "Q", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "Q7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "QD", OurCode = "O", Comment = "deferral, quarter"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "QDB", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "QM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "QS", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "QY", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "QYM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "S", OurCode = null, Ignore=true, Comment = "Indicates suit"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "S7", OurCode = "R", Comment = "S indicates suit, 7 indicates homestead payout"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "S7Y", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "SB", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "SBM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "SBY", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "SD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "SDQ", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "SDY", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "SJ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "SM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "SN", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "SO", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "SQ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "SQ7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "SY", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "SY7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "SYD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "X", OurCode = null, Ignore=true, Comment = "upcoming tax sale"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "XJ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "XS", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "XSM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "Y", OurCode = null, Ignore=true, Comment = "tax office flag to identify homestead for special notice, ignore"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "Y7", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "YB", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "YD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "YDQ", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "YM", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "YQ", OurCode = null, Ignore=true},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "YS", OurCode = null, Ignore=true},
			};
			foreach (var code in codes.Where(x => x.JurisdictionKey == jurisdictionKey))
			{
				yield return code;
			}

		}
		private static IEnumerable<DataloadMappingCode> GetPropertyTypeCodes(string jurisdictionKey)
		{
			/*
select '				new DataloadMappingCode{JurisdictionKey = "'+client+'", TheirCode = "'+input_value+'", OurCode = '
+(case when output_value = 'null' then 'null, Ignore=true' else +'"'+output_value+'"' end)
+(case when comment is null then '' else +', Comment = "'+REPLACE(comment,'"', '\"')+'"' end)
+'},'
from lookup_tables
where client in ('L047', 'L072', 'L092S1', 'L092S2') and
lookup_table = 'taxType' and input_value <> 'default'
order by client, input_value
			 */
			var codes = new[]
			{
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "M", OurCode = "P", Comment = "mobile homes"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L047", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "G", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "M", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "0", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "B", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "M", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L092S1", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "0", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "B", OurCode = "M"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "M", OurCode = "M"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L092S2", TheirCode = "R", OurCode = "R"},
			};
			foreach (var code in codes.Where(x => x.JurisdictionKey == jurisdictionKey))
			{
				yield return code;
			}
		}
		private static IEnumerable<DataloadMappingCode> GetBankruptcyCodes(string jurisdictionKey)
		{
			yield return new DataloadMappingCode{JurisdictionKey = jurisdictionKey, TheirCode = "B", OurCode = "BANKRUPTCY", MatchType = StringMatchType.Contains};
		}
		private static IEnumerable<DataloadMappingCode> GetCauseCodes(string jurisdictionKey)
		{
			yield return new DataloadMappingCode{JurisdictionKey = jurisdictionKey, TheirCode = "JPO", OurCode = ""};
			yield return new DataloadMappingCode{JurisdictionKey = jurisdictionKey, TheirCode = "J&S", OurCode = ""};
			yield return new DataloadMappingCode{JurisdictionKey = jurisdictionKey, TheirCode = "SUP", OurCode = ""};
			yield return new DataloadMappingCode{JurisdictionKey = jurisdictionKey, TheirCode = "0M", OurCode = "JUDGMENT"};
			yield return new DataloadMappingCode{JurisdictionKey = jurisdictionKey, TheirCode = "MP", OurCode = "JUDGMENT"};
			yield return new DataloadMappingCode{JurisdictionKey = jurisdictionKey, TheirCode = "S", OurCode = "SUIT FILED", MatchType = StringMatchType.Contains};
			yield return new DataloadMappingCode{JurisdictionKey = jurisdictionKey, TheirCode = "J", OurCode = "JUDGMENT", MatchType = StringMatchType.EndsWith};
			yield return new DataloadMappingCode{JurisdictionKey = jurisdictionKey, TheirCode = "JM", OurCode = "SUIT FILED"};
			yield return new DataloadMappingCode{JurisdictionKey = jurisdictionKey, TheirCode = "JP", OurCode = "SUIT FILED"};
			yield return new DataloadMappingCode{JurisdictionKey = jurisdictionKey, TheirCode = "J M", OurCode = "SUIT FILED"};
			yield return new DataloadMappingCode{JurisdictionKey = jurisdictionKey, TheirCode = "MS", OurCode = "SUIT FILED"};
			yield return new DataloadMappingCode{JurisdictionKey = jurisdictionKey, TheirCode = "JSM", OurCode = "SUIT FILED"};
			yield return new DataloadMappingCode{JurisdictionKey = jurisdictionKey, TheirCode = "JMS", OurCode = "SUIT FILED"};
			yield return new DataloadMappingCode{JurisdictionKey = jurisdictionKey, TheirCode = "MJS", OurCode = "SUIT FILED"};
			yield return new DataloadMappingCode{JurisdictionKey = jurisdictionKey, TheirCode = "s", OurCode = "SUIT FILED"};
			yield return new DataloadMappingCode{JurisdictionKey = jurisdictionKey, TheirCode = "SJP", OurCode = "SUIT FILED"};
			if (jurisdictionKey == "L072")
			{
				yield return new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "SJ", OurCode = "SUIT FILED"};
				yield return new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JS", OurCode = "SUIT FILED"};
				yield return new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JB", OurCode = "JUDGMENT"};
				yield return new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MJ`", OurCode = "JUDGMENT"};
				yield return new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "MJP", OurCode = "JUDGMENT"};
				yield return new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JOD", OurCode = "JUDGMENT"};
				yield return new DataloadMappingCode{JurisdictionKey = "L072", TheirCode = "JJM", OurCode = "JUDGMENT"};
			}
		}

		private static IEnumerable<DataloadMappingCode> GetPaidIndicatorCodes(string jurisdictionKey)
		{
			var codes = new[]
			{
				new DataloadMappingCode { JurisdictionKey = "L047", TheirCode = "Q", OurCode = "Q", MatchType = StringMatchType.Contains},
				new DataloadMappingCode { JurisdictionKey = "L072", TheirCode = "Q", OurCode = "Q", MatchType = StringMatchType.Contains},
				new DataloadMappingCode { JurisdictionKey = "L092S1", TheirCode = "Q", OurCode = "Q", MatchType = StringMatchType.Contains},
				new DataloadMappingCode { JurisdictionKey = "L092S2", TheirCode = "Q", OurCode = "Q", MatchType = StringMatchType.Contains},
				new DataloadMappingCode { JurisdictionKey = "L092S2", TheirCode = "O", OurCode = "Q", MatchType = StringMatchType.Contains},
			};
			foreach (var code in codes.Where(x => x.JurisdictionKey == jurisdictionKey))
			{
				yield return code;
			}

		}
		private static IEnumerable<DataloadMappingCode> GetCancelIndicatorCodes()
		{
			yield break;
		}
		public bool CanBeReRun => false;
	}
}