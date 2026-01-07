using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetSuitProcessingInstructionReact : RequestHandler<GetSuitProcessingInstructionReact.Request, ReactResponseModel<SuitProcessingInstructionReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitProcessingInstructionReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitProcessingInstructionReactModel Get(Jurisdiction jurisdiction, County county)
        {
            var jurisdictionInstruction = _mediator.TryGetSuitProcessingInstruction(jurisdiction.Key);
            var countyInstruction = _mediator.TryGetSuitProcessingInstruction(county.Key);

            var suitProcessingInstructionModel = new SuitProcessingInstructionReactModel
            {
                Jurisdiction = new KeyAndDescriptionReactModel(jurisdiction),
                County = new KeyAndDescriptionReactModel(county),
                CountySeat = county.CountySeat ?? "",
                DisplayCountyNumber = county.DisplayCountyNumber,
                SuitContactOffice = jurisdiction.SuitContactOffice is null ? new OfficeReactModel() : _mediator.Send(new ConvertToOfficeReactModel.Request(jurisdiction.SuitContactOffice)).Result,
                SigningAttorney = new KeyAndDescriptionReactModel(jurisdiction.SigningAttorney),
                SecondaryAttorney = new KeyAndDescriptionReactModel(jurisdiction.SecondaryAttorney),
                LegalAssistant = new KeyAndDescriptionReactModel(jurisdiction.LegalAssistant),
                FilingCounties = jurisdiction.FilingCounties.OrderBy(x => x.Name).Select(x=>new KeyAndDescriptionReactModel(x)).ToList(),
                JurisdictionInstructions = jurisdictionInstruction?.Instructions ?? "",
                CountyInstructions = countyInstruction?.Instructions ?? "",
                MvbaOfficeForSuitLetters = jurisdiction.LetterheadOffice is null ? new OfficeReactModel() : _mediator.Send(new ConvertToOfficeReactModel.Request(jurisdiction.LetterheadOffice)).Result,
                MvbaContactForSuitLetters = jurisdiction.MvbaContactPerson ?? "",
                ContactPhoneForSuitLetters = _mediator.Send(new ConvertToReactPhoneModel.Request(jurisdiction.SuitAlternatePhone)).Result,
                NumberOfDaysToPostDateLetters = jurisdiction.NumberOfDaysToPostDateLetters.ToString(),
                TacLetterCopies = jurisdiction.TacLetterCopies,
                LisPendensOnAllCases = jurisdiction.GenerateLisPendens,
                TacPetitionCopy = jurisdiction.TacPetitionCopy,
                CoverLetterToTac = jurisdiction.CoverLetterToTac,
                SendIntervenorPetition = jurisdiction.SendIntervenorPetition,
                ServiceOfficer = new KeyAndDescriptionReactModel(county.ServiceOfficer.OrDefault()),
                NumberOfCitations = county.NumberOfCitations.ToString(),
                MvbaProvidesPostageOnCitationsForServiceOutsideTheCounty = county.OutOfCountyPostage,
                MvbaProvidesPostageOnCitationsForCertifiedMailServiceWithinTexas = county.CertifiedMailInStatePostage,
                MvbaProvidesPostageOnCitationsForCertifiedMailServiceOutsideTexas = county.CertifiedMailOutOfStatePostage,
                CtaTaxSchedule = jurisdiction.CreateTaxSchedule,
                TaxMasterName = county.TaxMasterName,
                TaxMasterTitle = county.TaxMasterTitle,
                SalesOfficer = new KeyAndDescriptionReactModel(county.SalesOfficer.OrDefault())
            };

            return suitProcessingInstructionModel;
        }

        protected override ReactResponseModel<SuitProcessingInstructionReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<SuitProcessingInstructionReactModel>
                {
                    Alert = alert
                };
            }

            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.JurisdictionKey); // checked
            var county = jurisdiction.FilingCounties.FirstOrDefault(x => x.Key == request.CountyKey);
            if (county is null && jurisdiction.County.Key == request.CountyKey)
            {
                county = jurisdiction.County;
            }
            if (county is null)
            {
                return new ReactResponseModel<SuitProcessingInstructionReactModel>
                {
                    Alert = Alert.Failure("Jurisdiction " + request.JurisdictionKey + " is not linked to county " + request.CountyKey)
                };
            }

            return new ReactResponseModel<SuitProcessingInstructionReactModel>(Get(jurisdiction, county), Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<SuitProcessingInstructionReactModel>>
        {
            public Request()
            {
                // for json
            }

            public Request(Jurisdiction jurisdiction)
            {
                JurisdictionKey = jurisdiction.Key;
                CountyKey = jurisdiction.County.Key;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string JurisdictionKey { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(County), FieldValidationType.DomainTypeKey)]
            public string CountyKey { get; set; }
        }
    }
}