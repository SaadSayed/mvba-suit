using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Common.Messaging.SuitSystem.Messages
{
    [Serializable]
    public class WorkOrderEvent
    {
        private DateTime _transactionDate;
        public string AlteringUserLoginName { get; set; }
        [CanBeNull]
        public string Comments { get; set; }
        public int PropertyCount { get; set; }
        public int EnvelopeCount { get; set; }
        public int LetterCount { get; set; }
        public string RunType { get; set; }
        public string BatchLabel { get; set; }
        public decimal TotalBaseTax { get; set; }
        public decimal TotalCalculatedTax { get; set; }
        public DateTime TransactionDate
        {
            get => _transactionDate;
            set => _transactionDate = value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        public string ReportType { get; set; }
        public string OutputFilePath { get; set; }
        public string AccountsFilePath { get; set; }
        public string JurisdictionFilePath { get; set; }
        public string Status { get; set; }
        public string ErrorMessage { get; set; }
        [NotNull]
        public IList<WorkOrderEventTotal> EventTotals { get; set; } = new List<WorkOrderEventTotal>();
        public MassMailReportOptions MassMailReportOptions { get; set; }

        public string Id => _transactionDate.GetHashCode().ToString();

        public string CreateId(string workOrderNumber)
        {
            return CreateId(workOrderNumber, this);
        }

        [CanBeNull]
        public static string CreateId(WorkOrderRow workOrderRow)
        {
            if (string.IsNullOrEmpty(workOrderRow.EventId))
            {
                return null;
            }
            return workOrderRow.Number + "," + workOrderRow.EventId;
        }
        [CanBeNull]
        public static string CreateId(string workOrderNumber, [CanBeNull] WorkOrderEvent @event)
        {
            if (@event is null)
            {
                return null;
            }
            return workOrderNumber + "," + @event.Id;
        }

        public static Tuple<string,string> SplitId(string workOrderEventId)
        {
            var parts = workOrderEventId.Split(',');
            if (parts.Length != 2)
            {
                return new Tuple<string, string>("", "");
            }
            return new Tuple<string, string>(parts[0], parts[1]);
        }
    }
}