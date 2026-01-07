using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Converters;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSuitCaseDefendantModel : RequestHandler<ConvertToSuitCaseDefendantModel.Request, DefendantAngularModel>
    {
        private readonly IDropDownListValueService _dropDownListValueService;
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSuitCaseDefendantModel(
            IMediator mediator,
            IDropDownListValueService dropDownListValueService,
            IValidationService validationService)
        {
            _mediator = mediator;
            _dropDownListValueService = dropDownListValueService;
            _validationService = validationService;
        }

        private DefendantAngularModel Convert(RavenSuitCaseDefendant defendant, RavenSuitCase suitCase)
        {
            var defendantModel = GetBaseModel(defendant, suitCase);
            defendantModel.Id = defendant.DefendantId;
            defendantModel.DisplayOrderNumber = defendant.DisplayOrderNumber;
            defendantModel.Name = defendant.Name;
            defendantModel.Alias = defendant.Alias;
            defendantModel.Information = defendant.Information;
            defendantModel.LienReference = defendant.LienReference;
            defendantModel.ServiceParty = defendant.ServiceParty;
            defendantModel.SpecialInstructions = defendant.SpecialInstructions;
            defendantModel.HasSpecialInstructions = !string.IsNullOrEmpty(defendant.SpecialInstructions);
            defendantModel.GivenName = defendant.GivenName;
            defendantModel.MiddleName = defendant.MiddleName;
            defendantModel.Surname = defendant.Surname;
            defendantModel.NameSuffix = defendant.NameSuffix;
            defendantModel.MailingAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(defendant.MailingAddress)).Result;
            defendantModel.ServiceAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(defendant.ServiceAddress)).Result;
            defendantModel.Phone = _mediator.Send(new ConvertToAngularPhoneModel.Request(defendant.Phone)).Result;
            defendantModel.IsDeactivated = defendant.Inactive || suitCase.Inactive;
            defendantModel.IsCaseDeactivated = suitCase.Inactive;
            defendantModel.CanBeDeleted = _mediator.Send(new GetRavenCaseCanBeDeleted.Request(suitCase)).Result;
            defendantModel.ServiceEmail = defendant.ServiceEmail;

            var defendantsWithSameStatus = _mediator.Send(new GetSuitCaseActiveDefendantsOrderedByDisplayOrderNumber.Request(suitCase)).Result.Where(x => x.Inactive == defendant.Inactive).ToArray();
            var previous = defendantsWithSameStatus.Previous(defendant, defendant);
            var next = defendantsWithSameStatus.Next(defendant, defendant);
            defendantModel.Previous = new PreviousNext(previous.DefendantId, previous.Name, previous.DisplayOrderNumber < defendant.DisplayOrderNumber && previous.Inactive == defendant.Inactive);
            defendantModel.Next = new PreviousNext(next.DefendantId, next.Name, next.DisplayOrderNumber > defendant.DisplayOrderNumber && next.Inactive == defendant.Inactive);

            var answers = suitCase.Answers.Where(x => x.DefendantIds.Contains(defendant.DefendantId));
            defendantModel.Answers = answers
                .Select(GetAnswerListItemModel)
                .ToList();

            defendantModel.CitationHistory = defendant.CitationHistory
                .OrderByDescending(x => x.CitationDate).Select(GetCitationListItemModel).ToList();

            var userCache = _mediator.CreateUserCache();

            defendantModel.CommentHistory = suitCase.CaseHistory
                .Where(x => x.ReferenceId.HasValue && x.ReferenceId.Value == defendant.DefendantId && SuitCaseEventType.GetFor(x.EventType) == SuitCaseEventType.DefendantComment)
                .OrderByDescending(x => x.CreateDate)
                .Select(x => GetEventListItemModel(x, userCache))
                .ToList();

            defendantModel.DefendantTracts = GetDefendantTracts(defendant, suitCase);
            defendantModel.HasMailingAddress = defendant.MailingAddress?.IsValid() ?? false;
            defendantModel.Rules = SetDefendantRules(defendant.DefendantType, defendant.Capacity, defendant.ServiceType);
            return defendantModel;
        }

        private EventListItemAngularModel GetEventListItemModel(RavenSuitCaseHistory x, UserCache userCache)
        {
            return new EventListItemAngularModel
            {
                Id = x.CaseHistoryId,
                CreateDate = x.CreateDate,
                EventDescription = x.Details,
                CanEdit = _mediator.Send(new CurrentUserCanChangeCommentCreatedBy.Request(userCache.Get(x.CreatedByUserId))).Result,
                User = userCache.Get(x.CreatedByUserId).DisplayName
            };
        }

        private static AnswerListItemModel GetAnswerListItemModel(RavenSuitDefendantAnswer x)
        {
            return new AnswerListItemModel
            {
                Id = x.AnswerId.ToString(),
                AnswerType = x.AnswerType.OrDefault().Description,
                AnswerDate = x.AnswerDate
            };
        }

        private CitationListItemModel GetCitationListItemModel(RavenSuitDefendantCitation x)
        {
            var newspaper = x.NewspaperId > 0 ? _mediator.GetNewspaper(x.NewspaperId) : null;
            var serviceType = x.ServiceType.Description + (x.ServiceType == ServiceType.CitationByPublication && !(newspaper is null) ? " in the " + newspaper.Name : "");
            var model = new CitationListItemModel
            {
                Id = x.CitationId.ToString(),
                CitationDate = x.CitationDate,
                ServiceType = serviceType,
                ServiceAddress = x.ServiceAddress,
                Outcome = x.Outcome is null ? "" : x.Outcome.Description,
                OutcomeDate = x.OutcomeDate,
                Comments = x.Comments
            };
            return model;
        }

        private DefendantAngularModel Convert(RavenSuitCase suitCase)
        {
            var defendantModel = GetBaseModel(new RavenSuitCaseDefendant(), suitCase);
            defendantModel.DisplayOrderNumber = (suitCase.GetActiveDefendants().OrderByDescending(x => x.DisplayOrderNumber).FirstOrDefault()?.DisplayOrderNumber ?? 0) + 1;
            defendantModel.MailingAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(new AddressWithCountryAndCounty())).Result;
            defendantModel.ServiceAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(new AddressWithCountryAndCounty())).Result;
            defendantModel.IsDeactivated = suitCase.Inactive;
            defendantModel.IsCaseDeactivated = suitCase.Inactive;
            defendantModel.CanBeDeleted = false;
            defendantModel.HasMailingAddress = false;
            defendantModel.Rules = SetDefendantRules(SuitDefendantType.GetFor(defendantModel.DefendantType.SelectedValue?.Key),
                Capacity.GetFor(defendantModel.Capacity.SelectedValue?.Key),
                ServiceType.GetFor(defendantModel.ServiceType.SelectedValue?.Key));
            return defendantModel;
        }

        private DefendantAngularModel Convert(Defendant defendant)
        {
            var suitCase = _mediator.ToRavenSuitCase(defendant.Case);
            var ravenDefendant = _mediator.Send(new ConvertDomainDefendantToRavenSuitCaseDefendant.Request(defendant)).Result;
            return Convert(ravenDefendant, suitCase);
        }

        public static DefendantRules SetDefendantRules(SuitDefendantType defendantType, Capacity capacity, ServiceType serviceType)
        {
            return new DefendantRules
            {
                HasCorporateInformation = !(defendantType == SuitDefendantType.Individual) && !(defendantType == SuitDefendantType.FederalGovernment) && !(defendantType == SuitDefendantType.GenericBusiness) && !(defendantType == SuitDefendantType.StateOfTexas),
                IsFederalGovernment = defendantType == SuitDefendantType.FederalGovernment,
                IsLienholder = capacity == Capacity.Lienholder || capacity == Capacity.JudgmentLienholder,
                IsIndividual = defendantType == SuitDefendantType.Individual,
                IsSecretaryOfState = serviceType == ServiceType.SecretaryOfState
            };
        }

        private DefendantAngularModel GetBaseModel(RavenSuitCaseDefendant defendant, RavenSuitCase suitCase)
        {
            var businessStateKey = State.GetNonNullKey(defendant.BusinessState);
            businessStateKey = string.IsNullOrEmpty(businessStateKey) ? "" : businessStateKey;

            var businessState = State.GetFor(businessStateKey);
            var defendantModel = new DefendantAngularModel
            {
                BusinessIncorporationState = new SemanticDropDownListModel
                {
                    SelectedValue = businessState is null ? null : GetStateDropDownListForCountryAngular.GetItem(businessState),
                    Values = _mediator.GetStatesForCountriesOrderedByDisplayOrderNumber(Country.UnitedStates, Country.Other, Country.Unknown).Select(GetStateDropDownListForCountryAngular.GetItem).ToList()
                },
                BusinessStatus = _mediator.Send(new GetBusinessStatusesDropDownList.Request(defendant.BusinessStatus.OrDefault())).Result,
                Capacity = _mediator.Send(new GetCapacitiesDropDownList.Request(defendant.Capacity.OrDefault())).Result,
                CommonDefendant = new DropDownListModel
                {
                    Values = GetCommonDefendantsOrderedByDescription().Where(x => x.Capacity.ShouldBeAvailableForThisCase(suitCase)).Select(x => new KeyValue(x.Id, x.Key, x.Description)).ToList()
                },
                CommonServiceParty = new DropDownListModel
                {
                    Values = _dropDownListValueService.GetCommonServicePartiesOrderedByDescription().Select(x => new KeyValue(x.Id, x.Key, x.Description)).ToList()
                },
                DefendantType = _mediator.Send(new GetSuitDefendantTypesDropDownList.Request(defendant.DefendantType.OrDefault())).Result,
                ServicePartyType = _mediator.Send(new GetServicePartyTypesDropDownList.Request(defendant.ServicePartyType.OrDefault())).Result,
                ServiceType = _mediator.Send(new GetServiceTypesDropDownList.Request(defendant.ServiceType.OrDefault())).Result,
                SecretaryOfStateType = _mediator.Send(new GetSecretaryOfStateTypesDropDownList.Request(defendant.SecretaryOfStateType.OrDefault())).Result,
                DefendantTracts = GetDefendantTracts(defendant, suitCase),
                CaseId = suitCase.CaseId,
                CaseControlNumber = suitCase.ControlNumber,
                CaseNumber = suitCase.GetCaseNumber(),
                CaseDetails = suitCase.GetCaseDetails()
            };
            var validations = _validationService.For<Defendant, DefendantAngularModel>().GetValidations(defendantModel);
            defendantModel.Validation = new ValidationModel(validations);

            return defendantModel;
        }

        private static List<KeyValue> GetDefendantTracts(RavenSuitCaseDefendant defendant, RavenSuitCase suitCase)
        {
            var suitActiveTracts = suitCase
                .GetActiveTracts()
                .OrderBy(x => x.DisplayOrderNumber)
                .ToList();
            var defendantActiveTracts = defendant.GetActiveTracts()
                .Select(x => x.TractId)
                .ToHashSet();
            var defendantTracts = suitActiveTracts
                .Select(x => new KeyValue(x.TractId, $"Tract {x.DisplayOrderNumber}: {x.AccountNumber} - {x.LegalDescription}")
                {
                    Selected = defendant.DefendantId == 0 || defendantActiveTracts.Contains(x.TractId)
                })
                .ToList();
            return defendantTracts;
        }

        private IOrderedEnumerable<CommonDefendantForDropDownList> GetCommonDefendantsOrderedByDescription()
        {
            return _mediator.GetAllCommonDefendantsForDropDownList()
                .OrderBy(y => y.Description);
        }

        protected override DefendantAngularModel Handle(Request request)
        {
            return !(request.Defendant is null)
                ? Convert(request.Defendant)
                : !(request.RavenSuitDefendant is null)
                    ? Convert(request.RavenSuitDefendant, request.RavenSuitCase)
                    : Convert(request.RavenSuitCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DefendantAngularModel>
        {
            public Request(Defendant defendant)
            {
                Defendant = defendant;
            }

            public Request(RavenSuitCase ravenSuitCase)
            {
                RavenSuitCase = ravenSuitCase;
            }

            public Request(RavenSuitCaseDefendant ravenSuitDefendant, RavenSuitCase ravenSuitCase)
            {
                RavenSuitDefendant = ravenSuitDefendant;
                RavenSuitCase = ravenSuitCase;
            }

            public Defendant Defendant { get; }
            public RavenSuitCaseDefendant RavenSuitDefendant { get; }
            public RavenSuitCase RavenSuitCase { get; }
        }
    }
}