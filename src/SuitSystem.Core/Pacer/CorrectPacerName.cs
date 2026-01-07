using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Pacer
{
    [UsedImplicitly]
    public sealed class CorrectPacerName : RequestHandler<CorrectPacerName.Request, string>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public CorrectPacerName(
            IRepository repository)
        {
            _repository = repository;
        }

        private string GetCorrectedName(string pacerName)
        {
            var correction = _repository.TryGet(new GetBankruptcyPacerNameCorrectionByPacerName(pacerName));
            if (!(correction is null))
            {
                return correction.CorrectedName;
            }

            return pacerName;
        }

        protected override string Handle(Request request)
        {
            return GetCorrectedName(request.PacerName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(string pacerName)
            {
                PacerName = pacerName;
            }

            public string PacerName { get; }
        }
    }
}