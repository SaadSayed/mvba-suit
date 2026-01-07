using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class UpdateSettingAngular : RequestHandler<UpdateSettingAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateSettingAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Save(Setting setting, IHavePopulateSettingFields request)
        {
            var user = _mediator.CurrentUser();
            var workingSet = _mediator.TryGetWorkingSetByWorkingSetTypeAndReferenceIdAndOwner(WorkingSetType.Setting, setting.Id, user);

            var time = request.SettingTime.GetTime();
            if (!time.Item2.IsValid)
            {
                return Alert.Failure(time.ToString());
            }

            if (setting.Cases.Any() && setting.County.Id != (request.County.SelectedValue?.Id??0))
            {
                return Alert.Failure("County cannot be changed when there are cases in the working set");
            }

            var notification = Notification.Empty;
            if (workingSet is null && request.WorkingSet.WorkingSetName != setting.SearchName)
            {
                workingSet = _mediator.Send(new CreateWorkingSet.Request(setting, setting.SearchName)).Result;
                workingSet.Name = request.WorkingSet.WorkingSetName ?? setting.SearchName;
                notification = _mediator.SaveToSqlServer(workingSet).ToNotification();
                if (notification.IsValid)
                {
                    notification = _mediator.Send(new SetWorkingSetAsActive.Request(workingSet)).Result.ToNotification();
                }
            }
            else if (!(workingSet is null))
            {
                workingSet.Name = request.WorkingSet.WorkingSetName ?? "";
                notification = _mediator.SaveToSqlServer(workingSet).ToNotification();
            }

            if (notification.IsValid)
            {
                var populateAlert = _mediator.Send(new PopulateSetting.Request(request, setting)).Result;
                if (!populateAlert.IsSuccess())
                {
                    return populateAlert;
                }
                foreach (var settingCase in request.SettingCases)
                {
                    var @case = _mediator.TryGetSuitCase(settingCase.CaseId); // not checked
                    if (@case is null)
                    {
                        continue;
                    }

                    if (!(settingCase.JudgmentType.SelectedValue?.Key is null))
                    {
                        var newJudgmentType = JudgmentType.GetFor(settingCase.JudgmentType.SelectedValue.Key);
                        @case.JudgmentType = newJudgmentType;
                        if (!@case.HasJudgment && @case.JudgmentType == JudgmentType.CourtCostsJudgment)
                        {
                            CaseFee courtCosts;
                            if (_mediator.Send(new GetSuitCaseCourtCosts.Request(@case)).Result is null && settingCase.CourtCosts != 0m)
                            {
                                courtCosts = new CaseFee
                                {
                                    Type = SuitCaseFeeType.CourtCosts,
                                    Description = SuitCaseFeeType.CourtCosts.DefaultDescription,
                                    Payee = SuitCaseFeeType.CourtCosts.Payee
                                };
                                @case.CaseFees.Add(courtCosts);
                            }
                            else
                            {
                                courtCosts = _mediator.Send(new GetSuitCaseCourtCosts.Request(@case)).Result;
                            }

                            if (!(courtCosts is null))
                            {
                                courtCosts.Amount = settingCase.CourtCosts;
                                _mediator.SaveToSqlServer(courtCosts);
                            }
                        }

                        _mediator.SaveToSqlServer(@case);
                    }
                }

                notification = _mediator.SaveToSqlServer(setting).ToNotification();
            }

            return notification.BuildAlert<Setting>(Operation.Save);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var setting = _mediator.GetSetting(request.Id); // checked

            return Save(setting, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHavePopulateSettingFields
        {
            [TsNotNull, NotNull, ValidationType(typeof(Setting))]
            public string Id { get; set; } = "";
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey SettingType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public string SettingDate { get; set; } = "";
            [TsNull]
            public string SettingTime { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithId County { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey SettingLocationType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey CourtType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithId CourtNumber { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
            [TsNull]
            public string OtherLocation { get; set; }
            [TsNotNull]
            public WorkingSetNameModel WorkingSet { get; set; } = new WorkingSetNameModel();
            [TsNotNull]
            public IList<SettingCaseModel2> SettingCases { get; set; } = new List<SettingCaseModel2>();
        }
    }
}