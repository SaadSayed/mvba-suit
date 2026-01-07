using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class ValidateDate : RequestHandler<ValidateDate.Request, Notification>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ValidateDate(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Notification Validate(int? year, string monthName, int? day, string dateDescription)
        {
            return Validate(year, monthName is null ? (int?)null : _mediator.Send(new GetMonth.Request(monthName)).Result.MonthNumber, day, dateDescription);
        }

        public static Notification Validate(int? year, int? month, int? day, string dateDescription)
        {
            if (!(day is null))
            {
                if (day.Value < 1)
                {
                    return Notification.ErrorFor(dateDescription + " day cannot be less than " + 1 + ".");
                }

                if (day.Value > 31)
                {
                    return Notification.ErrorFor(dateDescription + " day cannot be greater than " + 31 + ".");
                }
            }

            if (!(month is null))
            {
                if (month.Value < 1)
                {
                    return Notification.ErrorFor(dateDescription + " Month cannot be less than " + 1 + ".");
                }

                if (month.Value > 12)
                {
                    return Notification.ErrorFor(dateDescription + " Month cannot be greater than " + 12 + ".");
                }
            }

            if (!(year is null))
            {
                if (year.Value < Constants.Years.MinDateYear)
                {
                    return Notification.ErrorFor(dateDescription + " year cannot be less than " + Constants.Years.MinDateYear + ".");
                }

                if (year.Value > Constants.Years.MaxDateYear)
                {
                    return Notification.ErrorFor(dateDescription + " year cannot be greater than " + Constants.Years.MaxDateYear + ".");
                }

                if (!(day is null) && !(month is null))
                {
                    try
                    {
//// ReSharper disable ObjectCreationAsStatement
                        new DateTime(year.Value, month.Value, day.Value);
//// ReSharper restore ObjectCreationAsStatement
                    }
                    catch (Exception)
                    {
                        return Notification.ErrorFor(dateDescription + " day/month/year combination is invalid.");
                    }
                }
            }

            return Notification.Empty;
        }

        protected override Notification Handle(Request request)
        {
            return request.ExpectMonthName
                ? Validate(request.Year, request.MonthName, request.Day, request.DateDescription)
                : Validate(request.Year, request.MonthNumber, request.Day, request.DateDescription);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(int? year, string monthName, int? day, string dateDescription)
            {
                Year = year;
                MonthName = monthName;
                Day = day;
                DateDescription = dateDescription;
                ExpectMonthName = true;
            }

            public Request(int? year, int? monthNumber, int? day, string dateDescription)
            {
                Year = year;
                MonthNumber = monthNumber;
                Day = day;
                DateDescription = dateDescription;
            }

            public int? Year { get; }
            public int? MonthNumber { get; }
            public string MonthName { get; }
            public int? Day { get; }
            public string DateDescription { get; }

            public bool ExpectMonthName { get; }
        }
    }
}