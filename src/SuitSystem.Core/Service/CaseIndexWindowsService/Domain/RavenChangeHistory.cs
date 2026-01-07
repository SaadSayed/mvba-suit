using System;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public class RavenChangeHistory
	{
		public string ControlNumber { get; set; }
		public DateTime EventDate { get; set; }
		public string Description { get; set; }
		public string ByUserKey { get; set; }
	}
}