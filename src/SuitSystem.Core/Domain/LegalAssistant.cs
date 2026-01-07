using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Legal Assistant")]
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class LegalAssistant : KeyEntity<LegalAssistant>
	{
		public virtual bool Active { get; set; }
        [NaturalKey]
        [TrimmedValueMaxLength(LegalAssistantMap.NameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in the db
		[TrimmedValueMaxLength(LegalAssistantMap.SignatureMaxLength)]
        [CanBeNull]
		public virtual string Signature { get; set; }
        [CanBeNull]
        public virtual Phone Phone { get; set; }
		[RequiresNonNullValueForPersistence]
		[CanBeNull] // Breckley McBride
        public virtual Office Office { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public override string Key { get; set; } = null; // not null in the db
        [NaturalKey]
		[TrimmedValueMaxLength(LegalAssistantMap.LoginNameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string LoginName { get; set; } = null; // not null in the db
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		[TrimmedValueMaxLength(LegalAssistantMap.AliasMaxLength)]
        [CanBeNull]
        public virtual string Alias { get; set; }
		public virtual int EnterpriseId { get; set; }

	}
}