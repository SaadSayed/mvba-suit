using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class Answer : DomainEntity<Answer>, ICanSetCase
	{
        [CanBeNull]
		private IList<Defendant> _defendants;
        [CanBeNull]
        private IPersistentList<Defendant> _wrappedDefendants;

		public virtual DateTime? AnswerDate { get; set; } 
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual AnswerType AnswerType { get; set; } = null; // not null in the db
        [CanBeNull]
		public virtual NonMvbaAttorney Attorney { get; set; }
		public virtual IList<Defendant> Defendants => (_wrappedDefendants ?? (_wrappedDefendants = _defendants.SetupManyToManyBeforeAndAfterActions()))
			.SetInternalList(_defendants = _defendants ?? new List<Defendant>());
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Case Case { get; set; } = null; // not null in the db
		public virtual DateTime? AdLitemAppointmentDate { get; set; } 
	}
}