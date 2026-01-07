using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.ActionFilters.LastActions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class PostJudgmentsToSettingAngular : RequestHandler<PostJudgmentsToSettingAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PostJudgmentsToSettingAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Post(Setting setting, IList<SettingIdAndStatusKey> requestSettingCases, string requestSettingDate)
        {
            var messages = new List<string>();
            var hasWithdrawals = false;
            var hasJudgmentsPosted = false;
            foreach (var settingCaseModel in requestSettingCases)
            {
                var settingCase = _mediator.GetSettingCase(settingCaseModel.Id); // checked

                var @case = settingCase.Case;
                if (SettingStatus.GetFor(settingCaseModel.Value) == SettingStatus.WithdrawCaseFromSetting)
                {
                    hasWithdrawals = true;
                    var result = _mediator.Send(new WithdrawJudgmentFromSetting.Request(settingCase)).Result;
                    if (!result.IsSuccess())
                    {
                        messages.Add(result.Text);
                    }
                }
                else
                {
                    hasJudgmentsPosted = true;
                    if (string.IsNullOrEmpty(requestSettingDate))
                    {
                        return Alert.Failure("Setting Date is required.");
                    }
                    var judgmentDate = requestSettingDate.GetDate(); // checked
                    @case.JudgmentDate = judgmentDate;

                    if (@case.JudgmentType is null)
                    {
                        @case.JudgmentType = JudgmentType.Judgment;
                    }

                    var result = _mediator.SaveToSqlServer(@case);
                    if (!result.IsSuccess())
                    {
                        messages.Add($"{@case.GetCaseNumber()}: {result.Text}");
                    }
                }
            }

            _mediator.SaveToSqlServer(setting);
            var alert = messages.Any()
                ? Alert.Failure(messages.Join("\n"))
                : requestSettingCases.Any()
                    ? Alert.Success($"Judgments {(hasJudgmentsPosted ? "posted" : "")}{(hasJudgmentsPosted && hasWithdrawals ? "/" : "")}{(hasWithdrawals ? "withdrawn" : "")} successfully.")
                    : Alert.Success("Please select a case to post judgment");
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var setting = _mediator.GetSetting(request.Id); // checked

            return Post(setting, request.SettingCases, request.SettingDate);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveSettingAfterActionFields
        {
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
            public string SettingDate { get; set; }
            [TsNotNull]
            public string Id { get; set; } = "";
            [TsNotNull]
            public IList<SettingIdAndStatusKey> SettingCases { get; set; } = new List<SettingIdAndStatusKey>();
        }
    }
}