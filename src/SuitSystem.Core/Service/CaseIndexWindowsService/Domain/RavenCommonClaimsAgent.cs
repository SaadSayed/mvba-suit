using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
    [DomainEntityUIDescription("Common Claims Agent")]
    [RavenDbCollectionName("BankruptcyClaimAgent")]
    public class RavenCommonClaimsAgent : IHaveStringId
    {
        [NotNull]
        [RequiresNonNullValueForPersistence]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string AgentName { get; set; } = null;
        [CanBeNull]
        public RavenUsAddress MailingAddress { get; set; }
        [CanBeNull]
        public RavenUsAddress ShippingAddress { get; set; }
        [CanBeNull]
        public RavenPhone Phone { get; set; }
        [CanBeNull]
        public string Website { get; set; }
        public bool Inactive { get; set; }
        public string Id => ControlNumber.ToFullyQualifiedRavenDbId<RavenCommonClaimsAgent>();
        [NotNull]
        [RequiresNonNullValueForPersistence]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string ControlNumber { get; set; } = null;
    }
}