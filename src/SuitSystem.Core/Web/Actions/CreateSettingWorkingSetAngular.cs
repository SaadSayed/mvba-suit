using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class CreateSettingWorkingSetAngular : RequestHandler<CreateSettingWorkingSetAngular.Request, WorkingSetSavedResult>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateSettingWorkingSetAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private WorkingSetSavedResult Save(Request request)
        {
            var county = _mediator.GetCounty(request.SelectedCounty); // checked
            var workingSetType = WorkingSetType.Setting;
            var settingDate= request.SettingDate.GetDate(); // checked

            string courtType = null;
            var courtNumber = 0;
            if (!string.IsNullOrEmpty(request.CourtType))
            {
                courtType = CourtType.GetFor(request.CourtType).Key; // checked

                var (court,_) = _mediator.TryGetStateCourtOrAlert(request.CourtNumber); // checked
                if (!(court is null))
                {
                    courtNumber = court.Id;
                }
            }

            var workingSetModel = new WorkingSetModel2
            {
                Name = request.Name,
                WorkingSetType = workingSetType.Key,
                County = county.Id,
                SettingDate = settingDate,
                SettingTime = request.SettingTime,
                SettingType = request.SelectedSettingType,
                SettingLocationType = request.SelectedSettingLocation,
                OtherLocation = request.OtherLocation,
                CourtType = courtType,
                CourtNumber = courtNumber
            };
            var result = _mediator.Send(new CreateNewWorkingSet.Request(workingSetModel)).Result;

            return new WorkingSetSavedResult
            {
                Alert = result.Alert,
                Identifier = workingSetModel.Id.ToString(),
                DisplayText = workingSetModel.DisplayName
            };
        }

        protected override WorkingSetSavedResult Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new WorkingSetSavedResult
                {
                    Alert = alert
                };
            }
            return Save(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<WorkingSetSavedResult>
        {
            [TsNotNull, NotNull]
            public string Name { get; set; } = "";
            [TsNotNull, NotNull]
            public string SelectedSettingType { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
            public string SettingDate { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Time)]
            public string SettingTime { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeIdOrKey)]
            public string SelectedCounty { get; set; } = "";
            [TsNotNull, NotNull]
            public string SelectedSettingLocation { get; set; } = "";
            [TsNull, CanBeNull]
            public string OtherLocation { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(CourtType))]
            public string CourtType { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(StateCourt))]
            public string CourtNumber { get; set; }
        }
    }
}