using System;
using System.Linq;

using JetBrains.Annotations;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
    public class WorkOrderSearchIndex : AbstractIndexCreationTask<RavenWorkOrder, WorkOrderRow>
	{
        public WorkOrderSearchIndex()
		{
			Map = workOrders =>
				from workOrder in workOrders
                let events = null == workOrder.Events ? null : workOrder.Events.Where(x=>x.RunType != "test" && x.RunType != "Test")
                let orderedEvents = null == workOrder.Events ? null : events.OrderByDescending(x=>x.TransactionDate)
                let addOns = null == workOrder.Events ? null : orderedEvents.TakeWhile(x=>x.RunType == "Add On" || x.RunType == "add on")
                let firstOrRe = null == workOrder.Events ? null : orderedEvents.SkipWhile(x=> x.RunType == "Add On" || x.RunType == "add on").Take(1)
				select new WorkOrderRow
				{
					Number = workOrder.Number,
					JurisdictionCode = workOrder.JurisdictionCode,
					JurisdictionName = workOrder.JurisdictionName,
					LetterTemplate = workOrder.LetterTemplate,
					RequestingUserLoginName = workOrder.RequestingUserLoginName,
					LetterDate = workOrder.LetterDate,
					SortDate = workOrder.LetterDate ?? workOrder.RequestDate,
					SortDateYear = null == workOrder.LetterDate ? workOrder.RequestDate.Year : workOrder.LetterDate.GetValueOrDefault().Year, 
					SortDateMonth = null == workOrder.LetterDate ? workOrder.RequestDate.Month : workOrder.LetterDate.GetValueOrDefault().Month, 
					EventTransactionDate = null == workOrder.Events || workOrder.Events.Count == 0 ? (DateTime?)null : firstOrRe.First().TransactionDate,
					LastEventStatus = null == workOrder.Events || workOrder.Events.Count == 0 ? "ready for processing" : firstOrRe.First().Status,
					EventCount = null == workOrder.Events || workOrder.Events.Count == 0 ? 0 : 1, 
                    LetterCount = null == workOrder.Events || workOrder.Events.Count == 0 ? 0 : firstOrRe.Concat(addOns).Sum(x=> x.LetterCount),
                    PropertyCount = null == workOrder.Events || workOrder.Events.Count == 0 ? 0 : firstOrRe.Concat(addOns).Sum(x => x.PropertyCount),
                    EventId = null == workOrder.Events || workOrder.Events.Count == 0 ? null : firstOrRe.First().Id,
                    RunType = null == workOrder.Events || workOrder.Events.Count == 0 ? null : firstOrRe.First().RunType,
                    RequestDate = workOrder.RequestDate
                };

			StoreAllFields(FieldStorage.Yes);
		}
	}


	[UsedImplicitly]
	public class WorkOrderRow
	{
        private DateTime? _letterDate;
        private DateTime? _eventTransactionDate;
        private DateTime _requestDate;
        public string Number { get; set; }
		public string LetterTemplate { get; set; }
		public string JurisdictionName { get; set; }
		public string JurisdictionCode { get; set; }
		public string RequestingUserLoginName { get; set; }
        public DateTime? LetterDate
        {
            get => _letterDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
            set => _letterDate = value;
        }
        public DateTime SortDate { get; set; }
		public int? SortDateYear { get; set; }
		public int? SortDateMonth { get; set; }
        public DateTime? EventTransactionDate
        {
            get => _eventTransactionDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
            set => _eventTransactionDate = value;
        }
        public string LastEventStatus { get; set; }
		public int EventCount { get; set; }
        public int LetterCount { get; set; }
        public int PropertyCount { get; set; }
        [CanBeNull]
        public string EventId { get; set; }
        public string RunType { get; set; }
        public DateTime RequestDate
        {
            get => _requestDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
            set => _requestDate = value;
        }
    }
}
