using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class LinkAccountToSuit : RequestHandler<LinkAccountToSuit.Request>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public LinkAccountToSuit(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Link(Case @case, EnterprisePropertyAccount enterprisePropertyAccount)
        {
            if (!(@case.CauseNumber is null) && !@case.FileDate.HasValue)
            {
                return; // nothing to do
            }

            // created tract or tract property account from enterprise property account
            // link tne enterprise property account to the case
            if (!(@case.CauseNumber is null))
            {
                enterprisePropertyAccount.SetSuitCauseNumber(@case.CauseNumber, InformationSource.MVBA);
            }

            if (@case.FileDate.HasValue)
            {
                var propertyAccountHistory = new PropertyAccountHistory
                {
                    CreateDate = _mediator.CurrentDate(),
                    User = _mediator.CurrentUser().Key,
                    Description = $"Suit Filed ({@case.CauseNumber})",
                    EventDate = @case.FileDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC()
                };

                enterprisePropertyAccount.History.Add(propertyAccountHistory);
            }

            _mediator.SaveToRavenDb(enterprisePropertyAccount);
        }

        protected override void Handle(Request request)
        {
            Link(request.Case, request.EnterprisePropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request([NotNull] Case @case, [NotNull] EnterprisePropertyAccount enterprisePropertyAccount)
            {
                Case = @case;
                EnterprisePropertyAccount = enterprisePropertyAccount;
            }

            public Case Case { get; }
            public EnterprisePropertyAccount EnterprisePropertyAccount { get; }
        }
    }
}