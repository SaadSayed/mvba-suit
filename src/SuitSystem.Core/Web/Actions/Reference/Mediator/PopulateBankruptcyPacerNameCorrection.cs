using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateBankruptcyPacerNameCorrection : RequestHandler<PopulateBankruptcyPacerNameCorrection.Request, Alert>
    {
        private static Alert Populate(IHavePopulateBankruptcyPacerNameCorrectionFields source, BankruptcyPacerNameCorrection pacerNameCorrection)
        {
            if (!source.IsValid<BankruptcyPacerNameCorrection>(out var alert))
            {
                return alert;
            }

            pacerNameCorrection.PacerName = source.PacerName;
            pacerNameCorrection.CorrectedName = source.CorrectedName;

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.Dest);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateBankruptcyPacerNameCorrectionFields source, BankruptcyPacerNameCorrection dest)
            {
                Source = source;
                Dest = dest;
            }

            public IHavePopulateBankruptcyPacerNameCorrectionFields Source { get; }
            public BankruptcyPacerNameCorrection Dest { get; }
        }
    }
}