using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	[RavenDbCollectionName("Form")]
	public class RavenForm : IHaveStringId
    {
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(400)]
        [TrimmedValueMinLength(1)]
        [NotNull]
        public string Name { get; set; } = "";
        [CanBeNull]
		public string FileName { get; set; }
		[TrimmedValueMaxLength(5000)]
		public string Description { get; set; }
		[RequiresNonNullValueForPersistence]
		public int Attorney { get; set; }
		public bool Inactive { get; set; }

		public int CreatedBy { get; set; }
		public DateTime CreateDate { get; set; }
		public int UpdatedBy { get; set; }
		public DateTime? UpdateDate { get; set; }
		public string Id { get; set; } = "";
        public string FormId { get; set; }
	}
}