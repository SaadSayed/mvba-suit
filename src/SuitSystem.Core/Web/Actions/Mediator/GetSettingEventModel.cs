using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSettingEventModel : RequestHandler<GetSettingEventModel.Request, IEnumerable<EventListItemAngularModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly IHistoryUrlBuilder _urlBuilder;

        [DebuggerStepThrough]
        public GetSettingEventModel(
            IHistoryUrlBuilder urlBuilder,
            IRepository repository,
            IMediator mediator)
        {
            _urlBuilder = urlBuilder;
            _repository = repository;
            _mediator = mediator;
        }

        private IEnumerable<EventListItemAngularModel> GetRollupEvents(SettingEvent settingEvent)
        {
            return settingEvent.Setting.SettingHistory
                .Where(x => x.Event == settingEvent.Event && x.Document == settingEvent.Document)
                .OrderByDescending(x => x.EventDate)
                .ThenByDescending(x => x.CreateDate)
                .Select(x =>
                {
                    var createdBy = _mediator.Send(new ResolveUserAlias.Request(x.CreatedBy)).Result;
                    var @event = BuildDescription(x);

                    return new EventListItemAngularModel
                    {
                        EventDescription = @event.Description,
                        EventUrl = @event.Url,
                        EventDate = x.EventDate,
                        EventCategory = x.Event.EventCategory.Key,
                        CreateDate = x.CreateDate,
                        User = createdBy.DisplayName,
                        ParentKey = $"{settingEvent.Event.Key}_{settingEvent.Document.Key}"
                    };
                })
                .ToList();
        }

        private IEnumerable<EventListItemAngularModel> Get(SettingEvent settingEvent)
        {
            var createdBy = _mediator.Send(new ResolveUserAlias.Request(settingEvent.CreatedBy)).Result;
            var @event = BuildDescription(settingEvent);
            var settingEventModel = new EventListItemAngularModel
            {
                EventDescription = @event.Description,
                IsComment = @event.IsComment,
                EventUrl = @event.Url,
                Id = settingEvent.Id,
                EventDate = settingEvent.EventDate,
                CreateDate = settingEvent.CreateDate,
                User = createdBy.DisplayName,
                EventCategory = settingEvent.Event.EventCategory.Key,
                RollUp = settingEvent.Details == CaseEventToEventDescriptionModel.Rollup,
                RollUpKey = $"{settingEvent.Event.Key}_{settingEvent.Document.Key}",
                Show = true
            };
            if (@event.IsComment)
            {
                settingEventModel.Comment = settingEvent.Details;
            }

            var list = new List<EventListItemAngularModel>
            {
                settingEventModel
            };
            if (!settingEventModel.RollUp)
            {
                return list;
            }

            list.AddRange(GetRollupEvents(settingEvent));
            return list;
        }

        private EventDescriptionModelForAngular BuildDescription(SettingEvent settingEvent)
        {
            if (string.IsNullOrEmpty(settingEvent.Details) || settingEvent.Details == CaseEventToEventDescriptionModel.Rollup)
            {
                return settingEvent.Document == DocumentType.None ? new EventDescriptionModelForAngular(settingEvent.Event.Description) : new EventDescriptionModelForAngular(settingEvent.Event.GetSettingEventDescription(settingEvent.Document.Description));
            }

            if (settingEvent.Event == SettingEventType.DocumentCreated)
            {
                if (settingEvent.Document.Category == DocumentCategory.NoticeOfTrial)
                {
                    return new EventDescriptionModelForAngular(GetSettingDocumentEventWithUrl(settingEvent, "Case/Details/"));
                }

                return settingEvent.Document.Category == DocumentCategory.Judgments
                    ? new EventDescriptionModelForAngular(GetSettingDocumentEventWithUrl(settingEvent, "Case/Details/"))
                    : new EventDescriptionModelForAngular(settingEvent.Event.GetSettingEventDescription(settingEvent.Document.Description));
            }

            if (settingEvent.Event.IsCaseEvent)
            {
                return new EventDescriptionModelForAngular(GetSettingEventWithUrl(settingEvent, "Case/Details/"));
            }

            if (settingEvent.Event == SettingEventType.Comment)
            {
                return GetComment(settingEvent);
            }

            return new EventDescriptionModelForAngular($"{settingEvent.Event.GetSettingEventDescription(settingEvent.Event.Description)}");
        }

        private EventDescriptionModelForAngular GetComment(SettingEvent settingEvent)
        {
            if (_mediator.Send(new CurrentUserCanChangeCommentCreatedBy.Request(settingEvent.CreatedBy)).Result)
            {
                return new EventDescriptionModelForAngular(settingEvent.Id.ToString(), $"Comment: {settingEvent.Details}")
                {
                    IsComment = true
                };
            }

            return new EventDescriptionModelForAngular($"Comment: {settingEvent.Details}");
        }

        private string GetSettingDocumentEventWithUrl(SettingEvent settingEvent, string url)
        {
            return settingEvent.ReferenceId.HasValue && _repository.Exists<Case>(settingEvent.ReferenceId.Value)
                ? _urlBuilder.GetHistoryEventUrl(url, settingEvent.ReferenceId.Value, $"{settingEvent.Event.GetSettingEventDescription(settingEvent.Document.Description)} for {settingEvent.Details}")
                : settingEvent.Event.GetSettingEventDescription(settingEvent.Document.Description) + " for " + settingEvent.Details + " (" + DomainEntityUIDescription.GetFor(typeof(Case)) + " has since been deleted)";
        }

        private string GetSettingEventWithUrl(SettingEvent settingEvent, string url)
        {
            if (settingEvent.ReferenceId.HasValue && _repository.Exists<Case>(settingEvent.ReferenceId.Value))
            {
                return _urlBuilder.GetHistoryEventUrl(url, settingEvent.ReferenceId.Value, settingEvent.Event.GetSettingEventDescription(settingEvent.Details));
            }

            return settingEvent.Event.GetSettingEventDescription(settingEvent.Details) + " (" + DomainEntityUIDescription.GetFor(typeof(Case)) + " has since been deleted)";
        }

        protected override IEnumerable<EventListItemAngularModel> Handle(Request request)
        {
            return Get(request.SettingEvent);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<EventListItemAngularModel>>
        {
            public Request(SettingEvent settingEvent)
            {
                SettingEvent = settingEvent;
            }

            public SettingEvent SettingEvent { get; }
        }
    }
}