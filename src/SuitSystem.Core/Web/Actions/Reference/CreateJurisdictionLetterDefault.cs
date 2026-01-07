using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateJurisdictionLetterDefault : RequestHandler<CreateJurisdictionLetterDefault.Request, ReactResponseModel<JurisdictionLetterDefaultModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateJurisdictionLetterDefault(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private ReactResponseModel<JurisdictionLetterDefaultModel> Create(RavenJurisdictionMassMailDefault jurisdictionMassMailDefault, RavenLetterTemplate letterTemplate)
        {
            var @default = _ravenDbRepository.Get<RavenJurisdictionLetterDefault>(RavenJurisdictionLetterDefault.CreateId(jurisdictionMassMailDefault.Id, letterTemplate.Id));
            if (!(@default is null))
            {
                return new ReactResponseModel<JurisdictionLetterDefaultModel>(null, Alert.Failure("A jurisdiction letter default for jurisdiction default " + jurisdictionMassMailDefault.Id +" and letter template " + letterTemplate.Id + " already exists."));
            }

            @default = new RavenJurisdictionLetterDefault
            {
                JurisdictionKey = jurisdictionMassMailDefault.GetControlNumber(),
                LetterTemplateId = letterTemplate.GetControlNumber()
            };

            var initial = _mediator.Send(new GetJurisdictionLetterDefaultInitialModel.Request(jurisdictionMassMailDefault.Id)).Result;
            if (!initial.Alert.IsSuccess())
            {
                return new ReactResponseModel<JurisdictionLetterDefaultModel>(null, initial.Alert);
            }

            // ReSharper disable once PossibleNullReferenceException
            if (string.IsNullOrEmpty(initial.Item.SelectedLetterPhoneNumber))
            {
                return new ReactResponseModel<JurisdictionLetterDefaultModel>(null, Alert.Failure("There is no Letter Phone on the Jurisdiction"));
            }
            if (string.IsNullOrEmpty(initial.Item.SelectedLetterheadAddress))
            {
                return new ReactResponseModel<JurisdictionLetterDefaultModel>(null, Alert.Failure("There is no Letterhead Address on the Jurisdiction"));
            }
            if (string.IsNullOrEmpty(initial.Item.SelectedReturnAddress))
            {
                return new ReactResponseModel<JurisdictionLetterDefaultModel>(null, Alert.Failure("There is no Return Address on the Jurisdiction"));
            }

            var populateAlert = _mediator.Send(new PopulateJurisdictionLetterDefault.Request(initial.Item, @default)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<JurisdictionLetterDefaultModel>(null, populateAlert);
            }

            _ravenDbSaveService.Save(@default);

            var model = _mediator.Send(new ConvertToJurisdictionLetterDefaultModel.Request(@default, jurisdictionMassMailDefault)).Result;
            return new ReactResponseModel<JurisdictionLetterDefaultModel>(model, Alert.Success("Jurisdiction Letter Default was created."));
        }


        protected override ReactResponseModel<JurisdictionLetterDefaultModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<JurisdictionLetterDefaultModel>(null, alert);
            }
            var jurisdictionMassMailDefault = _ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(request.JurisdictionDefaultId);
            if (jurisdictionMassMailDefault is null)
            {
                return new ReactResponseModel<JurisdictionLetterDefaultModel>(null, Alert.Failure("Could not find jurisdiction default '" + request.JurisdictionDefaultId + "'"));
            }
            var letterTemplate = _ravenDbRepository.Get<RavenLetterTemplate>(request.LetterTemplateId);
            if (letterTemplate is null)
            {
                return new ReactResponseModel<JurisdictionLetterDefaultModel>(null, Alert.Failure("Could not find letter template '" + request.LetterTemplateId + "'"));
            }
            return Create(jurisdictionMassMailDefault, letterTemplate);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<JurisdictionLetterDefaultModel>>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string JurisdictionDefaultId { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string LetterTemplateId { get; set; } = "";
        }
    }
}