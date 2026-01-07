using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetLetterTemplate : RequestHandler<GetLetterTemplate.Request, ReactResponseModel<LetterTemplateModel>>
    {
        private readonly IMediator _mediator;

        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetLetterTemplate(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private ReactResponseModel<LetterTemplateModel> Get(RavenLetterTemplate letterTemplate)
        {
            var letterTemplateModel = _mediator.Send(new ConvertToLetterTemplateModel.Request(letterTemplate)).Result;
            return new ReactResponseModel<LetterTemplateModel>
            {
                Item = letterTemplateModel
            };
        }

        protected override ReactResponseModel<LetterTemplateModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<LetterTemplateModel>(null, alert);
            }
            var letterTemplate = _ravenDbRepository.Get<RavenLetterTemplate>(request.LetterTemplateId);
            if (letterTemplate is null)
            {
                return new ReactResponseModel<LetterTemplateModel> { Alert = Alert.GetIdInvalidForTypeAlert<RavenLetterTemplate>(request.LetterTemplateId) };
            }
            return Get(letterTemplate);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<LetterTemplateModel>>
        {
            public Request(string letterTemplateId)
            {
                LetterTemplateId = letterTemplateId;
            }

            [TsNotNull, NotNull]
            public string LetterTemplateId { get; }
        }
    }
}