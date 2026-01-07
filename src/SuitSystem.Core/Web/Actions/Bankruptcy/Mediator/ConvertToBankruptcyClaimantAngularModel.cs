using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyClaimantAngularModel : RequestHandler<ConvertToBankruptcyClaimantAngularModel.Request, BankruptcyClaimantAngularModel>
    {
        private readonly IDropDownListValueService _dropDownListValueService;
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyClaimantAngularModel(
            IDropDownListValueService dropDownListValueService,
            IRepository repository,
            IMediator mediator)
        {
            _dropDownListValueService = dropDownListValueService;
            _repository = repository;
            _mediator = mediator;
        }

        private BankruptcyClaimantAngularModel Convert(Claimant claimant)
        {
            var bankruptcyCase = claimant.BankruptcyCase;
            var claimantModel = new BankruptcyClaimantAngularModel
            {
                Id = claimant.Id,
                BankruptcyCaseId = bankruptcyCase.Id,
                JurisdictionName = claimant.Jurisdiction.ContractSortName,
                IsFullClaimant = claimant.IsFullClaimant,
                ClientNoticeStatus = _mediator.Send(new GetClientNoticeStatusTypesDropDownList.Request(claimant.ClientNoticeStatus)).Result,
                IsDeactivated = claimant.Inactive,
                CanBeDeleted = !claimant.BankruptcyClaims.Any(),
                BankruptcyEvents = _repository.GetAll(new GetBankruptcyCaseEventsByCase(bankruptcyCase))
                    .Where(x => x.Event == BankruptcyCaseEventType.ClaimantEvent && x.ReferenceId == claimant.Id)
                    .Select(GetBankruptcyClaimsEventHistoryModel)
                    .ToList(),
                BankruptcyClaims = (from item in claimant.BankruptcyClaims.Select(x => x.Claimant).Distinct()
                    let claimsForClaimant = item.BankruptcyClaims.Where(x => x.Claimant == item).GroupBy(x => x.BankruptcyCaseEvent).ToList()
                    from claimForClaimant in claimsForClaimant
                    select GetBankruptcyClaimModel(item, claimForClaimant))
                    .ToList()
            };

            var claimants = bankruptcyCase.ActiveClaimants.ToArray();
            var previous = claimants.Previous(claimant, claimant);
            var next = claimants.Next(claimant, claimant);
            claimantModel.Previous = new PreviousNext(previous.Id, previous.Name, previous.DisplayOrderNumber < claimant.DisplayOrderNumber && previous.Inactive == claimant.Inactive);
            claimantModel.Next = new PreviousNext(next.Id, next.Name, next.DisplayOrderNumber > claimant.DisplayOrderNumber && next.Inactive == claimant.Inactive);

            return claimantModel;
        }

        private BankruptcyClaimAngularModel GetBankruptcyClaimModel(Claimant item, IGrouping<BankruptcyCaseEvent, BankruptcyClaim> claimForClaimant)
        {
            var model = new BankruptcyClaimAngularModel();
            model.Claimant = item.Name;
            model.BankruptcyPropertyAccountNumber = claimForClaimant.Select(x => x.BankruptcyPropertyAccount.AccountNumber).ToList().CombineAsEnglishSentence();
            model.BaseTax = claimForClaimant.Sum(x => x.BaseTax).FormatAsDollarValue();
            model.TotalDue = claimForClaimant.Sum(x => x.TotalDue).FormatAsDollarValue();
            model.YearsDue = _mediator.CombineYearRanges(claimForClaimant.Select(x => x.YearsDue).Where(x => !string.IsNullOrEmpty(x)).Distinct());
            model.EstimatedYears = claimForClaimant.All(x => string.IsNullOrEmpty(x.EstimatedYears)) ? "" : _mediator.CombineYearRanges(claimForClaimant.Where(x => !string.IsNullOrEmpty(x.EstimatedYears)).Select(x => x.EstimatedYears).Distinct().OrderBy(x => x));
            model.BankruptcyCaseEventDetails = claimForClaimant.Key.Event.GetBankruptcyCaseEventDescription(claimForClaimant.Key);
            model.ClaimCreateDate = claimForClaimant.Key.CreateDate.DisplayAs_9_23_1976();
            return model;
        }

        private BankruptcyClaimsEventHistoryAngularModel GetBankruptcyClaimsEventHistoryModel(BankruptcyCaseEvent x)
        {
            return new BankruptcyClaimsEventHistoryAngularModel
            {
                CreateDate = x.CreateDate.DisplayAs_9_23_1976(),
                EventDate = x.EventDate.DisplayAs_9_23_1976(),
                User = _mediator.Send(new ResolveUserAlias.Request(x.CreatedBy)).Result.DisplayName,
                CanEditEvent = CanEditEvent(x),
                EventDescription = x.Details,
                Id = x.Id
            };
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private BankruptcyClaimantAngularModel Convert(BankruptcyCase bankruptcyCase)
        {
            var model = new BankruptcyClaimantAngularModel
            {
                BankruptcyCaseId = bankruptcyCase.Id,
                IsFullClaimant = false,
                County = new MultiSelectModel
                {
                    Values = _dropDownListValueService.GetFilingCountiesForAllActiveTaxCollectionJurisdictionsOrderedByName()
                        .Select(x => new KeyValue(x.Id, x.Name)
                        {
                            Selected = true
                        })
                        .ToList()
                }
            };
            return model;
        }

        private bool CanEditEvent(BankruptcyCaseEvent bankruptcyCaseEvent)
        {
            return _mediator.Send(new CurrentUserCanChangeCommentCreatedBy.Request(bankruptcyCaseEvent.CreatedBy)).Result;
        }

        protected override BankruptcyClaimantAngularModel Handle(Request request)
        {
            return !(request.BankruptcyCase is null)
                ? Convert(request.BankruptcyCase)
                : Convert(request.Claimant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyClaimantAngularModel>
        {
            public Request(BankruptcyCase bankruptcyCase)
            {
                BankruptcyCase = bankruptcyCase;
            }

            public Request(Claimant claimant)
            {
                Claimant = claimant;
            }

            public BankruptcyCase BankruptcyCase { get; }
            public Claimant Claimant { get; }
        }
    }
}