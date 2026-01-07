using System;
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
	[DomainEntityUIDescription("Property Account")]
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class TractPropertyAccount : DomainEntity<TractPropertyAccount>, ICanSetTract, IHaveEnterprisePropertyAccountId
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
	{
		private IList<JudgmentTaxRecord> _judgmentTaxRecords;
		private IList<TractTaxRecord> _tractTaxRecords;
		private IPersistentList<JudgmentTaxRecord> _wrappedJudgmentTaxRecords;
		private IPersistentList<TractTaxRecord> _wrappedTractTaxRecords;
		[NaturalKey]
		[RequiresNonNullValueForPersistence]
		[TrimmedValueMaxLength(TractPropertyAccountMap.AccountNumberMaxLength)]
        [NotNull]
        public virtual string AccountNumber { get; set; }
		public virtual PropertyAccountType AccountType { get; set; }

		[TrimmedValueMaxLength(TractPropertyAccountMap.AssessedNameMaxLength)]
		public virtual string AssessedName { get; set; }
		public virtual decimal CurrentTotalDue
		{
			get
			{
				return TractTaxRecords.Count == 0 ? 0 : TractTaxRecords.
					Where(x => x.Subjurisdiction.ContractStatus.IsActive)
					.Sum(x => x.CalculatedAmounts.CurrentMonth.TotalDue);
			}
		}
		[TrimmedValueMaxLength(TractPropertyAccountMap.DeedReferenceMaxLength)]
		public virtual string DeedReference { get; set; }
		[TrimmedValueMaxLength(TractPropertyAccountMap.GeoNumberMaxLength)]
		public virtual string GeoNumber { get; set; }
		public virtual bool HasBeenDismissed => Inactive || Tract.HasBeenDismissed;
		[NaturalKey]
		public virtual bool Inactive { get; set; }
		[NotNull]
		public virtual IList<JudgmentTaxRecord> JudgmentTaxRecords
		{
			get
			{
				return (_wrappedJudgmentTaxRecords ?? (_wrappedJudgmentTaxRecords = SetupBeforeAndAfterActions(_judgmentTaxRecords)))
					.SetInternalList(_judgmentTaxRecords = _judgmentTaxRecords ?? new List<JudgmentTaxRecord>())
					.Sort((x, y) => x.Subjurisdiction.DisplayOrderNumber.CompareTo(y.Subjurisdiction.DisplayOrderNumber));
			}
		}

		public virtual decimal JudgmentTotalDue
		{
			get
			{
				return JudgmentTaxRecords.Count == 0 ? 0 : JudgmentTaxRecords.
					Where(x => x.Subjurisdiction.ContractStatus.IsActive)
					.Sum(x => x.TotalDue);
			}
		}

		[NaturalKey]
		[RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual Jurisdiction Jurisdiction { get; set; }
		[TrimmedValueMaxLength(TractPropertyAccountMap.LegalDescriptionMaxLength)]
		public virtual string LegalDescription { get; set; }
		public virtual Address SitusAddress { get; set; }

		[NotNull]
		public virtual IList<TractTaxRecord> TractTaxRecords
		{
			get
			{
				return (_wrappedTractTaxRecords ?? (_wrappedTractTaxRecords = SetupBeforeAndAfterActions(_tractTaxRecords)))
					.SetInternalList(_tractTaxRecords = _tractTaxRecords ?? new List<TractTaxRecord>())
					.Sort((x, y) => x.Subjurisdiction.DisplayOrderNumber.CompareTo(y.Subjurisdiction.DisplayOrderNumber));
			}
		}

		[NaturalKey]
        [RequiresNonNullValueForPersistence]
        public virtual Tract Tract { get; set; }

		[TrimmedValueMaxLength(TractPropertyAccountMap.EnterprisePropertyAccountIdMaxLength)]
        [CanBeNull]
        public virtual string EnterprisePropertyAccountId { get; set; }

		[TrimmedValueMaxLength(TractPropertyAccountMap.OldAccountNumberMaxLength)]
		public virtual string OldAccountNumber { get; set; }

		[TrimmedValueMaxLength(TractPropertyAccountMap.OldGeoNumberMaxLength)]
		public virtual string OldGeoNumber { get; set; }

		[TrimmedValueMaxLength(TractPropertyAccountMap.MigrationStatusMaxLength)]
		public virtual string MigrationStatus { get; set; }

        private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value) where T : class, ICanHaveNaturalKeys, ICanSetTractPropertyAccount
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.TractPropertyAccount = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.TractPropertyAccount = null);
		}

	    public virtual int? JudgmentFromYear()
	    {
	        var @case = Tract.Case;
            return !HasBeenDismissed && @case.SendLastActionBasedOnJudgmentType() && JudgmentTaxRecords.Count != 0 ? JudgmentTaxRecords.Min(x => x.TaxYear) : (int?)null;
	    }

        public virtual int? JudgmentToYear()
        {
            var @case = Tract.Case;
            return !HasBeenDismissed && @case.SendLastActionBasedOnJudgmentType() && JudgmentTaxRecords.Count != 0 ? JudgmentTaxRecords.Max(x => x.TaxYear) : (int?)null;
        }

        public virtual string GetLastActionCauseNumber()
        {
            return HasBeenDismissed ? null : Tract.GetLastActionCauseNumber();
        }

        public virtual DateTime? GetLastActionJudgmentDate()
        {
            return HasBeenDismissed ? null : Tract.GetLastActionJudgmentDate();
        }
	}
}