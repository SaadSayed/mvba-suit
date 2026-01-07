using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class AddSuitCaseToSetting : RequestHandler<AddSuitCaseToSetting.Request, Alert>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public static readonly string CaseCannotBeAddedWithDifferentCountyToSettingErrorMessage = "Case cannot be added to {0} as the Case Filing County is not same as the Setting Working Set County.";
        public static readonly string CaseCannotBeAddedWithoutFileDateToWorkingSetErrorMessage = "Case cannot be added to {0} as it has not been filed.";
        public static readonly string CaseCannotBeAddedWithJudgmentDateToSettingErrorMessage = "Case cannot be added to {0} as the judgment has been taken.";
        public static readonly string CaseCannotBeAddedToMoreThanOneSettingErrorMessage = "Case {0} is already present in {1} Setting. You have to withdraw from {1} before you add to {2} working set";
        private readonly IMediator _mediator;

        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public AddSuitCaseToSetting(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Exec([NotNull] WorkingSet workingSet, [NotNull] Case @case)
        {
            if (!@case.FileDate.HasValue)
            {
                return Alert.Failure(string.Format(CaseCannotBeAddedWithoutFileDateToWorkingSetErrorMessage, workingSet.Name));
            }

            if (@case.HasJudgment)
            {
                return Alert.Failure(string.Format(CaseCannotBeAddedWithJudgmentDateToSettingErrorMessage, workingSet.Name));
            }

            var setting = (Setting)workingSet.WorkingSetType.GetWorkingSetContainer(_mediator, workingSet.ReferenceId);
            if (setting is null)
            {
                return Alert.Failure("The setting you are trying to add case to may have been deleted.");
            }

            if (@case.FilingCounty != setting.County)
            {
                return Alert.Failure(string.Format(CaseCannotBeAddedWithDifferentCountyToSettingErrorMessage, workingSet.Name));
            }

            var settingCase = @case.SettingCases.FirstOrDefault(x => !x.Withdrawn);
            if (!(settingCase is null))
            {
                return Alert.Failure(string.Format(CaseCannotBeAddedToMoreThanOneSettingErrorMessage, @case.GetCaseNumber(), settingCase.Setting.SearchName, workingSet.Name));
            }

            var alert = AddCaseToWorkingSetContainer<Setting>(_saveService, _mediator, workingSet, @case);
            if (alert.IsSuccess())
            {
                if (@case.JudgmentType is null)
                {
                    @case.JudgmentType = JudgmentType.Judgment;
                }

                var currentDateTime = _mediator.CurrentDateTime();
                var caseEvent = new CaseEvent
                {
                    CreateDate = currentDateTime,
                    CreatedBy = _mediator.CurrentUser(),
                    Event = SuitCaseEventType.AddedToSetting,
                    EventDate = currentDateTime,
                    ReferenceId = setting.Id,
                    Details = setting.SearchName
                };

                var result = _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Result;
                if (!result.Item2.IsValid)
                {
                    return result.Item2.ToAlert();
                }
            }

            return alert;
        }

        public static Alert AddCaseToWorkingSetContainer<T>([NotNull] ISaveService saveService, [NotNull] IMediator mediator, [NotNull] WorkingSet workingSet, [NotNull] Case @case)
            where T : DomainEntity<T>, IWorkingSetContainer
        {
            var container = (T)workingSet.WorkingSetType.GetWorkingSetContainer(mediator, workingSet.ReferenceId);
            if (container is null)
            {
                // ravendb working sets out of sync with sql working sets?
                return Alert.Failure("Unable to find your working set. Please refresh the page and try again.");
            }

            container.AddCase(@case);
            return saveService.Save(container);
        }

        protected override Alert Handle(Request request)
        {
            return Exec(request.WorkingSet, request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(WorkingSet workingSet, Case @case)
            {
                WorkingSet = workingSet;
                Case = @case;
            }

            public WorkingSet WorkingSet { get; }
            public Case Case { get; }
        }
    }
}