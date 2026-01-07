using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyCaseTract : RequestHandler<ConvertToBankruptcyCaseTract.Request, BankruptcyTract>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyCaseTract(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyTract Convert(EnterprisePropertyAccount source)
        {
            var bankruptcyPropertyAccount = _mediator.Send(new ConvertToBankruptcyPropertyAccount.Request(source)).Result;
            var bankruptcyTract = Convert(new[] { bankruptcyPropertyAccount });
            return bankruptcyTract;
        }

        private BankruptcyTract Convert(IEnumerable<EnterprisePropertyAccount> source)
        {
            var bankruptcyPropertyAccounts = source.Select(x => _mediator.Send(new ConvertToBankruptcyPropertyAccount.Request(x)).Result).ToList();
            var bankruptcyTract = Convert(bankruptcyPropertyAccounts);
            return bankruptcyTract;
        }

        private BankruptcyTract Convert(IList<BankruptcyPropertyAccount> source)
        {
            var bankruptcyPropertyAccount = source.FirstOrDefault();
            if (bankruptcyPropertyAccount is null)
            {
                return new BankruptcyTract();
            }

            var bankruptcyTract = bankruptcyPropertyAccount.MapTo<BankruptcyTract>(p => p.Id);
            bankruptcyTract.AccountNumber = _mediator.Send(new GetBankruptcyPropertyAccountNumbersForDisplay.Request(source)).Result;
            source.ForEach(bankruptcyTract.BankruptcyPropertyAccounts.Add);
            return bankruptcyTract;
        }

        protected override BankruptcyTract Handle(Request request)
        {
            if (!(request.BankruptcyPropertyAccounts is null))
            {
                return Convert(request.BankruptcyPropertyAccounts);
            }

            if (!(request.EnterprisePropertyAccount is null))
            {
                return Convert(request.EnterprisePropertyAccount);
            }

            return Convert(request.EnterprisePropertyAccounts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyTract>
        {
            public Request([NotNull] IList<BankruptcyPropertyAccount> bankruptcyPropertyAccounts)
            {
                BankruptcyPropertyAccounts = bankruptcyPropertyAccounts;
            }

            public Request([NotNull] EnterprisePropertyAccount enterprisePropertyAccount)
            {
                EnterprisePropertyAccount = enterprisePropertyAccount;
            }

            public Request(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts)
            {
                EnterprisePropertyAccounts = enterprisePropertyAccounts;
            }

            public IEnumerable<EnterprisePropertyAccount> EnterprisePropertyAccounts { get; }
            public EnterprisePropertyAccount EnterprisePropertyAccount { get; }
            public IList<BankruptcyPropertyAccount> BankruptcyPropertyAccounts { get; }
        }
    }
}