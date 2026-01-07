using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToPartyModel : RequestHandler<ConvertToPartyModel.Request, SuitCasePartyModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToPartyModel(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private SuitCasePartyModel Convert(Party source)
        {
            var @case = source.Case;
            var model = Initialize(@case, source.PartyType);
            model.Id = source.Id.ToString();
            model.PartyType.SelectedKey = source.PartyType.Key;
            model.SelectedPartyType = source.PartyType.Description;
            model.CanChangePartyType = (source.Id != 0 && source.PartyType == SuitCaseEntityType.Plaintiff) || source.PartyType == SuitCaseEntityType.Intervenor;
            model.IsCaseDeactivated = source.Case.Inactive;
            model.IsDeactivated = source.Inactive || model.IsCaseDeactivated;
            model.CanBeDeleted = !model.IsDeactivated;
            if (source.PartyType == SuitCaseEntityType.Intervenor && source.Case.SuitType == SuitType.Suit)
            {
                model.InterventionDate = source.InterventionDate;
                model.InterventionWasFiled = source.InterventionWasFiled;
                model.ShowInterventionDate = true;
            }

            if (source.ClientType == ClientType.MvbaClient)
            {
                model.MvbaClient.SelectedValue = new KeyValue((source.ClientSubjurisdiction?.Id ?? 0).ToString(), source.ClientSubjurisdiction?.ContractLongName);
                model.Name = model.MvbaClient.SelectedValue.Description;
                model.CollectingFor = _mediator.Send(new BuildCollectingForDescriptionForWeb.Request(source)).Result.CollectingFor;
                model.ShowCollectingFor = true;
            }
            else
            {
                model.MvbaClient.SelectedValue = new KeyValue(ClientType.NonMvbaClient.Key, ClientType.NonMvbaClient.Description);
                model.Name = source.Name;
                var attorney = source.ExternalAttorney;
                if (!(attorney is null))
                {
                    model.Attorney.Name = attorney.Name;
                    model.Attorney.SearchName = attorney.Name;
                    model.Attorney.FirmName = attorney.FirmName;
                    model.Attorney.SearchBarNumber = attorney.BarNumber;
                    model.Attorney.BarNumber = attorney.BarNumber;
                    model.Attorney.Email = attorney.EmailAddress;
                    model.Attorney.Address = _mediator.Send(new ConvertToAngularUsAddressModel.Request(attorney.Address)).Result;
                    model.Attorney.Phone = _mediator.Send(new ConvertToAngularPhoneModel.Request(attorney.Phone)).Result;
                    model.Attorney.Fax = _mediator.Send(new ConvertToAngularPhoneModel.Request(attorney.Fax)).Result;
                    model.Attorney.EFileTexasServiceContactGuid = attorney.EFileTexasServiceContactGuid;
                    model.Attorney.EFileTexasServiceContactEmail = attorney.EFileTexasServiceContactEmail;
                    model.Attorney.EFileTexasServiceContactLastUpdated = attorney.EFileTexasServiceContactLastUpdated;
                    model.Attorney.IsDeactivated = model.IsDeactivated;
                }
                else
                {
                    model.Attorney = new AttorneyAngularModel
                    {
                        IsDeactivated = model.IsDeactivated
                    };
                }
            }

            var activeParties = (source.PartyType == SuitCaseEntityType.Plaintiff ? @case.Plaintiffs : @case.Intervenors).Where(x => !x.Inactive).ToArray();
            var previous = activeParties.Previous(source, source);
            var next = activeParties.Next(source, source);
            model.Previous = new PreviousNext(previous.Id, previous.Name, previous.DisplayOrderNumber < source.DisplayOrderNumber && previous.Inactive == source.Inactive);
            model.Next = new PreviousNext(next.Id, next.Name, next.DisplayOrderNumber > source.DisplayOrderNumber && next.Inactive == source.Inactive);

            return model;
        }

        private SuitCasePartyModel Convert(Case @case, SuitCaseEntityType partyType)
        {
            return Initialize(@case, partyType);
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private SuitCasePartyModel Initialize(Case @case, SuitCaseEntityType partyType)
        {
            var allActiveClientSubjurisdictionsForTheJurisdictionsInTheCase = _mediator.Send(new GetAllActiveClientSubjurisdictionsForTheJurisdictionsInTheCase.Request(@case)).Result.OrderBy(x => x.Key).Select(x => new KeyValue(x.Value, x.Key)).ToList();
            allActiveClientSubjurisdictionsForTheJurisdictionsInTheCase.Add(new KeyValue(ClientType.NonMvbaClient.Key, ClientType.NonMvbaClient.Description));
            var filingCounty = @case.FilingCounty?.Id > 0 ? _mediator.GetCounty(@case.FilingCounty.Id) : new County();
            var model = new SuitCasePartyModel
            {
                CaseId = @case.Id.ToString(),
                CaseDetails = @case.GetCaseDetails(),
                SelectedPartyType = partyType.Description,
                Attorney = new AttorneyAngularModel
                {
                    Address = _mediator.Send(new ConvertToAngularUsAddressModel.Request((Address)null)).Result
                },
                MvbaClient = new DropDownListModel
                {
                    SelectedValue = new KeyValue(ClientType.NonMvbaClient.Key, ClientType.NonMvbaClient.Description),
                    Values = allActiveClientSubjurisdictionsForTheJurisdictionsInTheCase
                },
                PartyType = _mediator.Send(new GetSuitPartyTypesRadioButtonList.Request(partyType)).Result,
                EFilingEnabledForCaseCounty = filingCounty.EFilingLinkEnabled,
                IsDeactivated = @case.Inactive
            };
            var attorneyValidations = _validationService.For<NonMvbaAttorney, AttorneyAngularModel>().GetValidations(model.Attorney);
            model.Attorney.Validation = new ValidationModel(attorneyValidations);

            var partyValidations = _validationService.For<Party, SuitCasePartyModel>().GetValidations(model);
            model.Validation = new ValidationModel(partyValidations);

            return model;
        }

        protected override SuitCasePartyModel Handle(Request request)
        {
            if (!(request.Party is null))
            {
                return Convert(request.Party);
            }

            return Convert(request.Case, request.PartyType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCasePartyModel>
        {
            public Request(Party party)
            {
                Party = party;
            }

            public Request(Case @case, SuitCaseEntityType partyType)
            {
                Case = @case;
                PartyType = partyType;
            }

            public Case Case { get; }
            public SuitCaseEntityType PartyType { get; }
            public Party Party { get; }
        }
    }
}