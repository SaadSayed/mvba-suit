using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	[DomainEntityUIDescription("Citation")]
	public class RavenSuitDefendantCitation : IRavenChildObject
	{
		public DateTime? CitationDate { get; set; }
		public int CitationId { get; set; }
		public int DefendantId { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int SuitCaseId { get; set; }
		public string Comments { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public DateTime? FirstPublicationDate { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool HasBeenServed { get; set; }
		public DateTime? IssueDate { get; set; }
		public int NewspaperId { get; set; }
		[CanBeNull]
		public ServiceOutcomeType Outcome { get; set; }
		public DateTime? OutcomeDate { get; set; }
		public DateTime? ReturnDate { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public DateTime? SecondPublicationDate { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public SecretaryOfStateType SecretaryOfStateType { get; set; }
		public string ServiceAddress { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string ServiceParty { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public ServicePartyType ServicePartyType { get; set; }
		public ServiceType ServiceType { get; set; }
		
		public int GetDbId()
		{
			return CitationId;
		}
	}
}