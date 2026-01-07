using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Common Co-Plaintiff")]
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class CommonCoPlaintiff : DomainEntity<CommonCoPlaintiff>
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
	{
        [CanBeNull]
		private IList<CommonCoPlaintiffAmountType> _amountTypes;
        [CanBeNull]
        private IList<County> _counties;
        [CanBeNull]
        private IPersistentList<CommonCoPlaintiffAmountType> _wrappedAmountTypes;
        [CanBeNull]
        private IPersistentList<County> _wrappedCounties;

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Address Address { get; set; } = null; // not null in the db
        [NotNull]
		public virtual IList<CommonCoPlaintiffAmountType> AmountTypes => (_wrappedAmountTypes ?? (_wrappedAmountTypes = SetupBeforeAndAfterActions(_amountTypes)))
			.SetInternalList(_amountTypes = _amountTypes ?? new List<CommonCoPlaintiffAmountType>());
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual CoPlaintiffType CoPlaintiffType { get; set; } = null; // not null in the db
		[TrimmedValueMaxLength(CommonCoPlaintiffMap.ContactPersonNameMaxLength)]
        [CanBeNull]
		public virtual string ContactPersonName { get; set; }
		[TrimmedValueMaxLength(CommonCoPlaintiffMap.ContactPersonTitleMaxLength)]
        [CanBeNull]
        public virtual string ContactPersonTitle { get; set; }
        [NotNull]
		public virtual IList<County> Counties => (_wrappedCounties ?? (_wrappedCounties = _counties.SetupManyToManyBeforeAndAfterActions()))
			.SetInternalList(_counties = _counties ?? new List<County>());
		public virtual bool IncludeInJudgment { get; set; }

		public virtual bool IncludeInLetters { get; set; }
		public virtual bool IncludeInPetition { get; set; }
        [TrimmedValueMaxLength(CommonCoPlaintiffMap.JudgmentLanguageMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual string JudgmentLanguage { get; set; } = ""; // not null in the db
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(CommonCoPlaintiffMap.NameMaxLength)]
        [NotNull]
        public virtual string Name { get; set; } = ""; // not null in the db
        [TrimmedValueMaxLength(CommonCoPlaintiffMap.PetitionLanguageMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual string PetitionLanguage { get; set; } = ""; // not null in the db
        [CanBeNull]
		public virtual ScheduleDisplayType ScheduleDisplayType { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual bool Inactive { get; set; }

		private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value) where T : class, ICanHaveNaturalKeys, ICanSetCommonCoPlaintiff
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.CommonCoPlaintiff = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.CommonCoPlaintiff = null);
		}
	}
}