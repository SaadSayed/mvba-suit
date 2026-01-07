using System.Collections.Generic;

namespace SuitSystem.Core.Service.Mediator
{
	public class OwnerTotal
	{
		public int AccountSequenceNumber { get; set; }
		public int LetterSequenceNumber { get; set; }
		public Dictionary<string, int> AccountIndexLookup { get; set; }
		public decimal[] CurrentTotalDue { get; set; }
		public decimal[] NextTotalDue { get; set; }
		public decimal[] ThirdTotalDue { get; set; }
	}


}