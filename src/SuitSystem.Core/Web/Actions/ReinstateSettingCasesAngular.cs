using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.ActionFilters.LastActions;
using SuitSystem.Core.Web.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ReinstateSettingCasesAngular : RequestHandler<ReinstateSettingCasesAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ReinstateSettingCasesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Reinstate(IList<SettingIdAndStatusKey> requestSettingCases)
        {
            var notification = new Notification();
            foreach (var settingCases in requestSettingCases)
            {
                var settingCase = _mediator.TryGetSettingCase(settingCases.Id);
                if (settingCase is null)
                {
                    continue;
                }
                var isCaseInAnotherJudgment = settingCase.Case.SettingCases.FirstOrDefault(x => !x.Withdrawn);
                if (!(isCaseInAnotherJudgment is null))
                {
                    notification.Add(Notification.ErrorFor("Cannot reinstate Case {0} as it is active in {1} setting", isCaseInAnotherJudgment.Case.GetCaseNumber(), isCaseInAnotherJudgment.Setting.SearchName));
                }
                else
                {
                    settingCase.Withdrawn = false;
                    if (settingCase.Case.JudgmentType is null)
                    {
                        settingCase.Case.JudgmentType = JudgmentType.Judgment;
                    }

                    _mediator.SaveToSqlServer(settingCase);
                }
            }

            return notification.ToAlert("Case(s) were successfully reinstated");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Reinstate(request.SettingCases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveSettingAfterActionFields
        {
            [TsNotNull]
            public IList<SettingIdAndStatusKey> SettingCases { get; set; } = new List<SettingIdAndStatusKey>();
            [TsNotNull]
            public string Id { get; set; } = ""; // unused
        }
    }
}