using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class ParseCalculationDate : RequestHandler<ParseCalculationDate.Request, CalculationDate>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ParseCalculationDate(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CalculationDate Parse(string calculationDate)
        {
            var date = calculationDate.Split('/');
            var currentDateTime = _mediator.CurrentDateTime();
            if (!int.TryParse(date[0], out var month))
            {
                month = currentDateTime.Month;
            }

            if (!int.TryParse(date[1], out var year))
            {
                year = currentDateTime.Year;
            }

            var calcDate = new CalculationDate(year:year, month:month);
            return calcDate;
        }

        protected override CalculationDate Handle(Request request)
        {
            return Parse(request.CalculationDate);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CalculationDate>
        {
            public Request(string calculationDate)
            {
                CalculationDate = calculationDate;
            }

            public string CalculationDate { get; }
        }
    }
}