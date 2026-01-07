using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainPartyToRavenSuitParty : RequestHandler<ConvertDomainPartyToRavenSuitParty.Request, RavenSuitParty>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertDomainPartyToRavenSuitParty(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RavenSuitParty Convert(Party source)
        {
            // ReSharper disable UseObjectOrCollectionInitializer
            var party = new RavenSuitParty();
            party.PartyId = source.Id;
            party.AttachedServiceParty = source.AttachedServiceParty;
            party.ClientSubjurisdictionKey = source.ClientSubjurisdiction?.Key;
            party.ClientType = source.ClientType.Key;
            party.DisplayOrderNumber = source.DisplayOrderNumber;
            party.CoPlaintiffId = source.CoPlaintiff?.Id;
            party.EFileTexasGuid = source.EFileTexasGuid;
            party.ExternalAttorney = _mediator.Send(new TryConvertDomainNonMvbaAttorneyToRavenNonMvbaAttorney.Request(source.ExternalAttorney)).Result;
            party.Inactive = source.Inactive;
            party.Name = source.Name;
            party.PartyType = source.PartyType.Key;
            party.TractIds = source.Tracts.OrderBy(x => x.Id).Select(x => x.Id).ToArray();
            // ReSharper restore UseObjectOrCollectionInitializer
            return party;
        }

        protected override RavenSuitParty Handle(Request request)
        {
            return Convert(request.Party);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenSuitParty>
        {
            public Request(Party party)
            {
                Party = party;
            }

            public Party Party { get; }
        }
    }
}