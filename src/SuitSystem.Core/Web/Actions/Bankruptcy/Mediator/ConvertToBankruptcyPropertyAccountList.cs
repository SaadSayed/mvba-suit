using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyPropertyAccountList : RequestHandler<ConvertToBankruptcyPropertyAccountList.Request, IList<BankruptcyPropertyAccount>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyPropertyAccountList(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IList<BankruptcyPropertyAccount> Convert([NotNull] IList<EnterprisePropertyAccount> source)
        {
            var bankruptcyPropertyAccounts = new List<BankruptcyPropertyAccount>();
            foreach (var enterprisePropertyAccount in source)
            {
                var propertyAccountToMatch = enterprisePropertyAccount;
                var alreadyInList = bankruptcyPropertyAccounts
                    .Where(y => !y.Inactive)
                    .Any(x => x.AccountNumber == propertyAccountToMatch.AccountNumber);
                if (alreadyInList)
                {
                    continue;
                }

                bankruptcyPropertyAccounts.Add(_mediator.Send(new ConvertToBankruptcyPropertyAccount.Request(enterprisePropertyAccount)).Result);
            }

            return bankruptcyPropertyAccounts;
        }

        protected override IList<BankruptcyPropertyAccount> Handle(Request request)
        {
            return Convert(request.EnterprisePropertyAccounts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<BankruptcyPropertyAccount>>
        {
            public Request(IList<EnterprisePropertyAccount> source)
            {
                EnterprisePropertyAccounts = source;
            }

            public IList<EnterprisePropertyAccount> EnterprisePropertyAccounts { get; }
        }
    }
}