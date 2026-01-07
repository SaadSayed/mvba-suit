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
	public class RavenDataUpdater_0017_AddMagnaCodes : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0017_AddMagnaCodes(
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
					"L099"
				})
				{
					var subjurisdictionCodes = GetSubjurisdictionCodes(jurisdictionKey).ToList();
					var propertyTypeCodes = GetPropertyTypeCodes(jurisdictionKey).ToList();
					var paidIndicatorCodes = GetPaidIndicatorCodes(jurisdictionKey).ToList();
					var commentCodes = GetCommentCodes(jurisdictionKey).ToList();
					var holdCodes = GetHoldCodes().ToList();

					var map = new JurisdictionDataloadMappingCodes
					{
						JurisdictionKey = jurisdictionKey,
						SubjurisdictionMappingCodes = subjurisdictionCodes,
						PropertyTypeMappingCodes = propertyTypeCodes,
						PaidIndicatorCodes = paidIndicatorCodes,
						CommentMappingCodes = commentCodes,
						HoldMappingCodes = holdCodes
					};

					session.Store(map);

				}
				
				session.SaveChanges("initialize magna codes");
			}

			Console.WriteLine("ends...");
		}

		private static IEnumerable<DataloadMappingCode> GetCommentCodes(string jurisdictionKey)
		{
			// manually added from diffs
			var list = new[]
			{
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "U", OurCode = "UNCOLLECTABLE"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "H", OurCode = "MOBILE HOME/STATE LIEN"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "b", OurCode = "BID IN TRUST"},
			}.ToList();

			foreach (var item in list.Where(x => x.JurisdictionKey == jurisdictionKey))
			{
				yield return item;
			}

		}

		private static IEnumerable<DataloadMappingCode> GetPaidIndicatorCodes(string jurisdictionKey)
		{
			var list = new[] 
			{
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "Q", OurCode = "Q"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "V", OurCode = "Q"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "v", OurCode = "Q"},
			}.ToList();
			return list.Where(x=>x.JurisdictionKey == jurisdictionKey).ToList();
		}

