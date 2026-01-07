using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class UpdateCoPlaintiffAmounts : RequestHandler<UpdateCoPlaintiffAmounts.Request>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public UpdateCoPlaintiffAmounts(IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Update(Case @case, CalculationDate calculationDate)
        {
            @case.Tracts.SelectMany(x => x.TractCoPlaintiffs).ForEach(x => CalculateCurrentTotalDue(x, calculationDate));
        }

        private void Update(TractCoPlaintiff tractCoPlaintiff, CalculationDate calculationDate)
        {
            CalculateCurrentTotalDue(tractCoPlaintiff, calculationDate);
        }

        private void Update(Tract tract, CalculationDate calculationDate)
        {
            tract.TractCoPlaintiffs.ForEach(x => CalculateCurrentTotalDue(x, calculationDate));
        }

        private void CalculateCurrentTotalDue(TractCoPlaintiff tractCoPlaintiff, CalculationDate calculationDate)
        {
            _mediator.Send(new UpdateTractCoPlaintiffAmountCurrentTotalDues.Request(tractCoPlaintiff.TractCoPlaintiffAmounts, calculationDate)).Wait();
        }

        protected override void Handle(Request request)
        {
            var calculationDate = request.CalculationDate ?? _mediator.CurrentTaxCalculationDate();

            if (!(request.Case is null))
            {
                Update(request.Case, calculationDate);
            }
            else if (!(request.Tract is null))
            {
                Update(request.Tract, calculationDate);
            }
            else if (!(request.TractCoPlaintiff is null))
            {
                Update(request.TractCoPlaintiff, calculationDate);
            }
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request([NotNull] Case @case, CalculationDate calculationDate = null)
            {
                Case = @case;
                CalculationDate = calculationDate;
            }

            public Request([NotNull] TractCoPlaintiff tractCoPlaintiff, CalculationDate calculationDate = null)
            {
                TractCoPlaintiff = tractCoPlaintiff;
                CalculationDate = calculationDate;
            }

            public Request([NotNull] Tract tract, CalculationDate calculationDate = null)
            {
                Tract = tract;
                CalculationDate = calculationDate;
            }

            public Case Case { get; }
            public Tract Tract { get; }
            public TractCoPlaintiff TractCoPlaintiff { get; }
            public CalculationDate CalculationDate { get; }
        }
    }
}