using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyCaseTractList : RequestHandler<ConvertToBankruptcyCaseTractList.Request, IList<BankruptcyTract>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyCaseTractList(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IList<BankruptcyTract> Convert([NotNull] IList<EnterprisePropertyAccount> source)
        {
            var bankruptcyTracts = new List<BankruptcyTract>();
            foreach (var enterprisePropertyAccount in source)
            {
                var propertyAccountToMatch = enterprisePropertyAccount;
                var alreadyIncludedInMergedTract = bankruptcyTracts
                    .SelectMany(x => x.BankruptcyPropertyAccounts.Where(y => !y.Inactive))
                    .Any(x => x.AccountNumber == propertyAccountToMatch.AccountNumber);
                if (alreadyIncludedInMergedTract)
                {
                    continue;
                }

                var matchingPropertyAccounts = source
                    .Where(x => x.AccountNumber == propertyAccountToMatch.AccountNumber);
                bankruptcyTracts.Add(_mediator.Send(new ConvertToBankruptcyCaseTract.Request(matchingPropertyAccounts)).Result);
            }

            return bankruptcyTracts;
        }

        protected override IList<BankruptcyTract> Handle(Request request)
        {
            return Convert(request.EnterprisePropertyAccounts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<BankruptcyTract>>
        {
            public Request(IList<EnterprisePropertyAccount> source)
            {
                EnterprisePropertyAccounts = source;
            }

            public IList<EnterprisePropertyAccount> EnterprisePropertyAccounts { get; }
        }
    }
}