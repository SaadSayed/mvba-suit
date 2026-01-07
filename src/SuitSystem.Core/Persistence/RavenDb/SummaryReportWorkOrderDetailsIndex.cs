using System;
using System.Linq;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class SummaryReportWorkOrderDetailsIndex : AbstractIndexCreationTask<RavenWorkOrder, WorkOrderDetailsRow>
	{
		public SummaryReportWorkOrderDetailsIndex()
		{
			Map = workOrders =>
				from workOrder in workOrders
				where workOrder.LetterDate != null // *** do not replace != with is check here
				let details = workOrder.Events.Where(@event => !string.Equals(@event.RunType, "Test", StringComparison.CurrentCultureIgnoreCase)).OrderByDescending(@event => @event.TransactionDate)
				where details.Any()
				let firstRunOrReRun = details.FirstOrDefault(x => string.Equals(x.RunType, "First Run", StringComparison.CurrentCultureIgnoreCase) || string.Equals(x.RunType, "Re Run", StringComparison.CurrentCultureIgnoreCase) || string.Equals(x.RunType, "Run", StringComparison.CurrentCultureIgnoreCase))
				where firstRunOrReRun != null // *** do not replace != with is check here
				let transactionDate = firstRunOrReRun.TransactionDate
				let detailsToSum = details.Where(detail => detail.TransactionDate >= transactionDate).ToList()
				let totalProperties = detailsToSum.Sum(x => x.PropertyCount)
				let totalBaseTax = detailsToSum.Sum(x => x.TotalBaseTax)
				let totalCalculated = detailsToSum.Sum(x => x.TotalCalculatedTax)
				select new WorkOrderDetailsRow
				       {
						   JurisdictionCode = workOrder.JurisdictionCode,
					       LetterType = workOrder.LetterTemplate??"",
// ReSharper disable once PossibleInvalidOperationException
					       LetterDate = workOrder.LetterDate.Value,
					       PropertyCount = totalProperties,
					       TotalBaseTax = totalBaseTax,
					       TotalCalculatedTax = totalCalculated
				       };

			Store(x => x.JurisdictionCode, FieldStorage.Yes);
			Store(x => x.LetterType, FieldStorage.Yes);
			Store(x => x.LetterDate, FieldStorage.Yes);
			Store(x => x.PropertyCount, FieldStorage.Yes);
			Store(x => x.TotalBaseTax, FieldStorage.Yes);
			Store(x => x.TotalCalculatedTax, FieldStorage.Yes);
			Index(x => x.JurisdictionCode, FieldIndexing.Search);
			Index(x => x.LetterDate, FieldIndexing.Search);
		}
	}

	public class WorkOrderDetailsRow
	{
        private DateTime _letterDate;
        public string JurisdictionCode { get; set; }
        public DateTime LetterDate
        {
            get => _letterDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
            set => _letterDate = value;
        }
        public string LetterType { get; set; }
		public int PropertyCount { get; set; }
		public decimal TotalBaseTax { get; set; }
		public decimal TotalCalculatedTax { get; set; }
	}
}