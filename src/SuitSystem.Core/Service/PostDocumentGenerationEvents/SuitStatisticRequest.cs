using System;
using System.Diagnostics.CodeAnalysis;

namespace SuitSystem.Core.Service.PostDocumentGenerationEvents
{
	[SuppressMessage("ReSharper", "ClassNeverInstantiated.Global")]
	[SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
	public class SuitStatisticRequest
	{
		public string[] CaseEventTypes { get; set; }
		public int CaseId { get; set; }
		public DateTime CreateDate { get; set; }
		public int CreatedById { get; set; }
		public int[] DefendantIds { get; set; }
		public string DocumentType { get; set; }
		public DateTime? EventDate { get; set; }
		public string LetterType { get; set; }
		public int[] TractIds { get; set; }
	}
}