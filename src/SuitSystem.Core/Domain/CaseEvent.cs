using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class CaseEvent : DomainEntity<CaseEvent>, ICanSetCase
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
	{
        [CanBeNull]
		private string _details;
		public virtual IEnumerable<CaseEvent> Comments
		{
			get { return Case.CaseHistory.Where(x => x.ReferenceId == Id); }
		}
		[NaturalKey]
		public virtual DateTime CreateDate { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual User CreatedBy { get; set; } = null; // not null in the db

        [CanBeNull]
		[TrimmedValueMaxLength(CaseEventMap.DetailsMaxLength)]
		public virtual string Details
		{
			get => _details;
            [CanBeNull]
			set
			{
				if (value?.Length > CaseEventMap.DetailsMaxLength)
				{
					value = value.Substring(0, CaseEventMap.DetailsMaxLength-4) + " ...";
				}
				_details = value;
			}
		}
		[NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual DocumentType Document { get; set; } = DocumentType.None; // not null in the db
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual SuitCaseEventType Event { get; set; } = null; // not null in the db
		[NaturalKey]
		public virtual DateTime EventDate { get; set; }
		[NaturalKey]
		public virtual int? ReferenceId { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Case Case { get; set; } = null; // should not be null in the db but sometimes are left over ?when a case is deleted?
        [CanBeNull]
        public virtual string LastActionMessage { get; set; } // not stored
	}
}