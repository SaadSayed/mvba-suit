using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetMonth : RequestHandler<GetMonth.Request, Month>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetMonth(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Month Get(string month)
        {
            return _mediator.Send(new GetMonths.Request()).Result.FirstOrDefault(x => x.MonthName.Equals(month, StringComparison.OrdinalIgnoreCase));
        }

        public Month Get(int month)
        {
            return _mediator.Send(new GetMonths.Request()).Result.FirstOrDefault(x => x.MonthNumber == month);
        }

        protected override Month Handle(Request request)
        {
            return !string.IsNullOrEmpty(request.MonthName) ? Get(request.MonthName) : Get(request.MonthNumber);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Month>
        {
            public Request(string monthName)
            {
                MonthName = monthName;
            }

            public Request(int monthNumber)
            {
                MonthNumber = monthNumber;
            }

            public Request([NotNull] SelectedValueWithKey model)
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                MonthNumber = int.Parse(model.Key);
            }
            public Request(SelectedValueWithId model)
            {
                MonthNumber = model.Id;
            }

            public int MonthNumber { get; }
            public string MonthName { get; }
        }
    }
}