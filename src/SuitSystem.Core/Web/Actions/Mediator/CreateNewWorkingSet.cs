using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class CreateNewWorkingSet : RequestHandler<CreateNewWorkingSet.Request, WorkingSetModel2>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly ISaveService _saveService;
        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateNewWorkingSet(
            IRepository repository,
            IMediator mediator,
            ISaveService saveService,
            ISystemService systemService)
        {
            _repository = repository;
            _mediator = mediator;
            _saveService = saveService;
            _systemService = systemService;
        }

        private WorkingSetModel2 Create(WorkingSetModel2 workingSetModel)
        {
            var workingSet = _mediator.Send(new ConvertToWorkingSet.Request(workingSetModel, true)).Result;

            var workingSetContainer = GetWorkingSetContainer(workingSetModel);

            var hasWorkingSetContainerResult = _mediator.Send(new CheckIfWorkingSetHasContainer.Request(workingSet.WorkingSetType, workingSetContainer)).Result;

            if (!hasWorkingSetContainerResult.Item2.IsSuccess())
            {
                workingSetModel.Alert = Alert.Failure(hasWorkingSetContainerResult.Item2.Text);
                return workingSetModel;
            }

            if (!hasWorkingSetContainerResult.Item1)
            {
                var alert = workingSet.WorkingSetType.CreateWorkingSetContainer(_saveService, _mediator, _systemService, workingSet, workingSetContainer);
                if (!alert.IsSuccess())
                {
                    workingSetModel.Alert = Alert.Failure(alert.Text, alert.StatusCode);
                    return workingSetModel;
                }
            }
            else
            {
                if (workingSet.WorkingSetType == WorkingSetType.Sale)
                {
                    var saleWorkingSetContainer = (ISaleWorkingSetContainer)workingSetContainer;
                    var sale = _repository.TryGet(new GetSaleByCountyAndSaleDate(saleWorkingSetContainer.County, saleWorkingSetContainer.Date));
                    if (!(sale is null))
                    {
                        workingSet.ReferenceId = sale.Id;
                        var myWorkingSetsContain = _mediator.Send(new VerifyThatMyWorkingSetsContain.Request(workingSet.WorkingSetType, workingSet.ReferenceId)).Result;
                        if (myWorkingSetsContain)
                        {
                            var existingWorkingSet = _mediator.GetWorkingSetsForUserOrderedByDisplayOrderNumber().First(x => x.WorkingSetType == workingSet.WorkingSetType && x.ReferenceId == workingSet.ReferenceId);
                            workingSetModel.Alert = Alert.Failure("Sale is already in your working sets as '" + existingWorkingSet.Name + "'");
                            return workingSetModel;
                        }
                    }
                }
                else if (workingSet.WorkingSetType == WorkingSetType.Setting)
                {
                    var settingWorkingSetContainer = (ISettingWorkingSetContainer)workingSetContainer;
                    var judgment = _repository.TryGet(new GetSettingByTypeCountyCourtDateTime(settingWorkingSetContainer.SettingType,
                        settingWorkingSetContainer.County,
                        settingWorkingSetContainer.SettingLocationType,
                        settingWorkingSetContainer.CourtType,
                        settingWorkingSetContainer.Court,
                        settingWorkingSetContainer.OtherLocation,
                        settingWorkingSetContainer.Date,
                        settingWorkingSetContainer.Time));
                    if (!(judgment is null))
                    {
                        workingSet.ReferenceId = judgment.Id;
                        var myWorkingSetsContain = _mediator.Send(new VerifyThatMyWorkingSetsContain.Request(workingSet.WorkingSetType, workingSet.ReferenceId)).Result;
                        if (myWorkingSetsContain)
                        {
                            var existingWorkingSet = _mediator.GetWorkingSetsForUserOrderedByDisplayOrderNumber().First(x => x.WorkingSetType == workingSet.WorkingSetType && x.ReferenceId == workingSet.ReferenceId);
                            workingSetModel.Alert = Alert.Failure("Judgment is already in your working sets as '" + existingWorkingSet.Name + "'");
                            return workingSetModel;
                        }
                    }
                }
            }

            workingSetModel = SaveWorkingSet(workingSetModel, workingSet);
            return workingSetModel;
        }

        [NotNull]
        private WorkingSetContainer GetWorkingSetContainer(WorkingSetModel2 workingSetModel)
        {
            var workingSetContainer = new WorkingSetContainer
            {
                SaleDate = workingSetModel.SaleDate,
                County = workingSetModel.County > 0 ? _mediator.GetCounty(workingSetModel.County) : null,
                JudgmentDate = workingSetModel.SettingDate,
                CourtType = CourtType.GetFor(workingSetModel.CourtType),
                SettingLocationType = SettingLocationType.GetFor(workingSetModel.SettingLocationType),
                OtherLocation = workingSetModel.OtherLocation.EmptyToNull(),
                SettingType = SettingType.GetFor(workingSetModel.SettingType),
                Court = workingSetModel.CourtNumber > 0 ? _mediator.GetStateCourt(workingSetModel.CourtNumber) : null
            };
            var judgmentTime = workingSetModel.SettingTime.GetTime();
            if (judgmentTime.Item2.IsValid)
            {
                workingSetContainer.JudgmentTime = judgmentTime.Item1;
            }

            return workingSetContainer;
        }

        private WorkingSetModel2 SaveWorkingSet(WorkingSetModel2 workingSetModel, WorkingSet workingSet)
        {
            var currentActiveWorkingSet = _mediator.Send(new GetCurrentWorkingSet.Request()).Result;
            var alert = _mediator.SaveToSqlServer(workingSet);
            workingSetModel.Id = workingSet.Id;
            workingSetModel.DisplayName = workingSet.DisplayName;
            workingSetModel.ReferenceId = workingSet.ReferenceId;
            if (alert.IsSuccess() && workingSet.IsCurrent)
            {
                alert = _mediator.Send(new MakeWorkingSetTheCurrentWorkingSet.Request(currentActiveWorkingSet, workingSet)).Result;
            }

            if (alert.IsSuccess())
            {
                var myWorkingSets = _mediator.GetWorkingSetsForUserOrderedByDisplayOrderNumber().ToList();
                myWorkingSets.NormalizeDisplayOrderNumbers();
                myWorkingSets.ForEach(x => _mediator.SaveToSqlServer(x));
                workingSet.DisplayOrderNumber = myWorkingSets.Count + 1;
                _mediator.SaveToSqlServer(workingSet);
            }

            if (workingSet.WorkingSetType == WorkingSetType.Sale)
            {
                workingSetModel.Alert = alert.BuildAlert<WorkingSet>(Operation.Save);
                workingSetModel.Alert.Text = workingSetModel.Alert.Text.Replace("Working Set", "Sale working set").Replace("saved", "created");
            }
            else if (workingSet.WorkingSetType == WorkingSetType.Setting)
            {
                workingSetModel.Alert = alert.BuildAlert<WorkingSet>(Operation.Save);
                workingSetModel.Alert.Text = workingSetModel.Alert.Text.Replace("Working Set", "Setting working set").Replace("saved", "created");
            }
            else
            {
                workingSetModel.Alert = alert.BuildAlert<WorkingSet>(Operation.Save);
                workingSetModel.Alert.Text = workingSetModel.Alert.Text.Replace("Working Set", "Normal working set").Replace("saved", "created");
            }

            return workingSetModel;
        }

        protected override WorkingSetModel2 Handle(Request request)
        {
            return Create(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<WorkingSetModel2>
        {
            public Request(WorkingSetModel2 model)
            {
                Model = model;
            }

            public WorkingSetModel2 Model { get; }
        }
    }
}