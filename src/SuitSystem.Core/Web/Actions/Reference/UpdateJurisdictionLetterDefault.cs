using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateJurisdictionLetterDefault : RequestHandler<UpdateJurisdictionLetterDefault.Request, ReactResponseModel<JurisdictionLetterDefaultModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateJurisdictionLetterDefault(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private ReactResponseModel<JurisdictionLetterDefaultModel> Update(RavenJurisdictionLetterDefault @default, IHavePopulateJurisdictionLetterDefaultFields request)
        {
            
            var populateAlert = _mediator.Send(new PopulateJurisdictionLetterDefault.Request(request, @default)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<JurisdictionLetterDefaultModel>(null, populateAlert);
            }

            _ravenDbSaveService.Save(@default);

            var jurisdictionMassMailDefault = _ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(@default.JurisdictionKey);
            var model = _mediator.Send(new ConvertToJurisdictionLetterDefaultModel.Request(@default, jurisdictionMassMailDefault)).Result;
            return new ReactResponseModel<JurisdictionLetterDefaultModel>(model, Alert.Success("Jurisdiction Letter Default was updated."));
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
                return new ReactResponseModel<JurisdictionLetterDefaultModel>(null, Alert.Failure("Could not find jurisdiction letter default with id: " + request.Id));
            }
            return Update(@default, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<JurisdictionLetterDefaultModel>>, IHavePopulateJurisdictionLetterDefaultFields
        {
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";

            // selections must match the values in the radio list options
            [TsNull]
            public string SelectedReturnAddress { get; set; } // Type Key 
            [TsNull]
            public string SelectedLetterheadAddress { get; set; }
            [TsNull]
            public string SelectedLetterPhoneNumber { get; set; }

            // Selected text fields
            public bool UsePaymentInformation { get; set; }
            public bool UseElectronicPayment { get; set; }
            public bool UsePayInPerson { get; set; }
            public bool UseSpecialParagraph1 { get; set; }
            public bool UseSpecialParagraph2 { get; set; }
            public bool UsePaymentInformationSpanish { get; set; }
            public bool UseElectronicPaymentSpanish { get; set; }
            public bool UsePayInPersonSpanish { get; set; }
            public bool UseSpecialParagraph1Spanish { get; set; }
            public bool UseSpecialParagraph2Spanish { get; set; }

            // Processing Defaults
            [TsNull]
            public string NumberOfMonths { get; set; }
            [TsNull]
            public string MinimumTaxAmount { get; set; }
        }
    }
}