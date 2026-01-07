using System;
using System.Collections.Generic;
using System.Linq;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class EarlyJudgmentReportIndex : AbstractIndexCreationTask<EnterprisePropertyAccount, EarlyJudgmentReportIndex.EarlyJudgmentReportSearchFields>
	{
		public EarlyJudgmentReportIndex()
		{
			Map = propertyAccounts =>
				from propertyAccount in propertyAccounts
				where propertyAccount.TaxRecords != null && // *** do not replace != with is check here
				      propertyAccount.TaxRecords.Any() &&
				      propertyAccount.JudgmentDateForIndex != null && // *** do not replace != with is check here
				      propertyAccount.JudgmentDateForIndex < propertyAccount.TaxRecords.Min(x => x.DelinquencyDate)
				select new EarlyJudgmentReportSearchFields
				{
					EnterprisePropertyAccountId = propertyAccount.EnterprisePropertyAccountId,
					JurisdictionKey = propertyAccount.JurisdictionKey,
					JudgmentDateForIndex = propertyAccount.JudgmentDateForIndex,
					AccountNumber = propertyAccount.AccountNumber,
					ClientSuitCauseNumber = propertyAccount.ClientSuitCauseNumber,
					MvbaSuitCauseNumber = propertyAccount.MvbaSuitCauseNumber,
					SuitInformationSource = propertyAccount.SuitInformationSource,
					BaseTax = propertyAccount.BaseTax,
					YearsDue = propertyAccount.YearsDue,
					EarliestDelinquencyDate = propertyAccount.TaxRecords.Min(x => x.DelinquencyDate)
				};

			Store(x=>x.EnterprisePropertyAccountId, FieldStorage.Yes);
			Store(x=>x.EarliestDelinquencyDate, FieldStorage.Yes);
			Store(x=>x.JudgmentDateForIndex, FieldStorage.Yes);
			Index(x => x.EnterprisePropertyAccountId, FieldIndexing.Exact);
			Index(x => x.JurisdictionKey, FieldIndexing.Exact);
			Index(x => x.JudgmentDateForIndex, FieldIndexing.Exact);
		}

		public class EarlyJudgmentReportSearchFields
		{
            private DateTime? _earliestDelinquencyDate;
            private DateTime? _judgmentDateForIndex;
            public string EnterprisePropertyAccountId { get; set; }
			public string JurisdictionKey { get; set; }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public string AccountNumber { get; set; }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public string ClientSuitCauseNumber { get; set; }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public string MvbaSuitCauseNumber { get; set; }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public decimal BaseTax { get; set; }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public List<int> YearsDue { get; set; }
            public DateTime? EarliestDelinquencyDate
            {
                get => _earliestDelinquencyDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _earliestDelinquencyDate = value;
            }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public string SuitInformationSource { get; set; }
            public DateTime? JudgmentDateForIndex
            {
                get => _judgmentDateForIndex.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _judgmentDateForIndex = value;
            }
        }
	}
}