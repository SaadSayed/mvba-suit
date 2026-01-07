using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyPacerNameCorrectionModel : RequestHandler<ConvertToBankruptcyPacerNameCorrectionModel.Request, BankruptcyPacerNameCorrectionModel>
    {
        private static BankruptcyPacerNameCorrectionModel Convert(BankruptcyPacerNameCorrection source)
        {
            var model = new BankruptcyPacerNameCorrectionModel
            {
                Id = source.Id.ToString(),
                CorrectedName = source.CorrectedName,
                PacerName = source.PacerName
            };
            return model;
        }

        protected override BankruptcyPacerNameCorrectionModel Handle(Request request)
        {
            return Convert(request.BankruptcyPacerNameCorrection);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyPacerNameCorrectionModel>
        {
            public Request(BankruptcyPacerNameCorrection bankruptcyPacerNameCorrection)
            {
                BankruptcyPacerNameCorrection = bankruptcyPacerNameCorrection;
            }

            public BankruptcyPacerNameCorrection BankruptcyPacerNameCorrection { get; }
        }
    }
}