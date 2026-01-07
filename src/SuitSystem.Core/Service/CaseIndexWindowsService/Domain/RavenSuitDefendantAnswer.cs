using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	[DomainEntityUIDescription("Answer")]
	public class RavenSuitDefendantAnswer : IRavenChildObject
	{
        public DateTime? AdLitemAppointmentDate { get; set; }

		public DateTime? AnswerDate { get; set; }
		public int AnswerId { get; set; }
		public AnswerType AnswerType { get; set; }
		[CanBeNull]
		public RavenNonMvbaAttorney Attorney { get; set; }
		public int[] DefendantIds { get; set; } = Array.Empty<int>();

        public int GetDbId()
		{
			return AnswerId;
		}
	}
}