using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class CreateWorkingSetAngular : RequestHandler<CreateWorkingSetAngular.Request, WorkingSetListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateWorkingSetAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private WorkingSetListModel Save(Request request)
        {
            // ReSharper disable once PossibleNullReferenceException
            var workingSetTypeKey = request.WorkingSetType.SelectedValue.Key;
            if (workingSetTypeKey == WorkingSetType.Normal.Key)
            {
                var createRequest = new CreateNormalWorkingSetAngular.Request { Name = request.Name };
                var workingSetSavedResult = _mediator.Send(createRequest).Result;
                if (!workingSetSavedResult.Alert.IsSuccess())
                {
                    return new WorkingSetListModel
                    {
                        Alert = workingSetSavedResult.Alert
                    };
                }
            }
            else if (workingSetTypeKey == WorkingSetType.Sale.Key)
            {
                var createRequest = new CreateSaleWorkingSetAngular.Request
                {
                    Name = request.Name,
                    // ReSharper disable once AssignNullToNotNullAttribute
                    SelectedCounty = request.County?.SelectedValue?.Id.ToString(),
                    // ReSharper disable once AssignNullToNotNullAttribute
                    SaleDate = request.SaleDate
                };
                var workingSetSavedResult = _mediator.Send(createRequest).Result;
                if (!workingSetSavedResult.Alert.IsSuccess())
                {
                    return new WorkingSetListModel
                    {
                        Alert = workingSetSavedResult.Alert
                    };
                }
            }
            else if (workingSetTypeKey == WorkingSetType.Setting.Key)
            {
                // ---- in same order as display
                var createRequest = new CreateSettingWorkingSetAngular.Request();
                createRequest.Name = request.Name;

                // ReSharper disable once AssignNullToNotNullAttribute
                createRequest.SelectedSettingType = request.SettingType?.SelectedValue?.Key;

                // ReSharper disable once AssignNullToNotNullAttribute
                createRequest.SettingDate = request.SettingDate;
                createRequest.SettingTime = request.SettingTime;

                // ReSharper disable once AssignNullToNotNullAttribute
                createRequest.SelectedCounty = request.County?.SelectedValue?.Id.ToString();

                // ReSharper disable once AssignNullToNotNullAttribute
                createRequest.SelectedSettingLocation = request.SettingLocation?.SelectedValue?.Key;
                if (SettingLocationType.GetFor(createRequest.SelectedSettingLocation) == SettingLocationType.IndividualCourt)
                {
                    createRequest.CourtNumber = request.CourtNumber?.SelectedValue?.Id.ToString();
                    createRequest.CourtType = request.CourtType?.SelectedValue?.Key;
                }
                else
                {
                    createRequest.OtherLocation = request.OtherLocation;
                }
                
                var workingSetSavedResult = _mediator.Send(createRequest).Result;
                if (!workingSetSavedResult.Alert.IsSuccess())
                {
                    return new WorkingSetListModel
                    {
                        Alert = workingSetSavedResult.Alert
                    };
                }
            }
            else
            {
                return new WorkingSetListModel
                {
                    Alert = Alert.Failure("Don't know how to create working set of type '"+workingSetTypeKey+"'")
                };
            }

            var workingSetListModel = _mediator.Send(new GetWorkingSetsForUserAngular.Request()).Result;
            var workingSetType = WorkingSetType.GetFor(request.WorkingSetType.SelectedValue?.Key).OrDefault().Description;
            workingSetListModel.Alert = Alert.Success($"{workingSetType} working set was successfully created.");

            return workingSetListModel;
        }

        protected override WorkingSetListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new WorkingSetListModel
                {
                    Alert = alert
                };
            }
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<WorkingSetListModel>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Name { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(WorkingSetType))]
            public DropDownListRequestModelHavingSelectedValueWithKey WorkingSetType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull, CanBeNull, ValidationType(typeof(SettingType))]
            public DropDownListRequestModelHavingSelectedValueWithKey SettingType { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
            public string SaleDate { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
            public string SettingDate { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Time)]
            public string SettingTime { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId), ValidationReplaceZeroValueWithNull]
            public DropDownListRequestModelHavingSelectedValueWithId County { get; set; }
            [TsNull, CanBeNull]
            public DropDownListRequestModelHavingSelectedValueWithKey CourtType { get; set; }
            [TsNull, CanBeNull, ValidationReplaceZeroValueWithNull]
            public DropDownListRequestModelHavingSelectedValueWithId CourtNumber { get; set; }
            [TsNull, CanBeNull]
            public DropDownListRequestModelHavingSelectedValueWithKey SettingLocation { get; set; }
            [TsNull, CanBeNull]
            public string OtherLocation { get; set; }
        }
    }
}