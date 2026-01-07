using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ListSettingCasesAngular : RequestHandler<ListSettingCasesAngular.Request, SettingModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListSettingCasesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SettingModel Get(Setting setting, SettingOperation action)
        {
            IEnumerable<SettingCase> cases = new List<SettingCase>();
            if (action == SettingOperation.PostJudgments)
            {
                cases = setting.Cases.Where(x => !x.Withdrawn && !x.Case.HasJudgment);
            }
            else if (action == SettingOperation.RemoveCaseFromSetting)
            {
                cases = setting.Cases.Where(x => !x.Withdrawn);
            }
            else if (action == SettingOperation.ReverseJudgments)
            {
                cases = setting.Cases.Where(x => !x.Withdrawn && x.Case.HasJudgment);
            }
            else if (action == SettingOperation.ReinstateCaseIntoSetting)
            {
                cases = setting.Cases.Where(x => x.Withdrawn);
            }

            var model = new SettingModel
            {
                Id = setting.Id,
                Name = setting.SearchName,
                SettingDate = setting.SettingDate,
                SettingStatus = new DropDownListModel
                {
                    Values = GetSettingStatusesOrderedByDescription().Select(x => new KeyValue(x.Key, x.Description)).ToList()
                },
                ReasonToRemoveCaseFromSetting = _mediator.Send(new GetReasonToRemoveCaseFromSettingsRadioButtonList.Request(ReasonToRemoveCaseFromSetting.GetDefault())).Result,
                SettingCases = cases.OrderBy(x => x.DisplayOrderNumber)
                    .Select(GetSettingCaseModel2)
                    .ToList()
            };
            return model;
        }

        private SettingCaseModel2 GetSettingCaseModel2(SettingCase x)
        {
            return new SettingCaseModel2
            {
                Id = x.Id,
                CaseId = x.Case.Id.ToString(),
                CaseControlNumber = x.Case.ControlNumber,
                CaseDescription = x.Case.GetCaseDetails(),
                SettingStatus = new KeyValue(SettingStatus.PostJudgment.Key, SettingStatus.PostJudgment.Description),
                NonMvbaClients = _mediator.Send(new GetPartiesForSetting.Request(x.Case)).Result.ToList(),
                CitationByPostingOrPublication = _mediator.Send(new GetLastCitationIfByPostingOrPublication.Request(x.Case)).Result,
                Answers = x.Case.DefendantAnswers,
                SettingStatusDescription = x.Case.HasJudgment && !(x.Case.JudgmentType is null) ? $"{x.Case.JudgmentType.DisplayDescription} on {x.Case.JudgmentDate.DisplayAs_9_23_1976()}" : ""
            };
        }

        private static IOrderedEnumerable<SettingStatus> GetSettingStatusesOrderedByDescription()
        {
            return SettingStatus.GetAll()
                .OrderBy(x => x.Description);
        }

        protected override SettingModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SettingModel
                {
                    Alert = alert
                };
            }

            var setting = _mediator.GetSetting(request.SettingId); // checked
            var action = SettingOperation.GetFor(request.Action); // checked

            return Get(setting, action);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SettingModel>
        {
            public Request([NotNull] string settingId, [NotNull] string action)
            {
                SettingId = settingId;
                Action = action;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Setting))]
            public string SettingId { get; }
            [TsNotNull, NotNull, ValidationType(typeof(SettingOperation))]
            public string Action { get; }
        }
    }
}