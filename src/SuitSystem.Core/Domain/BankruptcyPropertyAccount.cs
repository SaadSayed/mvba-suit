using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Bankruptcy Property Account")]
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class BankruptcyPropertyAccount : DomainEntity<BankruptcyPropertyAccount>, ICanSetBankruptcyTract, IHaveEnterprisePropertyAccountId
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
	{
        [CanBeNull]
		private IList<BankruptcyClaimTaxRecord> _bankruptcyClaimTaxRecords;
        [CanBeNull]
        private IList<BankruptcyClaim> _bankruptcyClaims;
        [CanBeNull]
        private IList<BankruptcyTaxRecord> _bankruptcyTaxRecords;
        [CanBeNull]
        private IPersistentList<BankruptcyClaimTaxRecord> _wrappedBankruptcyClaimTaxRecords;
        [CanBeNull]
        private IPersistentList<BankruptcyTaxRecord> _wrappedBankruptcyTaxRecords;
		[NaturalKey]
		[RequiresNonNullValueForPersistence]
		[TrimmedValueMaxLength(BankruptcyPropertyAccountMap.AccountNumberMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string AccountNumber { get; set; } = null; // not null in the db
        [NotNull]
        public virtual PropertyAccountType AccountType { get; set; } = PropertyAccountType.GetDefault(); // should not be null in the db

        [TrimmedValueMaxLength(BankruptcyPropertyAccountMap.AssessedNameMaxLength)]
        [CanBeNull]
		public virtual string AssessedName { get; set; }
		public virtual bool Inactive { get; set; }

        [NotNull]
		public virtual IList<BankruptcyClaimTaxRecord> BankruptcyClaimTaxRecords
		{
			get
			{
				return (_wrappedBankruptcyClaimTaxRecords ?? (_wrappedBankruptcyClaimTaxRecords = SetupBeforeAndAfterActions(_bankruptcyClaimTaxRecords)))
					.SetInternalList(_bankruptcyClaimTaxRecords = _bankruptcyClaimTaxRecords ?? new List<BankruptcyClaimTaxRecord>())
					.Sort((x, y) => x.Subjurisdiction.DisplayOrderNumber.CompareTo(y.Subjurisdiction.DisplayOrderNumber));
			}
		}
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
        public virtual IList<BankruptcyTaxRecord> BankruptcyTaxRecords
		{
			get
			{
				return (_wrappedBankruptcyTaxRecords ?? (_wrappedBankruptcyTaxRecords = SetupBeforeAndAfterActions(_bankruptcyTaxRecords)))
					.SetInternalList(_bankruptcyTaxRecords = _bankruptcyTaxRecords ?? new List<BankruptcyTaxRecord>())
					.Sort((x, y) => x.Subjurisdiction.DisplayOrderNumber.CompareTo(y.Subjurisdiction.DisplayOrderNumber));
			}
		}


		public virtual decimal CurrentTotalDue
		{
			get
			{
				return BankruptcyTaxRecords.Count == 0 ? 0 : BankruptcyTaxRecords.
					                                             Where(x => x.Subjurisdiction.ContractStatus.IsActive)
				                                                                 .Sum(x => x.CurrentTotalDue);
			}
		}

		[TrimmedValueMaxLength(BankruptcyPropertyAccountMap.GeoNumberMaxLength)]
        [CanBeNull]
		public virtual string GeoNumber { get; set; }

		[NaturalKey]
		[RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Jurisdiction Jurisdiction { get; set; } = null; // not null in the db
        [TrimmedValueMaxLength(BankruptcyPropertyAccountMap.LegalDescriptionMaxLength)]
        [CanBeNull]
        public virtual string LegalDescription { get; set; }
        [CanBeNull]
        public virtual Address SitusAddress { get; set; }

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual BankruptcyTract BankruptcyTract { get; set; } = null; // not null in the db
		[TrimmedValueMaxLength(BankruptcyPropertyAccountMap.AccountNumberMaxLength)]
        [CanBeNull]
        public virtual string EnterprisePropertyAccountId { get; set; }
		public virtual bool HasBeenDismissed => Inactive || BankruptcyTract.HasBeenDismissed;
        [CanBeNull]
        public virtual string OldAccountNumber { get; set; }

        [TrimmedValueMaxLength(BankruptcyPropertyAccountMap.GeoNumberMaxLength)]
        [CanBeNull]
        public virtual string OldGeoNumber { get; set; }
		[TrimmedValueMaxLength(BankruptcyPropertyAccountMap.MigrationStatusMaxLength)]
        [CanBeNull]
        public virtual string MigrationStatus { get; set; }

        private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value) where T : class, ICanHaveNaturalKeys, ICanSetBankruptcyPropertyAccount
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.BankruptcyPropertyAccount = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.BankruptcyPropertyAccount = null);
		}

        [CanBeNull]
        public virtual string GetLastActionCaseNumber()
        {
            return Inactive ? null : BankruptcyTract.GetLastActionCaseNumber();
        }
	}
}