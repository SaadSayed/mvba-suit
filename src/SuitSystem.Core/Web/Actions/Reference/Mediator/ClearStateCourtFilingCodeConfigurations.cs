using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ClearStateCourtFilingCodeConfigurations : RequestHandler<ClearStateCourtFilingCodeConfigurations.Request>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public ClearStateCourtFilingCodeConfigurations(
            IRepository repository)
        {
            _repository = repository;
        }

        private void Clear(EFileTexasConfigurationType caseType, StateCourt stateCourt, County county)
        {
            var eFileTexasFilingCodeConfigurations = stateCourt.EFileTexasFilingCodeConfigurations.Where(x => x.County == county && x.CaseType == caseType).ToList();
            foreach (var configuration in eFileTexasFilingCodeConfigurations)
            {
                stateCourt.EFileTexasFilingCodeConfigurations.Remove(configuration);
                county.EFileTexasFilingCodeConfigurations.Remove(configuration);
                _repository.Delete(configuration);
            }
        }

        protected override void Handle(Request request)
        {
            Clear(request.CaseType, request.StateCourt, request.County);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(EFileTexasConfigurationType caseType, StateCourt stateCourt, County county)
            {
                CaseType = caseType;
                StateCourt = stateCourt;
                County = county;
            }

            public EFileTexasConfigurationType CaseType { get; }
            public StateCourt StateCourt { get; }
            public County County { get; }
        }
    }
}