using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Comparers;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SetupSettingsAngular : RequestHandler<SetupSettingsAngular.Request, SettingIndexModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSettingsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override SettingIndexModel Handle(Request request)
        {
            var settings = _mediator.GetAllSettings().ToList();
            var otherLocation = new StateCourt { IsOtherLocation = true, Id = StateCourt.OtherLocationId, CourtNumber = "0" };

            return new SettingIndexModel
            {
                Filter = new SettingFilterModel
                {
                    County = new DropDownListModel
                    {
                        Values = settings
                            .Select(x => x.County)
                            .Distinct()
                            .OrderBy(x => x.Name)
                            .Select(x => new KeyValue(x.Id, x.Name))
                            .ToList()
                    },
                    Court = new DropDownListModel
                    {
                        Values = settings
                            .Select(x => x.Court ?? otherLocation)
                            .Where(x => x.ShouldShowOnNonCourtListOrEditPage())
                            .Distinct()
                            .OrderBy(x => x.CourtNumber, new OrdinalNumberComparer())
                            .Select(x => new KeyValue(x.Id, x.GetCourtDescription())).ToList()
                    },
                    SettingType = _mediator.Send(new GetSettingTypesDropDownList.Request()).Result,
                    Month = _mediator.Send(new GetMonthsDropDownList.Request()).Result,
                    Year = new DropDownListModel
                    {
                        Values = settings
                            .Select(x => x.SettingDate)
                            .Select(x => x.Year)
                            .Distinct()
                            .OrderByDescending(x => x)
                            .Select(x => (int?)x)
                            .Select(x => new KeyValue(x.Value, x.ToString()))
                            .ToList()
                    }
                }
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SettingIndexModel>
        {
        }
    }
}