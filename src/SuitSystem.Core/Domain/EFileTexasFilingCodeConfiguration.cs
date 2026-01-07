using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class EFileTexasFilingCodeConfiguration : DomainEntity<EFileTexasFilingCodeConfiguration>, ICanSetStateCourt, ICanSetCounty, ICanSetLegalDocument
	{
        [CanBeNull]
		private IList<EFileTexasFilingComponentConfiguration> _eFileTexasFilingComponents;
        [CanBeNull]
        private IPersistentList<EFileTexasFilingComponentConfiguration> _wrappedEFileTexasFilingComponents;

        [NaturalKey]
        [TrimmedValueMaxLength(EFileTexasFilingCodeConfigurationMap.CodeMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Code { get; set; } = null; // not null in the db

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual EFileTexasFilingType FilingType { get; set; } = null;  // not null in the db

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual LegalDocument LegalDocument { get; set; } = null; // not null in the db

		[TrimmedValueMaxLength(EFileTexasFilingCodeConfigurationMap.EFileTexasDocumentTypeCodeMaxLength)]
        [CanBeNull]
		public virtual string EFileTexasDocumentTypeCode { get; set; }
		[TrimmedValueMaxLength(EFileTexasFilingCodeConfigurationMap.EFileTexasDocumentTypeNameMaxLength)]
        [CanBeNull]
        public virtual string EFileTexasDocumentTypeName { get; set; }

        [NaturalKey]
        [TrimmedValueMaxLength(EFileTexasFilingCodeConfigurationMap.NameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in the db

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual EFileTexasConfigurationType CaseType { get; set; } = null; // not null in the db

		[NaturalKey]
        [CanBeNull]
		public virtual StateCourt StateCourt { get; set; }		
		
		[NaturalKey]
        [CanBeNull]
		public virtual County County { get; set; }

        [NotNull]
		public virtual IList<EFileTexasFilingComponentConfiguration> EFileTexasFilingComponents => (_wrappedEFileTexasFilingComponents ?? (_wrappedEFileTexasFilingComponents = SetupBeforeAndAfterActions(_eFileTexasFilingComponents)))
			.SetInternalList(_eFileTexasFilingComponents = _eFileTexasFilingComponents ?? new List<EFileTexasFilingComponentConfiguration>());

		private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value) where T : class, ICanHaveNaturalKeys, ICanSetEFileTexasFilingCode
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.EFileTexasFilingCodeConfiguration = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.EFileTexasFilingCodeConfiguration = null);
		}
	}
}