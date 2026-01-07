using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateSetting : RequestHandler<PopulateSetting.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateSetting(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateSettingFields source, Setting setting)
        {
            if (!source.IsValid<Setting>(out var alert))
            {
                return alert;
            }

            setting.SettingDate = source.SettingDate.GetDate();
            setting.SettingTime = source.SettingTime.GetTime().Item1;
            setting.SettingType = SettingType.GetFor(source.SettingType.SelectedValue?.Key);
            // ReSharper disable once AssignNullToNotNullAttribute
            setting.County = GetCountiesDropDownList.TryGetSelectedCounty(source.County); // checked
            setting.SettingLocationType = SettingLocationType.GetFor(source.SettingLocationType.SelectedValue?.Key);
            if (setting.SettingLocationType == SettingLocationType.IndividualCourt)
            {
                setting.CourtType = CourtType.GetFor(source.CourtType?.SelectedValue?.Key);
                setting.Court = source.CourtNumber?.SelectedValue?.Id > 0 ? _mediator.GetStateCourt(source.CourtNumber.SelectedValue.Id) : null;
                setting.OtherLocation = null;
            }
            else if (setting.SettingLocationType == SettingLocationType.SettingLocation)
            {
                setting.CourtType = null;
                setting.Court = null;
                setting.OtherLocation = source.OtherLocation;
            }

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.SettingModel, request.Setting);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateSettingFields settingModel, [NotNull] Setting setting)
            {
                SettingModel = settingModel;
                Setting = setting;
            }

            public IHavePopulateSettingFields SettingModel { get; }
            [NotNull]
            public Setting Setting { get; }
        }
    }
}