using System;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public class RavenSuitCaseHistory
	{
		public int CaseHistoryId { get; set; }
		public string EventType { get; set; }
		public int? ReferenceId { get; set; }
		public DateTime CreateDate { get; set; }
		public string Details { get; set; }
		public int CreatedByUserId { get; set; }
	}
}