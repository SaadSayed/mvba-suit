using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class DatabaseScript : DomainEntity<DatabaseScript>
	{
		public virtual DateTime DateExecuted { get; set; }
		[TrimmedValueMaxLength(DatabaseScriptMap.FileNameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
		public virtual string FileName { get; set; } = ""; // not null in db
        [TrimmedValueMaxLength(DatabaseScriptMap.HashMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual string Hash { get; set; } = ""; // not null in db
	}
}