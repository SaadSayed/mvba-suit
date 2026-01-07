using System;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public class RavenSuitCaseDefendantCitation
	{
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int CitationId { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int DefendantId { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string DefendantName { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string DefendantDescriptionWithCapacity { get; set; }
		public DateTime? CitationDate { get; set; }
		public DateTime? IssueDate { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public ServiceOutcomeType Outcome { get; set; }
		public DateTime? OutcomeDate { get; set; }
		public DateTime? ReturnDate { get; set; }
	}
}