using System;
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
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class Tract : DomainEntity<Tract>, IDisplayOrder, ICanBeDismissed, ICanBeDeactivated, ICanSetCase
	{
		private Case _case;
		private IList<Defendant> _defendants;
		private bool _inActive;
		private IList<NonMvbaClientTract> _nonMvbaClients;
		private IList<SaleTract> _saleTracts;
		private IList<TractCoPlaintiff> _tractCoPlaintiffs;
		private IList<TractPropertyAccount> _tractPropertyAccounts;
		private IPersistentList<Defendant> _wrappedDefendants;
		private IPersistentList<NonMvbaClientTract> _wrappedNonMvbaClients;
		private IPersistentList<TractCoPlaintiff> _wrappedTractCoPlaintiffs;
		private IPersistentList<TractPropertyAccount> _wrappedTractPropertyAccounts;
		[NaturalKey]
		[RequiresNonNullValueForPersistence]
		[TrimmedValueMaxLength(TractMap.AccountNumberMaxLength)]
        [NotNull]
        public virtual string AccountNumber { get; set; }
		public virtual PropertyAccountType AccountType { get; set; }
		public virtual IEnumerable<Defendant> ActiveDefendants
		{
			get { return Defendants.Where(x => !x.Inactive).Memoize(); }
		}

		[TrimmedValueMaxLength(TractMap.AssessedNameMaxLength)]
		public virtual string AssessedName { get; set; }

		[TrimmedValueMaxLength(TractMap.DeedReferenceMaxLength)]
		public virtual string DeedReference { get; set; }
		public virtual IList<Defendant> Defendants => (_wrappedDefendants ?? (_wrappedDefendants = _defendants.SetupManyToManyBeforeAndAfterActions()))
			.SetInternalList(_defendants = _defendants ?? new List<Defendant>());

		[TrimmedValueMaxLength(TractMap.LegalDescriptionMaxLength)]
		public virtual string LegalDescription { get; set; }
		public virtual decimal MarketValue { get; set; }
		public virtual IList<NonMvbaClientTract> NonMvbaClients => (_wrappedNonMvbaClients ?? (_wrappedNonMvbaClients = SetupBeforeAndAfterActions(_nonMvbaClients)))
			.SetInternalList(_nonMvbaClients = _nonMvbaClients ?? new List<NonMvbaClientTract>());
		public virtual IEnumerable<SaleTract> SaleTracts
		{
			get
			{
				if (_saleTracts is null)
				{
					_saleTracts = new List<SaleTract>();
				}
				return new List<SaleTract>(_saleTracts).AsReadOnly();
			}
		}

		[CanBeNull]
		public virtual Address SitusAddress { get; set; }

		[NotNull]
		public virtual IList<TractCoPlaintiff> TractCoPlaintiffs => (_wrappedTractCoPlaintiffs ?? (_wrappedTractCoPlaintiffs = SetupBeforeAndAfterActions(_tractCoPlaintiffs)))
			.SetInternalList(_tractCoPlaintiffs = _tractCoPlaintiffs ?? new List<TractCoPlaintiff>());

		/// <summary>
		/// only use this for add/remove and domain query. Use TractPropertyAccountFilter.All/Active.Match(x)
		/// </summary>
		[NotNull]
		public virtual IList<TractPropertyAccount> TractPropertyAccounts => (_wrappedTractPropertyAccounts ?? (_wrappedTractPropertyAccounts = SetupBeforeAndAfterActions(_tractPropertyAccounts)))
			.SetInternalList(_tractPropertyAccounts = _tractPropertyAccounts ?? new List<TractPropertyAccount>());

		public virtual string MobileHomeNumber { get; set; }
        public virtual MobileHomeLienType MobileHomeLienType { get; set; }

		public virtual bool Inactive
		{
			get => _inActive;
			set
			{
				if (value)
				{
					Defendants.Clear();
				}
				_inActive = value;
			}
		}
		[NaturalKey]
        // [NotNull]
        [RequiresNonNullValueForPersistence]
        public virtual Case Case
		{
			get => _case ?? (_case = new Case());
			set => _case = value;
		}

		public virtual int DisplayOrderNumber { get; set; }

		public virtual bool IsReSale()
		{
			return SaleTracts.Any() && SaleTracts
				.Where(x => !(x.Sale is null))
				.OrderByDescending(x => x.Sale.SaleDate)
				.Any(x => x.IsReSale());
		}

		public virtual void SetTractPropertyType()
		{
			foreach (var tractPropertyAccount in TractPropertyAccountFilter.Active.GetFrom(this)
				.Where(tractPropertyAccount => tractPropertyAccount.AccountType == PropertyAccountType.Real))
			{
				AccountType = tractPropertyAccount.AccountType;
			}
		}

		private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value) where T : class, ICanHaveNaturalKeys, ICanSetTract
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.Tract = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.Tract = null);
		}

		public virtual bool HasBeenDismissed => Inactive || Case.Inactive;

		public virtual string GetLastActionCauseNumber()
	    {
	        return Inactive ? null : Case.GetLastActionCauseNumber();
	    }
        
        public virtual DateTime? GetLastActionJudgmentDate()
	    {
	        return Inactive ? null : Case.GetLastActionJudgmentDate();
	    }


        [JsonIgnore]
        public virtual bool SavedToRavenDb { get; set; }
    }
}