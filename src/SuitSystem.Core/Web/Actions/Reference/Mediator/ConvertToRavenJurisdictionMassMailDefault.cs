using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToRavenJurisdictionMassMailDefault : RequestHandler<ConvertToRavenJurisdictionMassMailDefault.Request, RavenJurisdictionMassMailDefault>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToRavenJurisdictionMassMailDefault(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private RavenJurisdictionMassMailDefault Convert(IHaveMassMailDefaults source)
        {
            var jurisdictionMassMailDefault = _ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(source.JurisdictionKey) ?? new RavenJurisdictionMassMailDefault
            {
                JurisdictionKey = source.JurisdictionKey
            };
            _mediator.Send(new PopulateJurisdictionMassMailDefault.Request(source, jurisdictionMassMailDefault)).Wait();
            return jurisdictionMassMailDefault;
        }

        protected override RavenJurisdictionMassMailDefault Handle(Request request)
        {
            return Convert(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenJurisdictionMassMailDefault>
        {
            public Request(IHaveMassMailDefaults model)
            {
                Model = model;
            }

            public IHaveMassMailDefaults Model { get; }
        }
    }
}