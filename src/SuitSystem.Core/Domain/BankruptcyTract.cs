using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore.Collections;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
    [DomainEntityUIDescription("Bankruptcy Tract")]
    // ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
    public class BankruptcyTract : DomainEntity<BankruptcyTract>, IDisplayOrder, ICanSetBankruptcyCase, ICanBeDeactivated
    {
        [CanBeNull]
        private IList<BankruptcyPropertyAccount> _bankruptcyPropertyAccounts;
        [CanBeNull]
        private IPersistentList<BankruptcyPropertyAccount> _wrappedBankruptcyPropertyAccounts;
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(BankruptcyTractMap.AccountNumberMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string AccountNumber { get; set; } = null; // not null in the db
        [CanBeNull]
        public virtual PropertyAccountType AccountType { get; set; }

        [TrimmedValueMaxLength(BankruptcyTractMap.AssessedNameMaxLength)]
        [CanBeNull]
        public virtual string AssessedName { get; set; }
        [NotNull]
        public virtual IList<BankruptcyPropertyAccount> BankruptcyPropertyAccounts => (_wrappedBankruptcyPropertyAccounts ?? (_wrappedBankruptcyPropertyAccounts = SetupBeforeAndAfterActions(_bankruptcyPropertyAccounts)))
			.SetInternalList(_bankruptcyPropertyAccounts = _bankruptcyPropertyAccounts ?? new List<BankruptcyPropertyAccount>());

        [TrimmedValueMaxLength(BankruptcyTractMap.LegalDescriptionMaxLength)]
        [CanBeNull]
        public virtual string LegalDescription { get; set; }
        [CanBeNull]
        public virtual Address SitusAddress { get; set; }
        public virtual bool Inactive { get; set; }

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual BankruptcyCase BankruptcyCase { get; set; } = null; // not null in db
        [CanBeNull]
        public virtual string GetCountyName()
		{ 
			var propertyAccount = BankruptcyPropertyAccounts.FirstOrDefault(x => !x.Inactive);
			return propertyAccount?.Jurisdiction.County.Name;
		}

		public virtual int DisplayOrderNumber { get; set; }

		public virtual void SetBankruptcyPropertyType()
		{
			foreach (var bankruptcyPropertyAccount in BankruptcyPropertyAccounts
				.Where(bankruptcyPropertyAccount => bankruptcyPropertyAccount.AccountType == PropertyAccountType.Real))
			{
				AccountType = bankruptcyPropertyAccount.AccountType;
			}
		}

		public virtual bool HasBeenDismissed => Inactive;
        [CanBeNull]
        public virtual string GetLastActionCaseNumber()
        {
            return Inactive ? null : BankruptcyCase.GetLastActionCaseNumber();
        }

		private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value) where T : class, ICanHaveNaturalKeys, ICanSetBankruptcyTract
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.BankruptcyTract = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.BankruptcyTract = null);
		}

        [JsonIgnore]
        public virtual bool SavedToRavenDb { get; set; }
    }
}