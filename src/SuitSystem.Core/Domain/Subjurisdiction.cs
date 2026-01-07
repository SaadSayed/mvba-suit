using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class Subjurisdiction : KeyEntity<Subjurisdiction>, ICanSetJurisdiction, IDisplayOrder
	{
		private int _displayOrderNumber;
        [CanBeNull]
        private IList<SubjurisdictionCollectionFee> _subjurisdictionCollectionFees;
        [CanBeNull]
        private IPersistentList<SubjurisdictionCollectionFee> _wrappedSubjurisdictionCollectionFees;
        [CanBeNull]
        private IDictionary<string, RateSchedule> _rateSchedules;
        [CanBeNull]
        private string _key;
        [TrimmedValueMaxLength(SubjurisdictionMap.ContractLongNameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string ContractLongName { get; set; } = null; // not null in the db

		[TrimmedValueMaxLength(SubjurisdictionMap.ContractShortNameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string ContractShortName { get; set; } = null; // not null in the db

        [RequiresNonNullValueForPersistence]
		[TrimmedValueMaxLength(SubjurisdictionMap.ContractSortNameMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string ContractSortName { get; set; } = null; // not null in the db

        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual ContractStatus ContractStatus { get; set; } = ContractStatus.Active; // not null in the db
        public virtual int DisplayOrderNumber
		{
			get
			{
				if (_displayOrderNumber == 0)
				{
					_displayOrderNumber = 1;
				}
				return _displayOrderNumber;
			}
			set => _displayOrderNumber = value;
		}
        [CanBeNull]
		public virtual Entity Entity { get; set; }

		public virtual bool IsClient { get; set; }

		public virtual bool IsClientForProcessing => IsClient && IsSelectForProcessing;

		[TrimmedValueMaxLength(SubjurisdictionMap.PenaltyAndInterestRateNameMaxLength)]
        [CanBeNull]
		public virtual string PenaltyAndInterestRateName { get; set; }

		public virtual bool SelfCollect { get; set; }
		[RequiresNonNullValueForPersistence]
		[NaturalKey]
		[TrimmedValueMaxLength(SubjurisdictionMap.SubjurisdictionCodeMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string SubjurisdictionCode { get; set; } = null; // not null in the db

        [NotNull]
        public static string CreateKey([NotNull]string jurisdictionKey, [NotNull]string subjurisdictionCode)
        {
            return (jurisdictionKey + "_" + subjurisdictionCode).ToUpper();
        }

        [NotNull]
        public override string Key // not null in the db
		{
			get => _key ?? (_key = CreateKey(Jurisdiction.Key, SubjurisdictionCode));
			set => _key = value;
		}
		[NotNull]
		public virtual IList<SubjurisdictionCollectionFee> SubjurisdictionCollectionFees
		{
			get
			{
				return (_wrappedSubjurisdictionCollectionFees ?? (_wrappedSubjurisdictionCollectionFees = SetupBeforeAndAfterActions(_subjurisdictionCollectionFees)))
					.SetInternalList(_subjurisdictionCollectionFees = _subjurisdictionCollectionFees ?? new List<SubjurisdictionCollectionFee>())
					.Sort((x, y) => x.EffectiveYear.CompareTo(y.EffectiveYear));
			}
		}
		[TrimmedValueMaxLength(SubjurisdictionMap.SuitNameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string SuitName { get; set; } = null; // not null in the db
        [RequiresNonNullValueForPersistence]
		[NaturalKey]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Jurisdiction Jurisdiction { get; set; } = null; // not null in the db
        public virtual bool Active { get; set; }
		public virtual decimal AttorneyFeeRate { get; set; }
		public virtual decimal BankruptcyCollectionFeeRate { get; set; }
		public virtual bool IsReport { get; set; }
		public virtual bool IsSelectForProcessing { get; set; }
		public virtual bool Fee3311Enabled { get; set; }
		public virtual decimal Fee3311Rate { get; set; }
		[RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual SubjurisdictionType SubjurisdictionType { get; set; } = SubjurisdictionType.GetDefault(); // there are nulls in the db

		private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value) where T : class, ICanHaveNaturalKeys, ICanSetSubjurisdiction
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.Subjurisdiction = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.Subjurisdiction = null);
		}

		public override string ToString()
		{
			return $"{ContractShortName} SuitName = {SuitName} SelfCollect = {SelfCollect}";
		}

        // used in tax calculation, not stored
        [NotNull]
        public virtual IDictionary<string, RateSchedule> RateSchedules => _rateSchedules ?? (_rateSchedules = new Dictionary<string, RateSchedule>());
    }
}