//		private static IEnumerable<DataloadMappingCode> GetPaidIndicatorCodes(string jurisdictionKey)
//		{
//		}

		private static IEnumerable<DataloadMappingCode> GetSubjurisdictionCodes(string jurisdictionCode)
		{
			return GetSubjurisdictionCodes().Where(x => x.JurisdictionKey == jurisdictionCode);
		}

		private static IEnumerable<DataloadMappingCode> GetSubjurisdictionCodes()
		{
/*
select '				new DataloadMappingCode{JurisdictionKey = "'+client+'", TheirCode = "'+input_value+'", OurCode = '
+(case when output_value = 'null' then 'null, Ignore=true' else +'"'+output_value+'"' end)
+(case when comment is null then '' else +', Comment = "'+REPLACE(comment,'"', '\"')+'"' end)
+'},'
from lookup_tables
where client in ('L099') and
lookup_table = 'subJur' and input_value <> 'default'
order by client, input_value
*/

			var list = new[] 
			{
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "01", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "02", OurCode = "SOT"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "03", OurCode = "FM"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "04", OurCode = "201"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "05", OurCode = "202"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "06", OurCode = "902"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "07", OurCode = "903"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "70", OurCode = "TCW"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "81", OurCode = "COP", Comment = "Hardeman County RCP"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "82", OurCode = "CHP", Comment = "Chillicothe HD RCP"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "83", OurCode = "HHP", Comment = "Hardeman Cty Memorial Dis RCP"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "84", OurCode = "WCP", Comment = "Tri-County GWCD RCP"},
			}.ToList();

			return list;
		}

		private static IEnumerable<DataloadMappingCode> GetPropertyTypeCodes(string jurisdictionCode)
		{
			/*
select '				new DataloadMappingCode{JurisdictionKey = "'+client+'", TheirCode = "'+input_value+'", OurCode = '
+(case when output_value = 'null' then 'null, Ignore=true' else +'"'+output_value+'"' end)
+(case when comment is null then '' else +', Comment = "'+REPLACE(comment,'"', '\"')+'"' end)
+'},'
from lookup_tables
where client in ('L099') and
lookup_table = 'taxType' and input_value <> 'default'
order by client, input_value
*/
			var list = new List<DataloadMappingCode>();

			list.AddRange(new []
			{
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "O", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "R", OurCode = "R"},
			});

			list.AddRange(new []
			{
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "M", OurCode = "O"},
			});

			foreach (var item in list.Where(x => x.JurisdictionKey == jurisdictionCode))
			{
				yield return item;
			}
		}

				private static IEnumerable<DataloadMappingCode> GetHoldCodes()
		{
/*
select '				new DataloadMappingCode{JurisdictionKey = "'+client+'", TheirCode = "'+input_value+'", OurCode = '
+(case when output_value = 'null' then 'null, Ignore=true' else +'"'+output_value+'"' end)
+(case when comment is null then '' else +', Comment = "'+REPLACE(comment,'"', '\"')+'"' end)
+'},'
from lookup_tables
where client in ('L099') and
lookup_table = 'holdInd' and input_value <> 'default'
order by client, input_value
*/
			return new[]
			{ 
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "0", OurCode = null, Ignore=true, Comment = "undefined"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "1", OurCode = null, Ignore=true, Comment = "Supplement 1 for current year"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "2", OurCode = null, Ignore=true, Comment = "supplement 2 for current year"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "3", OurCode = null, Ignore=true, Comment = "supplement 3 for current year"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "4", OurCode = null, Ignore=true, Comment = "supplement 4 for current year"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "5", OurCode = null, Ignore=true, Comment = "supplement 5 for current year"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "6", OurCode = null, Ignore=true, Comment = "supplement 6 for current year"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "7", OurCode = null, Ignore=true, Comment = "supplement 7 for current year"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "8", OurCode = null, Ignore=true, Comment = "suppement 8 for current year"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "9", OurCode = null, Ignore=true, Comment = "supplement 9 for current year"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "A", OurCode = null, Ignore=true, Comment = "Ag rollback"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "b", OurCode = null, Ignore=true, Comment = "bid in trust - shown in comment field"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "B", OurCode = null, Ignore=true, Comment = "bankruptcy - checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "C", OurCode = null, Ignore=true, Comment = "changes/supplements"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "D", OurCode = null, Ignore=true, Comment = "deleted accounts"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "d", OurCode = null, Ignore=true, Comment = "deceased owner"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "E", OurCode = null, Ignore=true, Comment = "error on account"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "e", OurCode = null, Ignore=true, Comment = "undefined"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "f", OurCode = null, Ignore=true, Comment = "undefined"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "F", OurCode = null, Ignore=true, Comment = "frozen account"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "G", OurCode = null, Ignore=true, Comment = "magna flag - no supplement processing on account"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "h", OurCode = "H", Comment = "hardship"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "H", OurCode = null, Ignore=true, Comment = "mobile home/state tax lien"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "i", OurCode = "R", Comment = "installment agreement - homestead"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "I", OurCode = "P", Comment = "installment payment - non homestead"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "J", OurCode = null, Ignore=true, Comment = "judgment granted - checked w/ suit"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "K", OurCode = null, Ignore=true, Comment = "invalid portability code or protest"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "l", OurCode = "A", Comment = "Appraisal District litigation"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "L", OurCode = null, Ignore=true, Comment = "Late Ag"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "m", OurCode = null, Ignore=true, Comment = "undefined"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "M", OurCode = null, Ignore=true, Comment = "value change through motion of court"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "N", OurCode = null, Ignore=true, Comment = "New account"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "o", OurCode = null, Ignore=true, Comment = "undefined"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "O", OurCode = null, Ignore=true, Comment = "ownership change"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "p", OurCode = null, Ignore=true, Comment = "private address (not printed public reports)"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "P", OurCode = null, Ignore=true, Comment = "percentage account"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "Q", OurCode = null, Ignore=true, Comment = "legal or acreage change"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "q", OurCode = null, Ignore=true, Comment = "undefined"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "r", OurCode = null, Ignore=true, Comment = "late rendition"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "R", OurCode = null, Ignore=true, Comment = "return mail"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "S", OurCode = null, Ignore=true, Comment = "suit filed - checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "T", OurCode = "O", Comment = "tax deferral"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "t", OurCode = null, Ignore=true, Comment = "target property for tax suit"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "U", OurCode = null, Ignore=true, Comment = "uncollectible"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "v", OurCode = null, Ignore=true, Comment = "over 65 quarterly payments past due - checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "V", OurCode = null, Ignore=true, Comment = "over 65 quarterly payments - checked elsewhere"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "W", OurCode = null, Ignore=true, Comment = "invalid ownership due to title search"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "w", OurCode = null, Ignore=true, Comment = "tag used by Magna program - ignore"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "y", OurCode = null, Ignore=true, Comment = "taxes prorated for current year"},
				new DataloadMappingCode{JurisdictionKey = "L099", TheirCode = "Z", OurCode = null, Ignore=true, Comment = "tax warrants"},
			};
		}


		public bool CanBeReRun => false;
	}
}