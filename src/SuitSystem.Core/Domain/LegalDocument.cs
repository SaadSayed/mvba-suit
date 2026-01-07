using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
    [DomainEntityUIDescription("Legal Document")]
    // ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
    public class LegalDocument : DomainEntity<LegalDocument>, IDisplayOrder
    {
        [UsedImplicitly]
        [CanBeNull]
        private IList<EFileTexasFilingCodeConfiguration> _filingCodeConfigurations;
        [UsedImplicitly]
        [CanBeNull]
        private IPersistentList<EFileTexasFilingCodeConfiguration> _wrappedFilingCodeConfigurations;

        [TrimmedValueMaxLength(LegalDocumentMap.BaseFileNameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NaturalKey]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string BaseFileName { get; set; } = null; // not null in the db
        [NaturalKey]
		[RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual DocumentType DocumentType { get; set; } = null; // not null in the db

        [NotNull]
        public virtual IList<EFileTexasFilingCodeConfiguration> FilingCodeConfigurations => (_wrappedFilingCodeConfigurations ?? (_wrappedFilingCodeConfigurations = SetupBeforeAndAfterActions(_filingCodeConfigurations)))
	        .SetInternalList(_filingCodeConfigurations = _filingCodeConfigurations ?? new List<EFileTexasFilingCodeConfiguration>());

        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual EFileTexasFilingType FilingType { get; set; } = EFileTexasFilingType.None; // not null in the db
        [NaturalKey]
        public virtual bool Inactive { get; set; }
        public virtual bool IsBankruptcyCaseType { get; set; }

        public virtual bool IsSuitCaseType { get; set; }
        public virtual bool IsTaxWarrantCaseType { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(LegalDocumentMap.NameMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in the db

        public virtual int DisplayOrderNumber { get; set; }

        private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value)
            where T : class, ICanHaveNaturalKeys, ICanSetLegalDocument
        {
            return value.SetupBeforeAndAfterActions(x =>
            {
                x.LegalDocument = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.LegalDocument = null);
        }

        public virtual bool ShouldBeDisplayed(bool haveSuitCaseType, bool haveTaxWarrantCaseType)
        {
            if (IsSuitCaseType && haveSuitCaseType)
            {
                return true;
            }
            if (IsTaxWarrantCaseType && haveTaxWarrantCaseType)
            {
                return true;
            }
            return false;
        }
    }
}