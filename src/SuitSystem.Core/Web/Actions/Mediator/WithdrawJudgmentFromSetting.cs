using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class WithdrawJudgmentFromSetting : RequestHandler<WithdrawJudgmentFromSetting.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public WithdrawJudgmentFromSetting(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Withdraw(SettingCase settingCase)
        {
            if (settingCase.Case.HasJudgment)
            {
                return Alert.Failure($"Please remove judgment date before withdrawing Case {settingCase.Case.GetCaseNumber()} from the working set.");
            }

            settingCase.Withdrawn = true;
            var alert = _mediator.SaveToSqlServer(settingCase);
            if (!alert.IsSuccess())
            {
                return Alert.Failure($"{settingCase.Case.GetCaseNumber()}: {alert.Text}", alert.StatusCode);
            }

            var caseEvent = _mediator.Send(new ConvertToSuitCaseCaseEvent.Request(_mediator.CurrentUser(), _mediator.CurrentDateTime(), _mediator.CurrentDateTime(), settingCase.Case, SuitCaseEventType.WithdrawnFromSetting, settingCase.Setting.SearchName, settingCase.Setting.Id)).Result;
            alert = _mediator.SaveToSqlServer(caseEvent);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            return Withdraw(request.SettingCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(SettingCase settingCase)
            {
                SettingCase = settingCase;
            }

            public SettingCase SettingCase { get; }
        }
    }
}