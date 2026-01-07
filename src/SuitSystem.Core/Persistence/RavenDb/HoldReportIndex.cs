using System;
using System.Collections.Generic;
using System.Linq;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class HoldReportIndex : AbstractIndexCreationTask<EnterprisePropertyAccount, HoldReportIndex.HoldReportSearchFields>
	{
		public HoldReportIndex()
		{
			Map = propertyAccounts =>
				from propertyAccount in propertyAccounts
				where propertyAccount.Holds != null // *** do not replace != with is check here
				from hold in propertyAccount.Holds
				select new HoldReportSearchFields
				{
					EnterprisePropertyAccountId = propertyAccount.EnterprisePropertyAccountId,
					JurisdictionKey = propertyAccount.JurisdictionKey,
					AccountNumber = propertyAccount.AccountNumber,
					HoldKey = hold.HoldKey,
					HoldDate = hold.Date,
					HoldUser = hold.AlteringUser,
					BaseTax = propertyAccount.TaxRecords.Sum(x=>x.BaseTax),
					YearsDue = propertyAccount.YearsDue
				};

			Store(x=>x.EnterprisePropertyAccountId, FieldStorage.Yes);
			Store(x=>x.HoldDate, FieldStorage.Yes);
			Store(x=>x.HoldKey, FieldStorage.Yes);
			Store(x=>x.HoldUser, FieldStorage.Yes);
			Index(x => x.EnterprisePropertyAccountId, FieldIndexing.Exact);
			Index(x => x.HoldDate, FieldIndexing.Exact);
			Index(x => x.HoldUser, FieldIndexing.Exact);
			Index(x => x.HoldKey, FieldIndexing.Exact);
			Index(x => x.JurisdictionKey, FieldIndexing.Exact);
		}

		public class HoldReportSearchFields
		{
            private DateTime _holdDate;
            public string EnterprisePropertyAccountId { get; set; }
			public string JurisdictionKey { get; set; }
			public string AccountNumber { get; set; }
			public string HoldKey { get; set; }
            public DateTime HoldDate
            {
                get => _holdDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _holdDate = value;
            }
            public string HoldUser { get; set; }
			public decimal BaseTax { get; set; }
			public List<int> YearsDue { get; set; } = new List<int>();
        }
	}
}