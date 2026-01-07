using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class EditSettingHistory : RequestHandler<EditSettingHistory.Request, EntityHistoryModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public EditSettingHistory(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EntityHistoryModel Edit(Setting setting)
        {
            var filters = new List<EventCategoryType>
            {
                EventCategoryType.All
            };
            return new EntityHistoryModel
            {
                Details = setting.SearchName,
                EntityId = setting.Id,
                Filters = new List<EventCategoryType>
                {
                    EventCategoryType.SettingEvents,
                    EventCategoryType.Documents,
                    EventCategoryType.Comments,
                    EventCategoryType.All
                }
                    .Select(x => new KeyValue(x.Key, x.Description)
                    {
                        Selected = x.Key != EventCategoryType.All.Key
                    })
                    .ToList(),
                Events = _mediator.Send(new RollUpSettingHistoryEvents.Request(setting, filters)).Result
                    .SelectMany(x => _mediator.Send(new GetSettingEventModel.Request(x)).Result)
                    .ToList()
            };
        }

        protected override EntityHistoryModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new EntityHistoryModel
                {
                    Alert = alert
                };
            }

            var setting = _mediator.GetSetting(request.SettingId); // checked

            return Edit(setting);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EntityHistoryModel>
        {
            public Request([NotNull] string settingId)
            {
                SettingId = settingId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Setting))]
            public string SettingId { get; set; }
        }
    }
}