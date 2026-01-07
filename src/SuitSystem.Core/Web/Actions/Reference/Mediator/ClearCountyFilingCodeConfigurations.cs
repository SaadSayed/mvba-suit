using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ClearCountyFilingCodeConfigurations : RequestHandler<ClearCountyFilingCodeConfigurations.Request>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public ClearCountyFilingCodeConfigurations(
            IRepository repository)
        {
            _repository = repository;
        }

        private void Clear(EFileTexasConfigurationType caseType, County county)
        {
            var eFileTexasFilingCodeConfigurations = county.EFileTexasFilingCodeConfigurations.Where(x => x.StateCourt is null && x.CaseType == caseType).ToList();
            foreach (var configuration in eFileTexasFilingCodeConfigurations)
            {
                county.EFileTexasFilingCodeConfigurations.Remove(configuration);
                _repository.Delete(configuration);
            }
        }

        protected override void Handle(Request request)
        {
            Clear(request.CaseType, request.County);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(EFileTexasConfigurationType caseType, County county)
            {
                CaseType = caseType;
                County = county;
            }

            public EFileTexasConfigurationType CaseType { get; }
            public County County { get; }
        }
    }
}