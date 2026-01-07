using System.Linq;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.BTotalsReport;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class BTotalsReportSearchIndex : AbstractIndexCreationTask<BTotalsReport, BTotalsReportSearchIndex.BTotalsReportRow>
	{
		public BTotalsReportSearchIndex()
		{
			Map = bTotalsReports =>
				from bTotalsReport in bTotalsReports
				select new BTotalsReportRow
				{
					JurisdictionKey = bTotalsReport.JurisdictionKey,
					DataloadKey = bTotalsReport.DataloadKey,
				};

			Index(x=>x.DataloadKey, FieldIndexing.Exact);
			Index(x=>x.JurisdictionKey, FieldIndexing.Exact);
			Store(x=>x.JurisdictionKey, FieldStorage.No);
		}

		public class BTotalsReportRow
		{
			public string JurisdictionKey { get; set; }
			public string DataloadKey { get; set; }
		}
	}
}