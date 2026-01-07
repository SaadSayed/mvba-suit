using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetJurisdictionDefault : RequestHandler<GetJurisdictionDefault.Request, ReactResponseModel<JurisdictionDefaultModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetJurisdictionDefault(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private ReactResponseModel<JurisdictionDefaultModel> Get(Jurisdiction jurisdiction)
        {
            var ravenJurisdictionMassMailDefault = _ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            var model = _mediator.Send(new ConvertToJurisdictionDefaultModel.Request(jurisdiction, ravenJurisdictionMassMailDefault)).Result;
            return new ReactResponseModel<JurisdictionDefaultModel>(model, Alert.Empty());
        }

        protected override ReactResponseModel<JurisdictionDefaultModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<JurisdictionDefaultModel>(null, alert);
            }

            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.IdOrKey); // checked

            return Get(jurisdiction);
        }

        [ExportTsInterface, TsIgnoreBase, System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<JurisdictionDefaultModel>>
        {
            public Request(string idOrKey)
            {
                IdOrKey = idOrKey;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeIdOrKey)]
            public string IdOrKey { get; }
        }
    }
}