using System;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class ConvertToDateTime : RequestHandler<ConvertToDateTime.Request, DateTime?>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToDateTime(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DateTime? Convert(int? year, string monthName, int? day)
        {
            DateTime? date = null;
            if (!(year is null) && !(monthName is null) && !(day is null) && year >= Constants.Years.MinDateYear)
            {
                try
                {
                    date = new DateTime(year.Value, _mediator.Send(new GetMonth.Request(monthName)).Result.MonthNumber, day.Value);
                }
//// ReSharper disable EmptyGeneralCatchClause
                catch
//// ReSharper restore EmptyGeneralCatchClause
                {
                }
            }

            return date;
        }

        protected override DateTime? Handle(Request request)
        {
            return Convert(request.Year, request.MonthName, request.Day);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DateTime?>
        {
            public Request(int? year, string monthName, int? day)
            {
                Year = year;
                MonthName = monthName;
                Day = day;
            }

            public int? Year { get; }
            public string MonthName { get; }
            public int? Day { get; }
        }
    }
}