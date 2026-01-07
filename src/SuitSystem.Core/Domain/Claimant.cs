using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class Claimant : DomainEntity<Claimant>, ICanSetBankruptcyCase, IDisplayOrder
	{
		[UsedImplicitly]
        [CanBeNull]
		private IList<BankruptcyClaim> _bankruptcyClaims;
        [NotNull]
		public virtual IReadOnlyList<BankruptcyClaim> BankruptcyClaims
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

        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual ClientNoticeStatusType ClientNoticeStatus { get; set; } = ClientNoticeStatusType.Unknown; // not null in the db
        [NotNull]
        public virtual County County => Jurisdiction.County;
		public virtual bool Inactive { get; set; }

		public virtual bool IsFullClaimant { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Jurisdiction Jurisdiction { get; set; } = null; // not null in the db
        [NotNull]
        public virtual string Name => Jurisdiction.PlaintiffLongName ?? "";
		[NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual BankruptcyCase BankruptcyCase { get; set; } = null; // not null in the db

		public virtual int DisplayOrderNumber { get; set; }
	}
}