using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class EFileTexasFilingComponentConfiguration : DomainEntity<EFileTexasFilingComponentConfiguration>, ICanSetEFileTexasFilingCode
    {
        [NaturalKey]
        [TrimmedValueMaxLength(EFileTexasFilingComponentConfigurationMap.CodeMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Code { get; set; } = null; // not null in the db
        [NaturalKey]
        [TrimmedValueMaxLength(EFileTexasFilingComponentConfigurationMap.NameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in the db
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual EFileTexasFilingCodeConfiguration EFileTexasFilingCodeConfiguration { get; set; } = null; // not null in the db
    }
}