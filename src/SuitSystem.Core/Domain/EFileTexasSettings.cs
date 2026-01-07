using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
    [UsedImplicitly]
    public class EFileTexasSettings : DomainEntity<EFileTexasSettings>
    {
	    [TrimmedValueMaxLength(EFileTexasSettingsMap.PaymentAccountGuidMaxLength)]
        [CanBeNull]
		public virtual string PaymentAccountGuid { get; set; }
        public virtual int StateCourtId { get; set; }
        public virtual bool CountyConfiguration { get; set; }
        public virtual int CountyId { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual EFilingApi EFilingApi { get; set; } = null; // not null in the db
    }
}