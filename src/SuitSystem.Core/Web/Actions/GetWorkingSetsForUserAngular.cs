using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetWorkingSetsForUserAngular : RequestHandler<GetWorkingSetsForUserAngular.Request, WorkingSetListModel>
    {
        private readonly IDropDownListValueService _dropDownListValueService;
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetWorkingSetsForUserAngular(
            IMediator mediator,
            IValidationService validationService,
            IDropDownListValueService dropDownListValueService)
        {
            _mediator = mediator;
            _validationService = validationService;
            _dropDownListValueService = dropDownListValueService;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private AddReactWorkingSetModel GetAddReactWorkingSetModel(WorkingSetType defaultWorkingSetType)
        {
            var addWorkingSetModel = new AddReactWorkingSetModel
            {
                WorkingSetType = _mediator.Send(new GetWorkingSetTypesDropDownList.Request()).Result,
                SelectedWorkingSetType = defaultWorkingSetType.Key,
                SettingType = _mediator.Send(new GetSettingTypesDropDownList.Request()).Result,
                County = new DropDownListModel(_dropDownListValueService.GetCountiesThatHaveCourtsOrderedByName().Select(x => new KeyValue(x.Id, x.Name)).ToList())
                {
                    UseId = true
                },
                SettingLocation = _mediator.Send(new GetSettingLocationTypesDropDownList.Request()).Result,
                CourtType = _mediator.Send(new GetCourtTypesDropDownList.Request()).Result
            };
            var validations = _validationService.For<AddReactWorkingSetModel>().GetValidations(addWorkingSetModel);
            addWorkingSetModel.Validation = new ValidationModel(validations);
            return addWorkingSetModel;
        }

        private AddWorkingSetModel GetAddWorkingSetModel(WorkingSetType defaultWorkingSetType)
        {
            var addWorkingSetModel = new AddWorkingSetModel
            {
                WorkingSetType = _mediator.Send(new GetWorkingSetTypesDropDownList.Request(defaultWorkingSetType)).Result,
                SettingType = _mediator.Send(new GetSettingTypesDropDownList.Request()).Result,
                County = new DropDownListModel
                {
                    Values = _dropDownListValueService.GetCountiesThatHaveCourtsOrderedByName().Select(x => new KeyValue(x.Id, x.Name)).ToList()
                },
                SettingLocation = _mediator.Send(new GetSettingLocationTypesDropDownList.Request()).Result,
                CourtType = _mediator.Send(new GetCourtTypesDropDownList.Request()).Result
            };
            var validations = _validationService.For<AddWorkingSetModel>().GetValidations(addWorkingSetModel);
            addWorkingSetModel.Validation = new ValidationModel(validations);
            return addWorkingSetModel;
        }

        private WorkingSetListModel ConvertToList([CanBeNull] User user)
        {
            var myWorkingSets = _mediator.GetWorkingSetsForUserOrderedByDisplayOrderNumber(user).ToList();
            var defaultWorkingSetType = WorkingSetType.GetDefault();

            var activeWorkingSetId = myWorkingSets.FirstOrDefault(x => x.IsCurrent)?.Id ?? 0;
            var workingSetListModel = new WorkingSetListModel
            {
                Items = myWorkingSets
                    .Select(GetWorkingSetListItemModel)
                    .ToList(),
                AddWorkingSet = GetAddWorkingSetModel(defaultWorkingSetType),
                AddReactWorkingSet = GetAddReactWorkingSetModel(defaultWorkingSetType),
                ShareWorkingSetsWithUser = new ShareWorkingSetsWithUserModel
                {
                    User = new DropDownListModel
                    {
                        Values = _mediator.Send(new GetActiveUsersThatHaveAnEmailAddressOrderedByDisplayName.Request()).Result.Select(x => new KeyValue(x.LoginName, x.DisplayName)).ToList()
                    }
                },
                DefaultWorkingSet = new RadioButtonListModel
                {
                    SelectedId = activeWorkingSetId,
                    Values = myWorkingSets.Select(x => new KeyValue(x.Id, $"{x.Name} ({x.WorkingSetType})")).ToList()
                },
                WorkingSets = new RadioButtonListModel
                {
                    UseId = true,
                    Values = myWorkingSets
                        .Select(x =>
                        {
                            var value = $"{x.Name} ({x.WorkingSetType})";
                            return new KeyValue(x.Id, value, x.IsCurrent);
                        })
                        .ToList()
                },
                DefaultWorkingSetId = activeWorkingSetId
            };
            workingSetListModel.TotalCount = workingSetListModel.Items.Count;

            return workingSetListModel;
        }

        private static WorkingSetListItemModel GetWorkingSetListItemModel(WorkingSet x)
        {
            return new WorkingSetListItemModel(x.Id, x.DisplayName, x.Name, x.IsCurrent)
            {
                ReferenceId = x.ReferenceId,
                WorkingSetType = x.WorkingSetType.Description,
                DateCreated = x.CreateDate
            };
        }

        protected override WorkingSetListModel Handle(Request request)
        {
            return ConvertToList(request.User);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<WorkingSetListModel>
        {
            public Request(User user = null)
            {
                User = user;
            }

            public User User { get; }
        }
    }
}