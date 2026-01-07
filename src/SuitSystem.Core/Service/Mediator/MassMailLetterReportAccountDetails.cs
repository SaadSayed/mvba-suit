using System;

namespace SuitSystem.Core.Service.Mediator
{
	[Serializable]
	public class MassMailLetterReportAccountDetails
	{
		public string Name { get; set; }
		public string Address { get; set; }
		public string AccountNumber { get; set; }
		public string YearsDue { get; set; }
		public decimal TotalDue1 { get; set; }
		public decimal TotalDue2 { get; set; }
		public decimal TotalDue3 { get; set; }
		public string PropertyDescription { get; set; }
	}
}