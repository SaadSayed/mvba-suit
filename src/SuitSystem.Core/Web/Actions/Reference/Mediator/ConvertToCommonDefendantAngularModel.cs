using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToCommonDefendantAngularModel : RequestHandler<ConvertToCommonDefendantAngularModel.Request, CommonDefendantAngularModel>
    {
        private readonly IDropDownListValueService _dropDownListValueService;
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToCommonDefendantAngularModel(
            IDropDownListValueService dropDownListValueService,
            IMediator mediator,
            IValidationService validationService)
        {
            _dropDownListValueService = dropDownListValueService;
            _mediator = mediator;
            _validationService = validationService;
        }

        private CommonDefendantAngularModel Convert(CommonDefendant source)
        {
            // these source fields could be null due to coming from SetupCommonDefendantModel
            var defendantType = source.DefendantType ?? SuitDefendantType.GetDefault();
            var capacity = source.Capacity ?? Capacity.Lienholder;
            var serviceType = source.ServiceType ?? ServiceType.GetDefault();
            var servicePartyType = source.ServicePartyType ?? ServicePartyType.GetDefault();
            var secretaryOfStateType = source.SecretaryOfStateType ?? SecretaryOfStateType.GetDefault();
            var businessStatus = source.BusinessStatus ?? BusinessStatus.GetDefault();
            var businessState = source.BusinessState;

            var commonDefendantModel = new CommonDefendantAngularModel
            {
                Id = source.Id,
                Name = source.Name,
                Description = source.Description,
                Alias = source.Alias,
                Information = source.Information,
                LienReference = source.LienReference,
                SpecialInstructions = source.SpecialInstructions,
                DefendantType = _mediator.Send(new GetSuitDefendantTypesDropDownList.Request(defendantType)).Result,
                Capacity = _mediator.Send(new GetCapacitiesDropDownList.Request(capacity)).Result,
                BusinessStatus = _mediator.Send(new GetBusinessStatusesDropDownList.Request(businessStatus)).Result,
                BusinessIncorporationState = new SemanticDropDownListModel
                {
                    Values = _mediator.GetStatesForCountriesOrderedByDisplayOrderNumber(Country.UnitedStates, Country.Other, Country.Unknown)
                        .Select(GetStateDropDownListForCountryAngular.GetItem).ToList(),
                    SelectedValue = GetStateDropDownListForCountryAngular.GetItem(businessState.OrDefault())
                },
                ServiceType = _mediator.Send(new GetServiceTypesDropDownList.Request(serviceType)).Result,
                ServicePartyType = _mediator.Send(new GetServicePartyTypesDropDownList.Request(servicePartyType)).Result,
                CommonServiceParty = new DropDownListModel
                {
                    Values = _dropDownListValueService.GetCommonServicePartiesOrderedByDescription().Select(x => new KeyValue(x.Id, x.Key, x.Description)).ToList(),
                    SelectedValue = source.CommonServiceParty is null ? new KeyValue() : new KeyValue(source.CommonServiceParty.Id, source.CommonServiceParty.Description)
                },
                ServiceParty = source.ServiceParty,
                SecretaryOfStateType = _mediator.Send(new GetSecretaryOfStateTypesDropDownList.Request(secretaryOfStateType)).Result,
                MailingAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(source.MailingAddress)).Result,
                Phone = _mediator.Send(new ConvertToAngularPhoneModel.Request(source.Phone)).Result,
                ServiceAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(source.ServiceAddress)).Result,
                HasMailingAddress = !(source.MailingAddress?.CountryType?.CountryCode is null),
                Rules = new DefendantRules
                {
                    HasCorporateInformation = !(defendantType == SuitDefendantType.Individual) && !(defendantType == SuitDefendantType.FederalGovernment) && !(defendantType == SuitDefendantType.GenericBusiness) && !(defendantType == SuitDefendantType.StateOfTexas),
                    IsFederalGovernment = defendantType == SuitDefendantType.FederalGovernment,
                    IsLienholder = capacity == Capacity.Lienholder || capacity == Capacity.JudgmentLienholder,
                    IsIndividual = defendantType == SuitDefendantType.Individual,
                    IsSecretaryOfState = serviceType == ServiceType.SecretaryOfState
                },
                CanDownloadLabel = (source.MailingAddress ?? source.ServiceAddress).CanPrintLabel()
            };
            var validations = _validationService.For<CommonDefendant, CommonDefendantAngularModel>().GetValidations(commonDefendantModel);
            commonDefendantModel.Validation = new ValidationModel(validations);
            return commonDefendantModel;
        }

        protected override CommonDefendantAngularModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonDefendantAngularModel>
        {
            public Request(CommonDefendant source)
            {
                Source = source;
            }

            public CommonDefendant Source { get; }
        }
    }
}