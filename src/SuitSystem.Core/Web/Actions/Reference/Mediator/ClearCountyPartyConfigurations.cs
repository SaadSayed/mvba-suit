using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ClearCountyPartyConfigurations : RequestHandler<ClearCountyPartyConfigurations.Request>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public ClearCountyPartyConfigurations(
            IRepository repository)
        {
            _repository = repository;
        }

        private void Clear(EFileTexasConfigurationType caseType, County county)
        {
            var eFileTexasPartyTypeConfigurations = county.EFileTexasPartyTypeConfigurations.Where(x => x.StateCourt is null && x.CaseType == caseType).ToList();
            foreach (var configuration in eFileTexasPartyTypeConfigurations)
            {
                county.EFileTexasPartyTypeConfigurations.Remove(configuration);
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