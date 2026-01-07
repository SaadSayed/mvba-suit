using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class UpdateSuitCaseTaxes : RequestHandler<UpdateSuitCaseTaxes.Request>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public UpdateSuitCaseTaxes(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public void CalculateTaxes(Case @case, bool includeSuitFees, CalculationDate calculationDate)
        {
            @case.Tracts
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .ForEach(x => _mediator.Send(new SetCurrentTotalDue.Request(x, includeSuitFees, calculationDate, @case.JudgmentDate)).Wait());
        }

        protected override void Handle(Request request)
        {
            CalculateTaxes(request.Case, request.IncludeSuitFees, request.CalculationDate);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request([NotNull] Case @case, bool includeSuitFees, CalculationDate calculationDate)
            {
                Case = @case;
                IncludeSuitFees = includeSuitFees;
                CalculationDate = calculationDate;
            }

            public Case Case { get; }
            public bool IncludeSuitFees { get; }
            public CalculationDate CalculationDate { get; }
        }
    }
}