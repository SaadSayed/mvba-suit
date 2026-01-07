using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetMonthsDropDownList : RequestHandler<GetMonthsDropDownList.Request, DropDownListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetMonthsDropDownList(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IEnumerable<Month> GetMonthsOrderedByMonthNumber()
        {
            return _mediator.Send(new GetMonths.Request()).Result
                .OrderBy(x => x.MonthNumber)
                .ToList();
        }

        [CanBeNull]
        public static KeyValue GetItem(int? monthNumber)
        {
            if (monthNumber is null)
            {
                return null;
            }

            var month = IoCUtility.GetInstance<IMediator>().Send(new GetMonth.Request(monthNumber.Value)).Result;
            return GetItem(month);
        }

        [CanBeNull]
        private static KeyValue GetItem([CanBeNull] Month x)
        {
            if (x is null)
            {
                return null;
            }

            return new KeyValue(x.MonthNumber, x.MonthNumber.ToString(), x.MonthName);
        }

        public static SelectedValueWithId GetSelectedValueWithId(int? x)
        {
            if (x is null)
            {
                return null;
            }

            return new SelectedValueWithId
            {
                Id = x.Value
            };
        }

        [CanBeNull]
        public static Month TryGetSelectedMonth(DropDownListRequestModelHavingSelectedValueWithKey dropDownList)
        {
            var selectedValue = dropDownList?.SelectedValue;
            if (selectedValue?.Key is null)
            {
                return null;
            }

            var item = IoCUtility.GetInstance<IMediator>().Send(new GetMonth.Request(selectedValue)).Result;

            return item;
        }

        [CanBeNull]
        public static Month TryGetSelectedMonth(DropDownListModel dropDownList)
        {
            var selectedValue = dropDownList?.SelectedValue;
            if (selectedValue?.Id is null)
            {
                return null;
            }

            var item = IoCUtility.GetInstance<IMediator>().Send(new GetMonth.Request(selectedValue.Value)).Result;

            return item;
        }

        [CanBeNull]
        public static Month TryGetSelectedMonth(DropDownListRequestModelHavingSelectedValueWithId dropDownList)
        {
            var selectedValue = dropDownList?.SelectedValue;
            if (selectedValue?.Id is null)
            {
                return null;
            }

            var item = IoCUtility.GetInstance<IMediator>().Send(new GetMonth.Request(selectedValue.Id)).Result;

            return item;
        }

        protected override DropDownListModel Handle(Request request)
        {
            var monthsOrderedByMonthNumber = GetMonthsOrderedByMonthNumber();
            return new DropDownListModel
            {
                SelectedValue = request.SelectedId.HasValue
                    ? GetItem(request.SelectedId)
                    : GetItem(request.Selected),
                Values = monthsOrderedByMonthNumber.Select(GetItem).ToList(),
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<DropDownListModel>
        {
            public Request(Month selected = null)
            {
                Selected = selected;
            }

            public Request(int selectedId)
            {
                SelectedId = selectedId;
            }

            public Month Selected { get; }
            public int? SelectedId { get; }
        }
    }
}