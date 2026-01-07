using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetJurisdictionLetterDefault : RequestHandler<GetJurisdictionLetterDefault.Request, ReactResponseModel<JurisdictionLetterDefaultModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetJurisdictionLetterDefault(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private ReactResponseModel<JurisdictionLetterDefaultModel> Delete(RavenJurisdictionLetterDefault @default)
        {
            var ravenJurisdictionMassMailDefault = _ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(@default.JurisdictionKey);
            var model = _mediator.Send(new ConvertToJurisdictionLetterDefaultModel.Request(@default, ravenJurisdictionMassMailDefault)).Result;
            return new ReactResponseModel<JurisdictionLetterDefaultModel>(model, Alert.Empty());
        }

        protected override ReactResponseModel<JurisdictionLetterDefaultModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<JurisdictionLetterDefaultModel>(null, alert);
            }
            var @default = _ravenDbRepository.Get<RavenJurisdictionLetterDefault>(request.Id);
            if (@default is null)
            {
                return new ReactResponseModel<JurisdictionLetterDefaultModel>(null, Alert.GetIdInvalidForTypeAlert<RavenJurisdictionLetterDefault>(request.Id));
            }
            return Delete(@default);
        }

        [ExportTsInterface, TsIgnoreBase, System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<JurisdictionLetterDefaultModel>>
        {
            public Request(string id)
            {
                Id = id;
            }

            [TsNotNull, NotNull]
            public string Id { get; }
        }
    }
}