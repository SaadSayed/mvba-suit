using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
    [DomainEntityUIDescription("User Preference")]
    [RavenDbCollectionName("UserPreference")]
    public class RavenUserPreference : IHaveStringId
    {
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string ControlNumber { get; set; } = null;
        public string Id => ControlNumber.ToFullyQualifiedRavenDbId<RavenUserPreference>();
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public IList<string> SettingIds { get; set; } = null;
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string DomainId { get; set; } = null;
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string User { get; set; } = null;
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