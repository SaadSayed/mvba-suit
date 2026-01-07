using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class NormalizeSettingCaseDisplayOrderNumbersAngular : RequestHandler<NormalizeSettingCaseDisplayOrderNumbersAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public NormalizeSettingCaseDisplayOrderNumbersAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Normalize(Setting setting, IReadOnlyCollection<int> ids)
        {
            if (setting.GetActiveOrderedCases().Count() != ids.Count)
            {
                return Alert.Failure("One or more cases have been added or removed from the working set. Please refresh the page before you change the order of cases.");
            }

            _mediator.Send(new UpdateWorkingSetDisplayOrderNumbers.Request(setting.WorkingSetType, setting, ids)).Wait();

            var notification = _mediator.SaveToSqlServer(setting);
            return notification.ToAlert("Successfully ordered the cases in the setting.");
        }

        protected override Alert Handle(Request request)
        {
            // http://localhost:8060/#/setting/224239015/sort
            // click one of the buttons like ^ on 2nd item
            // it seems ui sends null in place of the *first* item
            // but FieldValidation complains about the null SettingCase id

            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var setting = _mediator.GetSetting(request.Id); // checked

            var ids = new List<int>();
            foreach (var id in request.SortOrder)
            {
                var settingCase = _mediator.GetSettingCase(id); // checked
                ids.Add(settingCase.Id);
            }
            return Normalize(setting, ids);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Setting))]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(SettingCase)), ValidationFieldLabel("Setting Case")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> SortOrder { get; set; } = new List<string>();
        }
    }
}