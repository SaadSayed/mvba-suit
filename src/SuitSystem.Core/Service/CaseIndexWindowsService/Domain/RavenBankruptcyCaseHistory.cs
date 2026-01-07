using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public class RavenBankruptcyCaseHistory
	{
        private DateTime _createDate;
        private DateTime? _eventDate;
        public int CaseHistoryId { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string EventType { get; set; } = null;	
		public int? ReferenceId { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public DateTime CreateDate
        {
            get => _createDate;
            set => _createDate = value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public string Details { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string CreatedByUser { get; set; } = null;
        public DateTime? EventDate
        {
            get => _eventDate;
            set => _eventDate = value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string Document { get; set; } = null;
	}
}