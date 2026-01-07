using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetDaysDropDownList : RequestHandler<GetDaysDropDownList.Request, DropDownListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetDaysDropDownList(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IEnumerable<int?> GetDaysOrderedByDayNumber()
        {
            return _mediator.Send(new GetDays.Request()).Result
                .Where(x => x.HasValue)
                .OrderBy(x => x.Value)
                .ToList();
        }

        [CanBeNull]
        public static KeyValue GetItem(int? x)
        {
            if (x is null)
            {
                return null;
            }

            return new KeyValue(x.Value, x.Value.ToString());
        }

        public static int? TryGetSelectedDayNumber(KeyValue keyValue)
        {
            if (keyValue.Id == 0)
            {
                return null;
            }

            return keyValue.Id;
        }

        [CanBeNull]
        public static int? TryGetSelectedDayNumber(SelectedValueWithId value)
        {
            if ((value?.Id ?? 0) == 0)
            {
                return null;
            }

            return value.Id;
        }

        protected override DropDownListModel Handle(Request request)
        {
            return new DropDownListModel
            {
                SelectedValue = GetItem(request.Selected),
                Values = GetDaysOrderedByDayNumber().Select(GetItem).ToList(),
                UseId = true
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<DropDownListModel>
        {
            public Request(int? selected = null)
            {
                Selected = selected;
            }

            public int? Selected { get; }
        }
    }
}