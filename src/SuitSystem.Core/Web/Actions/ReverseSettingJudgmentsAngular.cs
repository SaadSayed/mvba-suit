using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.ActionFilters.LastActions;
using SuitSystem.Core.Web.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ReverseSettingJudgmentsAngular : RequestHandler<ReverseSettingJudgmentsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ReverseSettingJudgmentsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Reverse(Setting setting, IList<SettingIdAndStatusKey> requestSettingCases)
        {
            var messages = new List<string>();
            foreach (var settingCaseModel in requestSettingCases)
            {
                var settingCase = _mediator.TryGetSettingCase(settingCaseModel.Id);
                if (settingCase is null)
                {
                    continue;
                }

                var @case = settingCase.Case;
                @case.JudgmentDate = null;
                var alert = _mediator.SaveToSqlServer(@case);
                if (!alert.IsSuccess())
                {
                    messages.Add($"{@case.GetCaseNumber()}: {alert.Text}");
                }
            }

            _mediator.SaveToSqlServer(setting);
            return messages.Any() ? Alert.Failure(messages.Join("\n")) : Alert.Success("Judgment(s) reversed successfully.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var setting = _mediator.GetSetting(request.Id); // checked

            return Reverse(setting, request.SettingCases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveSettingAfterActionFields
        {
            [TsNotNull]
            public string Id { get; set; } = "";
            [TsNotNull]
            public IList<SettingIdAndStatusKey> SettingCases { get; set; } = new List<SettingIdAndStatusKey>();
        }
    }
}