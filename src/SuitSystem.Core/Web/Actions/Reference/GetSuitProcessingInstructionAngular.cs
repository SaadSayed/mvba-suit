using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetSuitProcessingInstructionAngular : RequestHandler<GetSuitProcessingInstructionAngular.Request, SuitProcessingInstructionAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitProcessingInstructionAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitProcessingInstructionAngularModel Edit(Jurisdiction jurisdiction, string countyKey)
        {
            var county = jurisdiction.FilingCounties.FirstOrDefault(x => x.Key == countyKey) ?? jurisdiction.County;
            var jurisdictionInstruction = _mediator.TryGetSuitProcessingInstruction(jurisdiction.Key);
            var countyInstruction = _mediator.TryGetSuitProcessingInstruction(county.Key);

            var suitProcessingInstructionModel = new SuitProcessingInstructionAngularModel
            {
                Jurisdiction = _mediator.Send(new GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.Request(jurisdiction, false)).Result,
                County = _mediator.Send(new GetCountiesDropDownList.Request(county)).Result,
                CountyName = county.Name,
                CountySeat = county.CountySeat,
                DisplayCountyNumber = county.DisplayCountyNumber,
                SuitContactOffice = jurisdiction.SuitContactOffice is null ? null : _mediator.Send(new ConvertToOfficeAngularModel.Request(jurisdiction.SuitContactOffice)).Result,
                SigningAttorney = _mediator.Send(new ConvertToAttorneyAngularModel.Request(jurisdiction.SigningAttorney)).Result,
                SecondaryAttorney = _mediator.Send(new ConvertToAttorneyAngularModel.Request(jurisdiction.SecondaryAttorney)).Result,
                LegalAssistant = jurisdiction.LegalAssistant?.Name,
                FilingCounties = jurisdiction.FilingCounties.Select(x => x.Name).OrderBy(x => x).ToList(),
                JurisdictionInstructions = jurisdictionInstruction?.Instructions,
                CountyInstructions = countyInstruction?.Instructions,
                MvbaOfficeForSuitLetters = jurisdiction.LetterheadOffice is null ? null : _mediator.Send(new ConvertToOfficeAngularModel.Request(jurisdiction.LetterheadOffice)).Result,
                MvbaContactForSuitLetters = jurisdiction.MvbaContactPerson,
                ContactAngularPhoneForSuitLetters = _mediator.Send(new ConvertToAngularPhoneModel.Request(jurisdiction.SuitAlternatePhone)).Result,
                NumberOfDaysToPostDateLetters = jurisdiction.NumberOfDaysToPostDateLetters,
                TacLetterCopies = jurisdiction.TacLetterCopies,
                ListPendensOnAllCases = jurisdiction.GenerateLisPendens,
                TacPetitionCopy = jurisdiction.TacPetitionCopy,
                CoverLetterToTac = jurisdiction.CoverLetterToTac,
                SendIntervenorPetition = jurisdiction.SendIntervenorPetition,
                ServiceOfficer = county.ServiceOfficer.OrDefault().Description,
                NumberOfCitations = county.NumberOfCitations,
                MvbaProvidesPostageOnCitationsForServiceOutsideTheCounty = county.OutOfCountyPostage,
                MvbaProvidesPostageOnCitationsForCertifiedMailServiceWithinTexas = county.CertifiedMailInStatePostage,
                MvbaProvidesPostageOnCitationsForCertifiedMailServiceOutsideTexas = county.CertifiedMailOutOfStatePostage,
                CtaTaxSchedule = jurisdiction.CreateTaxSchedule,
                TaxMasterName = county.TaxMasterName,
                TaxMasterTitle = county.TaxMasterTitle,
                SalesOfficer = county.SalesOfficer.OrDefault().Description
            };

            return suitProcessingInstructionModel;
        }

        protected override SuitProcessingInstructionAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SuitProcessingInstructionAngularModel
                {
                    Alert = alert
                };
            }

            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.JurisdictionKey); // checked
            return Edit(jurisdiction, request.CountyKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitProcessingInstructionAngularModel>
        {
            public Request(string jurisdictionKey, string countyKey)
            {
                JurisdictionKey = jurisdictionKey;
                CountyKey = countyKey;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string JurisdictionKey { get; }
            [TsNull, CanBeNull, ValidationType(typeof(County), FieldValidationType.DomainTypeKey)]
            public string CountyKey { get; }
        }
    }
}