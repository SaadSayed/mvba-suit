using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSuitCaseTractList : RequestHandler<ConvertToSuitCaseTractList.Request, IList<Tract>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSuitCaseTractList(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public IList<Tract> Convert([NotNull] IList<EnterprisePropertyAccount> source)
        {
            var tracts = new List<Tract>();
            foreach (var enterprisePropertyAccount in source)
            {
                var propertyAccountToMatch = enterprisePropertyAccount;
                var alreadyIncludedInMergedTract = tracts
                    .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                    .Any(x => x.AccountNumber == propertyAccountToMatch.AccountNumber);
                if (alreadyIncludedInMergedTract)
                {
                    continue;
                }

                var matchingPropertyAccounts = source
                    .Where(x => x.AccountNumber == propertyAccountToMatch.AccountNumber);
                tracts.Add(_mediator.Send(new ConvertToSuitCaseTract.Request(matchingPropertyAccounts)).Result);
            }

            return tracts;
        }

        protected override IList<Tract> Handle(Request request)
        {
            return Convert(request.EnterprisePropertyAccounts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<Tract>>
        {
            public Request([NotNull] IList<EnterprisePropertyAccount> enterprisePropertyAccounts)
            {
                EnterprisePropertyAccounts = enterprisePropertyAccounts;
            }

            public IList<EnterprisePropertyAccount> EnterprisePropertyAccounts { get; }
        }
    }
}