using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class AddSettingsToMyWorkingSetsAngular : RequestHandler<AddSettingsToMyWorkingSetsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddSettingsToMyWorkingSetsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Add(List<Setting> settings)
        {
            var results = Notification.Empty;
            foreach (var setting in settings)
            {
                var workingSet = _mediator.Send(new CreateWorkingSet.Request(setting, setting.SearchName)).Result;
                var alert = _mediator.SaveToSqlServer(workingSet);
                if (!alert.IsSuccess())
                {
                    results.Add(alert.ToNotification());
                }
            }

            var message = settings.Count > 1 ? "Settings were successfully added to your working sets" : "Setting was successfully added to your working sets";
            return results.IsValid ? Alert.Success(message) : Alert.Failure($"Failed to add some settings to your working set: {results}");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var settings = new List<Setting>();
            foreach (var settingId in request.ItemIds)
            {
                var setting = _mediator.GetSetting(settingId); // checked
                settings.Add(setting);
            }

            return Add(settings);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Setting)), ValidationFieldLabel("Setting")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}