using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Service.Uploads;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
    [DomainEntityUIDescription("Comment")]
    [RavenDbCollectionName("DomainEntityComment")]
    public class RavenDomainEntityComment : IHaveStringId
    {
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string ControlNumber { get; set; } = null;
        public string Id => ControlNumber.ToFullyQualifiedRavenDbId<RavenDomainEntityComment>();
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string Text { get; set; } = null;
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string DomainId { get; set; } = null;
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public IList<KeyAndDescription> ClientContext { get; set; } = new List<KeyAndDescription>();
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string CreatedBy { get; set; } = null;
        public DateTime CreateDate { get; set; }
        [CanBeNull]
        public string DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        [CanBeNull]
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        [CanBeNull]
        public string UpdateId { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string Status { get; set; } = null;
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string Type { get; set; } = null;

        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string Version { get; set; } = null;
    }
}