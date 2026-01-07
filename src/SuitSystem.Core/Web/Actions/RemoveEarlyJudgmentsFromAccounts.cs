using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class RemoveEarlyJudgmentsFromAccounts : RequestHandler<RemoveEarlyJudgmentsFromAccounts.Request, RemoveEarlyJudgmentsFromAccountsResult>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public RemoveEarlyJudgmentsFromAccounts(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Remove()
        {
            var enterprisePropertyAccountNumbers = _mediator.Send(new GetPropertyAccountsWithEarlyJudgments.Request()).Result
                .Select(x => x.EnterprisePropertyAccountId)
                .ToList();
            var count = 0;
            var user = _mediator.CurrentUser().Key;
            var dateTime = _mediator.CurrentDateTime().ConvertLocalToUTCDateTime();
            foreach (var enterprisePropertyAccountNumber in enterprisePropertyAccountNumbers)
            {
                var propertyAccount = _mediator.TryGetEnterprisePropertyAccount(enterprisePropertyAccountNumber);

                var judgmentDate = propertyAccount?.GetJudgmentDate();
                if (judgmentDate is null)
                {
                    continue;
                }

                if (propertyAccount.TaxRecords.Count == 0)
                {
                    continue;
                }

                propertyAccount.History.Add(new PropertyAccountHistory
                {
                    CreateDate = dateTime,
                    EventDate = dateTime,
                    Description = "Outdated judgment removed on " + dateTime.DisplayAs_9_23_1976() + ": Cause Number " + propertyAccount.GetSuitCauseNumber() + " (" + judgmentDate.DisplayAs_9_23_1976() + ")",
                    User = user,
                    TypeCode = PropertyAccountHistoryType.Suit.Description
                });

                propertyAccount.SetJudgmentDate(null, InformationSource.TaxOffice);
                propertyAccount.SetJudgmentDate(null, InformationSource.MVBA);
                propertyAccount.SetSuitCauseNumber(null, InformationSource.TaxOffice);
                propertyAccount.SetSuitCauseNumber(null, InformationSource.MVBA);
                _mediator.SaveToRavenDb(propertyAccount);
                count += 1;
            }

            return Alert.Success(count + " " + count.ChooseSingularOrPlural("account", "accounts") + " updated.");
        }

        protected override RemoveEarlyJudgmentsFromAccountsResult Handle(Request request)
        {
            return new RemoveEarlyJudgmentsFromAccountsResult
            {
                Alert = Remove()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<RemoveEarlyJudgmentsFromAccountsResult>
        {
        }
    }
}