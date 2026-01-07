using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class RollUpSettingHistoryEvents : RequestHandler<RollUpSettingHistoryEvents.Request, IEnumerable<SettingEvent>>
    {
        private static IEnumerable<SettingEvent> RollUp(Setting setting, ICollection<EventCategoryType> filters)
        {
            var settingEvents = filters.Contains(EventCategoryType.All) ? setting.SettingHistory : setting.SettingHistory.Where(settingEvent => filters.Contains(settingEvent.Event.EventCategory)).ToList();
            if (filters.Contains(EventCategoryType.Documents) || filters.Contains(EventCategoryType.All) || filters.Contains(EventCategoryType.SettingEvents))
            {
                var documentEvents = settingEvents.Where(x => x.Event == SettingEventType.DocumentCreated).GroupBy(x => x.Document).Select(x =>
                {
                    if (x.Count() == 1)
                    {
                        return x.First();
                    }

                    var lastDocument = x.OrderByDescending(y => y.EventDate).ThenByDescending(y => y.CreateDate).First();
                    return new SettingEvent
                    {
                        Event = SettingEventType.DocumentCreated,
                        Document = x.Key,
                        Details = CaseEventToEventDescriptionModel.Rollup,
                        EventDate = lastDocument.EventDate,
                        Setting = lastDocument.Setting,
                        CreateDate = lastDocument.CreateDate,
                        CreatedBy = lastDocument.CreatedBy
                    };
                });
                var caseEvents = settingEvents.Where(x => x.Event.IsCaseEvent).GroupBy(x => x.Event).Select(x =>
                {
                    if (x.Count() == 1)
                    {
                        return x.First();
                    }

                    var lastEvent = x.OrderByDescending(y => y.EventDate).ThenByDescending(y => y.CreateDate).First();
                    return new SettingEvent
                    {
                        Event = lastEvent.Event,
                        Document = DocumentType.None,
                        Details = CaseEventToEventDescriptionModel.Rollup,
                        EventDate = lastEvent.EventDate,
                        Setting = lastEvent.Setting,
                        CreateDate = lastEvent.CreateDate,
                        CreatedBy = lastEvent.CreatedBy
                    };
                });
                settingEvents = settingEvents.Where(x => x.Event != SettingEventType.DocumentCreated && !x.Event.IsCaseEvent).Concat(documentEvents).Concat(caseEvents).OrderByDescending(x => x.EventDate).ThenByDescending(y => y.CreateDate).ToList();
            }

            return settingEvents;
        }

        protected override IEnumerable<SettingEvent> Handle(Request request)
        {
            return RollUp(request.Setting, request.Filters);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<SettingEvent>>
        {
            public Request(Setting setting, List<EventCategoryType> filters)
            {
                Setting = setting;
                Filters = filters;
            }

            public Setting Setting { get; }
            public List<EventCategoryType> Filters { get; }
        }
    }
}