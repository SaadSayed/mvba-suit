using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ListSettingsAngular : RequestHandler<ListSettingsAngular.Request, SettingListModel2>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public ListSettingsAngular(
            IRepository repository)
        {
            _repository = repository;
        }

        private SettingListModel2 List(Request request)
        {
            var pageSize = request.PageSize == 0 ? GetMenuModel.PageSize : request.PageSize;

            var filter = request.Filter;
            IEnumerable<Setting> settings = _repository.GetAll<Setting>();
            if (!(filter?.County?.SelectedValue is null) && filter.County.SelectedValue.Id > 0)
            {
                settings = settings.Where(x => x.County.Id == filter.County.SelectedValue.Id);
            }

            var otherLocation = new StateCourt { IsOtherLocation = true, Id = StateCourt.OtherLocationId };
            if (!(filter?.Court?.SelectedValue is null) && filter.Court.SelectedValue.Id != 0)
            {
                settings = settings.Where(x => (x.Court ?? otherLocation).Id == filter.Court.SelectedValue.Id);
            }

            if (!(filter?.Year?.SelectedValue is null) && filter.Year.SelectedValue.Id > 0)
            {
                settings = settings.Where(x => x.SettingDate.Year == filter.Year.SelectedValue.Id);
            }

            if (!(filter?.Month?.SelectedValue is null))
            {
                var selectedMonthNumber = GetMonthsDropDownList.TryGetSelectedMonth(filter.Month)?.MonthNumber;

                settings = settings.Where(x => x.SettingDate.Month == selectedMonthNumber);
            }

            if (!(filter?.SettingType?.SelectedValue?.Key is null) && !string.IsNullOrEmpty(filter.SettingType.SelectedValue.Key))
            {
                settings = settings.Where(x => x.SettingType.Key == filter.SettingType.SelectedValue.Key);
            }

            if (!string.IsNullOrEmpty(request.SortBy))
            {
                var sortBy = SettingSortBy.GetFor(request.SortBy); // checked
                if (sortBy == SettingSortBy.County)
                {
                    settings = request.OrderByDescending ? settings.OrderByDescending(x => x.County.Name) : settings.OrderBy(x => x.County.Name);
                }

                if (sortBy == SettingSortBy.Court)
                {
                    settings = request.OrderByDescending ? settings.OrderByDescending(x => (x.Court ?? otherLocation).GetCourtDescription()) : settings.OrderBy(x => (x.Court ?? otherLocation).GetCourtDescription());
                }

                if (sortBy == SettingSortBy.SettingType)
                {
                    settings = request.OrderByDescending ? settings.OrderByDescending(x => x.SettingType.Key) : settings.OrderBy(x => x.SettingType.Key);
                }

                if (sortBy == SettingSortBy.SettingDate)
                {
                    settings = request.OrderByDescending ? settings.OrderByDescending(x => x.SettingDate) : settings.OrderBy(x => x.SettingDate);
                }
            }
            else
            {
                settings = settings.OrderByDescending(x => x.SettingDate);
            }

            var list = settings.ToList();

            var settingListModel = new SettingListModel2
            {
                List = list
                    .Skip(request.PageNumber * pageSize)
                    .Take(pageSize)
                    .Select(x => GetSettingListItemModel(x, otherLocation))
                    .ToList(),
                TotalCount = list.Count,
                PageSize = pageSize,
                PageNumber = request.PageNumber
            };
            return settingListModel;
        }

        private static SettingListItemModel GetSettingListItemModel(Setting x, StateCourt otherLocation)
        {
            return new SettingListItemModel
            {
                Id = x.Id.ToString(),
                County = x.County.Name,
                Court = (x.Court ?? otherLocation).GetCourtDescription(),
                SettingDate = x.SettingDate,
                SettingTime = x.SettingTime.GetDisplayTime(),
                SettingType = x.SettingType.Description
            };
        }

        protected override SettingListModel2 Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SettingListModel2
                {
                    Alert = alert
                };
            }

            if (!(request.Filter is null) && !request.Filter.IsValidRequestComponent(out var componentAlert))
            {
                return new SettingListModel2
                {
                    Alert = componentAlert
                };
            }
            return List(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SettingListModel2>
        {
            [TsNull, CanBeNull]
            public SettingFilterComponentModel Filter { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(SettingSortBy))]
            public string SortBy { get; set; }
            public bool OrderByDescending { get; set; }
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageSize { get; set; } = GetMenuModel.PageSize;
            [ValidationType(FieldValidationType.ZeroBasedIntegerRange)]
            public int PageNumber { get; set; }
        }
    }
}