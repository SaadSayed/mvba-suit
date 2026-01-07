using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class LinkAccountToBankruptcy : RequestHandler<LinkAccountToBankruptcy.Request>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public LinkAccountToBankruptcy(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Link(BankruptcyCase bankruptcyCase, EnterprisePropertyAccount enterprisePropertyAccount)
        {
            // created tract or tract property account from enterprise property account
            // link tne enterprise property account to the case
            if (!(bankruptcyCase.CaseNumber is null))
            {
                enterprisePropertyAccount.SetBankruptcyCaseNumber(bankruptcyCase.CaseNumber, InformationSource.MVBA);
            }

            if (bankruptcyCase.DateFiled.HasValue)
            {
                var propertyAccountHistory = new PropertyAccountHistory
                {
                    CreateDate = _mediator.CurrentDate(),
                    User = _mediator.CurrentUser().Key,
                    Description = $"Bankruptcy Filed ({bankruptcyCase.CaseNumber})",
                    EventDate = bankruptcyCase.DateFiled.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC()
                };

                enterprisePropertyAccount.History.Add(propertyAccountHistory);
            }

            _mediator.SaveToRavenDb(enterprisePropertyAccount);
        }

        protected override void Handle(Request request)
        {
            Link(request.BankruptcyCase, request.EnterprisePropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request([NotNull] BankruptcyCase bankruptcyCase, [NotNull] EnterprisePropertyAccount enterprisePropertyAccount)
            {
                BankruptcyCase = bankruptcyCase;
                EnterprisePropertyAccount = enterprisePropertyAccount;
            }

            public BankruptcyCase BankruptcyCase { get; }
            public EnterprisePropertyAccount EnterprisePropertyAccount { get; }
        }
    }
}