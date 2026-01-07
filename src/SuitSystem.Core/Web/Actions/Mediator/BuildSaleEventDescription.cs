using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class BuildSaleEventDescription : RequestHandler<BuildSaleEventDescription.Request, EventDescriptionModelForAngular>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly IHistoryUrlBuilder _urlBuilder;

        [System.Diagnostics.DebuggerStepThrough]
        public BuildSaleEventDescription(
            IRepository repository,
            IHistoryUrlBuilder urlBuilder,
            IMediator mediator)
        {
            _repository = repository;
            _urlBuilder = urlBuilder;
            _mediator = mediator;
        }

        private EventDescriptionModelForAngular Build(SaleEvent saleEvent)
        {
            if (string.IsNullOrEmpty(saleEvent.Details) || saleEvent.Details == CaseEventToEventDescriptionModel.Rollup)
            {
                return saleEvent.Document == DocumentType.None ? new EventDescriptionModelForAngular(saleEvent.Event.Description) : new EventDescriptionModelForAngular(saleEvent.Event.GetSaleEventDescription(saleEvent.Document.Description));
            }

            if (saleEvent.Event == SaleEventType.DocumentCreated)
            {
                if (saleEvent.Document == DocumentType.NoticeOfSaleCoverLetter)
                {
                    return new EventDescriptionModelForAngular(GetSaleDocumentEventWithDefendantsUrl(saleEvent, "Defendants/Edit/"));
                }

                if (saleEvent.Document == DocumentType.SheriffsDeed)
                {
                    return new EventDescriptionModelForAngular(GetSaleDocumentEventWithTractUrl(saleEvent, "Tract/Edit/"));
                }

                if (saleEvent.Document == DocumentType.SheriffsReturn || saleEvent.Document == DocumentType.OrderOfSale)
                {
                    return new EventDescriptionModelForAngular(GetSaleDocumentEventWithCaseUrl(saleEvent, "Case/Details/"));
                }

                return new EventDescriptionModelForAngular(saleEvent.Event.GetSaleEventDescription(saleEvent.Document.Description));
            }

            if (saleEvent.Event.IsTractEvent)
            {
                // ReSharper disable once PossibleInvalidOperationException
                return new EventDescriptionModelForAngular(GetSaleEventWithTractUrl(saleEvent, "Tract/Edit"));
            }

            if (saleEvent.Event == SaleEventType.Comment)
            {
                return GetComment(saleEvent);
            }

            return new EventDescriptionModelForAngular($"{saleEvent.Event.GetSaleEventDescription(saleEvent.Event.Description)}");
        }

        private EventDescriptionModelForAngular GetComment(SaleEvent saleEvent)
        {
            if (_mediator.Send(new CurrentUserCanChangeCommentCreatedBy.Request(saleEvent.CreatedBy)).Result)
            {
                return new EventDescriptionModelForAngular(saleEvent.Id.ToString(), $"Comment: {saleEvent.Details}")
                {
                    IsComment = true
                };
            }

            return new EventDescriptionModelForAngular($"Comment: {saleEvent.Details}");
        }

        private string GetSaleDocumentEventWithDefendantsUrl(SaleEvent saleEvent, string url)
        {
            return saleEvent.ReferenceId.HasValue && _repository.Exists<Defendant>(saleEvent.ReferenceId.Value)
                ? _urlBuilder.GetHistoryEventUrl(url, saleEvent.ReferenceId.Value, $"{saleEvent.Event.GetSaleEventDescription(saleEvent.Document.Description)} for {saleEvent.Details}")
                : saleEvent.Event.GetSaleEventDescription(saleEvent.Document.Description) + " for " + saleEvent.Details + " (" + DomainEntityUIDescription.GetFor(typeof(Defendant)) + " has since been deleted)";
        }
        private string GetSaleDocumentEventWithTractUrl(SaleEvent saleEvent, string url)
        {
            return saleEvent.ReferenceId.HasValue && _repository.Exists<Tract>(saleEvent.ReferenceId.Value)
                ? _urlBuilder.GetHistoryEventUrl(url, saleEvent.ReferenceId.Value, $"{saleEvent.Event.GetSaleEventDescription(saleEvent.Document.Description)} for {saleEvent.Details}")
                : saleEvent.Event.GetSaleEventDescription(saleEvent.Document.Description) + " for " + saleEvent.Details + " (" + DomainEntityUIDescription.GetFor(typeof(Tract)) + " has since been deleted)";
        }
        private string GetSaleDocumentEventWithCaseUrl(SaleEvent saleEvent, string url)
        {
            return saleEvent.ReferenceId.HasValue && _repository.Exists<Case>(saleEvent.ReferenceId.Value)
                ? _urlBuilder.GetHistoryEventUrl(url, saleEvent.ReferenceId.Value, $"{saleEvent.Event.GetSaleEventDescription(saleEvent.Document.Description)} for {saleEvent.Details}")
                : saleEvent.Event.GetSaleEventDescription(saleEvent.Document.Description) + " for " + saleEvent.Details + " (" + DomainEntityUIDescription.GetFor(typeof(Case)) + " has since been deleted)";
        }

        private string GetSaleEventWithTractUrl(SaleEvent saleEvent, string url)
        {
            return saleEvent.ReferenceId.HasValue && _repository.Exists<Tract>(saleEvent.ReferenceId.Value)
                ? DescriptionForExistingSaleEvent(saleEvent, url)
                : DescriptionForDeletedSaleEvent<Tract>(saleEvent);
        }

        private string DescriptionForExistingSaleEvent(SaleEvent saleEvent, string url)
        {
            var details = saleEvent.Event.GetSaleEventDescription(saleEvent.Details);
            if (saleEvent.ReferenceId.HasValue && !string.IsNullOrEmpty(saleEvent.Details))
            {
                var tract = _mediator.GetTract(saleEvent.ReferenceId.Value);
                if (saleEvent.Details != tract.AccountNumber)
                {
                    details = saleEvent.Details;
                }
            }

// ReSharper disable once PossibleInvalidOperationException
            return _urlBuilder.GetHistoryEventUrl(url, saleEvent.ReferenceId.Value, details);
        }

        private static string DescriptionForDeletedSaleEvent<TDomain>(SaleEvent saleEvent)
            where TDomain : DomainEntity<TDomain>
        {
            return saleEvent.Event.GetSaleEventDescription(saleEvent.Details) + " (" + DomainEntityUIDescription.GetFor(typeof(TDomain)) + " has since been deleted)";
        }

        protected override EventDescriptionModelForAngular Handle(Request request)
        {
            return Build(request.SaleEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EventDescriptionModelForAngular>

        {
            public Request(SaleEvent saleEvent)
            {
                SaleEvent = saleEvent;
            }

            public SaleEvent SaleEvent { get; }
        }
    }
}