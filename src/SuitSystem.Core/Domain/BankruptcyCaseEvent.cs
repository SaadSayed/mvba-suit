using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class BankruptcyCaseEvent : DomainEntity<BankruptcyCaseEvent>, ICanSetBankruptcyCase
	{
		[UsedImplicitly]
        [CanBeNull]
		private IList<BankruptcyClaim> _bankruptcyClaims;
        [CanBeNull]
        private string _details;
        [NotNull]
        public virtual IReadOnlyCollection<BankruptcyClaim> BankruptcyClaims
		{
			get
			{
				if (_bankruptcyClaims is null)
				{
					_bankruptcyClaims = new List<BankruptcyClaim>();
					return _bankruptcyClaims.ToList();
				}
				return _bankruptcyClaims.OrderBy(x => x.BankruptcyCaseEvent.CreateDate).ToList();
			}
        }
        public virtual void RemoveBankruptcyClaim(BankruptcyClaim claim)
        {
            _bankruptcyClaims?.Remove(claim);
        }
        public virtual void AddBankruptcyClaim(BankruptcyClaim claim)
        {
            if (_bankruptcyClaims is null)
            {
                _bankruptcyClaims = new List<BankruptcyClaim>();
            }
            _bankruptcyClaims.Add(claim);
        }
        [NotNull]
        public virtual IEnumerable<BankruptcyCaseEvent> Comments
		{
			get { return BankruptcyCase.BankruptcyCaseHistory.Where(x => x.Event == BankruptcyCaseEventType.Comment || x.Event == BankruptcyCaseEventType.ClaimantEvent); }
		}
		[NaturalKey]
		public virtual DateTime CreateDate { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual User CreatedBy { get; set; } = null; // not null in the db
		[TrimmedValueMaxLength(BankruptcyCaseEventMap.DetailsMaxLength)]
        [CanBeNull]
        public virtual string Details
		{
			get => _details;
			set
			{
				if (value?.Length > BankruptcyCaseEventMap.DetailsMaxLength)
				{
					value = value.Substring(0, BankruptcyCaseEventMap.DetailsMaxLength-4) + " ...";
				}
				_details = value;
			}
		}
		[NaturalKey]
		[JsonIgnore]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual DocumentType Document { get; set; } = DocumentType.None; // not null in the db
		[NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual BankruptcyCaseEventType Event { get; set; } = null; // not null in the db
		[NaturalKey]
		public virtual DateTime? EventDate { get; set; }
		[NaturalKey]
		public virtual int? ReferenceId { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [JsonIgnore]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual BankruptcyCase BankruptcyCase { get; set; } = null; // not null in the db
        [CanBeNull]
        public virtual string LastActionMessage { get; set; } // not stored
	}
}