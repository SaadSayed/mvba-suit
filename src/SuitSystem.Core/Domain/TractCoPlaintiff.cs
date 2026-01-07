using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Co-Plaintiff")]
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class TractCoPlaintiff : DomainEntity<TractCoPlaintiff>, ICanSetTract
	{
        [CanBeNull]
		private IList<TractCoPlaintiffAmount> _tractCoPlaintiffAmounts;
        [CanBeNull]
        private IPersistentList<TractCoPlaintiffAmount> _wrappedTractCoPlaintiffAmounts;
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(TractCoPlaintiffMap.AccountNumberMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string AccountNumber { get; set; } = null; // not null in the db

		[NaturalKey]
		[RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual CommonCoPlaintiff CommonCoPlaintiff { get; set; } = null; // not null in the db

        [NotNull]
		public virtual IList<TractCoPlaintiffAmount> TractCoPlaintiffAmounts => (_wrappedTractCoPlaintiffAmounts ?? (_wrappedTractCoPlaintiffAmounts = SetupBeforeAndAfterActions(_tractCoPlaintiffAmounts)))
			.SetInternalList(_tractCoPlaintiffAmounts = _tractCoPlaintiffAmounts ?? new List<TractCoPlaintiffAmount>());
		[NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Tract Tract { get; set; } = null; // not null in the db

        private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value) where T : class, ICanHaveNaturalKeys, ICanSetTractCoPlaintiff
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.TractCoPlaintiff = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.TractCoPlaintiff = null);
		}
	}
}