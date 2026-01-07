using System;
using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public sealed class GetDateIfComplete : RequestHandler<GetDateIfComplete.Request, DateTime?>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetDateIfComplete(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [CanBeNull]
        private DateTime? Get(int? day, string month, int? year)
        {
            var m = _mediator.Send(new GetMonth.Request(month)).Result;
            if (day.HasValue && !(m is null) && year.HasValue)
            {
                return new DateTime(year.Value, m.MonthNumber, day.Value);
            }

            return null;
        }

        protected override DateTime? Handle(Request request)
        {
            return Get(request.Day, request.Month, request.Year);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<DateTime?>
        {
            public Request(int? day, string month, int? year)
            {
                Day = day;
                Month = month;
                Year = year;
            }

            public int? Day { get; }
            public string Month { get; }
            public int? Year { get; }
        }
    }
}