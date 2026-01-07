using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Bankruptcy PACER Name Correction")]
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class BankruptcyPacerNameCorrection : DomainEntity<BankruptcyPacerNameCorrection>
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
    {
        [RequiresNonNullValueForPersistence]
        [NaturalKey]
        [TrimmedValueMaxLength(BankruptcyPacerNameCorrectionMap.CorrectedNameMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string CorrectedName { get; set; } = null; // not null in the db
		[RequiresNonNullValueForPersistence]
		[NaturalKey]
		[TrimmedValueMaxLength(BankruptcyPacerNameCorrectionMap.PacerNameMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string PacerName { get; set; } = null; // not null in the db
	}
}