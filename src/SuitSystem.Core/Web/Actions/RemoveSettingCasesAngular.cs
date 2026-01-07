using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.ActionFilters.LastActions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class RemoveSettingCasesAngular : RequestHandler<RemoveSettingCasesAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveSettingCasesAngular(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private Alert Remove(Setting setting, IList<SettingIdAndStatusKey> requestSettingCases, string requestReasonToRemoveCaseFromSetting)
        {
            var messages = new List<string>();
            foreach (var settingCaseModel in requestSettingCases)
            {
                var settingCase = _mediator.TryGetSettingCase(settingCaseModel.Id);
                if (settingCase is null)
                {
                    continue; // double click or re-post when judgment case has already been deleted?
                }

                var reasonToRemoveCaseFromJudgment = ReasonToRemoveCaseFromSetting.GetFor(requestReasonToRemoveCaseFromSetting);
                if (reasonToRemoveCaseFromJudgment == ReasonToRemoveCaseFromSetting.Delete)
                {
                    setting.Cases.Remove(settingCase);
                    _repository.Delete(settingCase);
                }
                else
                {
                    var alert = _mediator.Send(new WithdrawJudgmentFromSetting.Request(settingCase)).Result;
                    if (!alert.IsSuccess())
                    {
                        messages.Add(alert.Text);
                    }
                }
            }

            _mediator.SaveToSqlServer(setting);
            setting.Cases.NormalizeDisplayOrderNumbers();
            return messages.Any() ? Alert.Failure(messages.Join("\n")) : Alert.Success("Case(s) were removed from the Setting");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var setting = _mediator.GetSetting(request.Id); // checked

            return Remove(setting, request.SettingCases, request.ReasonToRemoveCaseFromSetting);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveSettingAfterActionFieldsWithReason
        {
            [TsNotNull]
            public string Id { get; set; } = "";
            [TsNull]
            public string ReasonToRemoveCaseFromSetting { get; set; }
            [TsNotNull]
            public IList<SettingIdAndStatusKey> SettingCases { get; set; } = new List<SettingIdAndStatusKey>();
        }
    }
}