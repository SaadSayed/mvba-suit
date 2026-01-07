using System.Collections.Generic;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class TryUpdateSuitAndBankruptcyAccountsLinkedToDataloadAccount : RequestHandler<TryUpdateSuitAndBankruptcyAccountsLinkedToDataloadAccount.Request>
    {
        private static readonly ILog messageProcessorLogger = LogManager.GetLogger(ChatMessageProcessorAppender.ConfigLabel);

        private const int BankruptcyFiledTotalsMonthsCutoff = 36;
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryUpdateSuitAndBankruptcyAccountsLinkedToDataloadAccount(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        public static string GetStrippedAccountNumber(string accountNumber)
        {
            return accountNumber.Replace("-", "").TrimStart('0', '-');
        }

        private void TryUpdateSuitAndBankruptcyAccounts(ICanChangeMvbaAndClientFields propertyAccount, IReadOnlyDictionary<string, List<AccountDataloadBaseTax>> manuallyEnteredSuitAccountsInJurisdiction, IReadOnlyDictionary<string, List<AccountDataloadBaseTax>> manuallyEnteredBankruptcyAccountsInJurisdiction)
        {
            var trimmedAccountNumber = GetStrippedAccountNumber(propertyAccount.AccountNumber);
            {
                if (manuallyEnteredSuitAccountsInJurisdiction.TryGetValue(trimmedAccountNumber, out var accounts))
                {
                    TryUpdateLinkedSuitAccounts(propertyAccount, accounts);
                }
            }

            {
                if (manuallyEnteredBankruptcyAccountsInJurisdiction.TryGetValue(trimmedAccountNumber, out var accounts))
                {
                    TryUpdateLinkedBankruptcyAccounts(propertyAccount, accounts);
                }
            }
        }

        private void TryUpdateLinkedBankruptcyAccounts(ICanChangeMvbaAndClientFields propertyAccount, IEnumerable<AccountDataloadBaseTax> accounts)
        {
            foreach (var account in accounts)
            {
                TryUpdateLinkedBankruptcyAccount(propertyAccount, account.DatabaseId);
            }
        }

        private void TryUpdateLinkedBankruptcyAccount(ICanChangeMvbaAndClientFields propertyAccount, int bankruptcyAccountId)
        {
            var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(bankruptcyAccountId);

            TryUpdateMvbaBankruptcyCaseNumber(propertyAccount, bankruptcyPropertyAccount);
        }

        private void TryUpdateMvbaBankruptcyCaseNumber(ICanChangeMvbaAndClientFields propertyAccount, BankruptcyPropertyAccount bankruptcyPropertyAccount)
        {
            if (bankruptcyPropertyAccount.EnterprisePropertyAccountId != propertyAccount.EnterprisePropertyAccountId)
            {
                _ravenDbMessageRepository.Save(new UpdateBankruptcyPropertyAccountDataloadAccountNumberAsync.Request(bankruptcyPropertyAccount.Id, propertyAccount.EnterprisePropertyAccountId), _mediator.CurrentUser().LoginName);
                messageProcessorLogger.Info("Dataload added link to account " + propertyAccount.EnterprisePropertyAccountId+" on bankruptcy property account " + bankruptcyPropertyAccount.Id+", CONTINUE");
                bankruptcyPropertyAccount.EnterprisePropertyAccountId = propertyAccount.EnterprisePropertyAccountId;
                _mediator.SaveToSqlServer(bankruptcyPropertyAccount);
            }

            var bankruptcyCase = bankruptcyPropertyAccount.BankruptcyTract.BankruptcyCase;
            if (propertyAccount.MvbaBankruptcyCaseNumber == bankruptcyCase.CaseNumber)
            {
                messageProcessorLogger.Info("Dataload account "+ propertyAccount.EnterprisePropertyAccountId+ " already has MvbaBankruptcyCaseNumber set to " + propertyAccount.MvbaBankruptcyCaseNumber+", STOP");
                return;
            }

            var status = bankruptcyCase.Status;
            if (status != BankruptcyStatusType.Pending && status != BankruptcyStatusType.PlanConfirmed)
            {
                messageProcessorLogger.Info("Bankruptcy case linked to account " + propertyAccount.EnterprisePropertyAccountId + " has status " + BankruptcyStatusType.PlanConfirmed.Description + ", STOP");
                return;
            }

            var dateFiled = bankruptcyCase.DateFiled;
            if (!dateFiled.HasValue)
            {
                messageProcessorLogger.Info("Bankruptcy case linked to account " + propertyAccount.EnterprisePropertyAccountId + " has null date-filed date, STOP");
                return;
            }

            var currentDate = _mediator.CurrentDate();
            if (dateFiled.Value < currentDate)
            {
                var totalMonths = dateFiled.Value.GetTotalMonthsBetween(currentDate);
                if (totalMonths >= BankruptcyFiledTotalsMonthsCutoff)
                {
                    messageProcessorLogger.Info("Bankruptcy case linked to account " + propertyAccount.EnterprisePropertyAccountId + " has date-filed date " + dateFiled.Value.ToShortDateString() + " ("+totalMonths+" months old), STOP");
                    return;
                }
            }

            if (bankruptcyPropertyAccount.Inactive)
            {
                messageProcessorLogger.Info("Bankruptcy Property Account "+ bankruptcyPropertyAccount.Id + " linked to account " + propertyAccount.EnterprisePropertyAccountId + " is inactive, STOP");
                return;
            }

            if (bankruptcyPropertyAccount.BankruptcyTract.Inactive)
            {
                messageProcessorLogger.Info("Bankruptcy Tract for Bankruptcy Property Account "+ bankruptcyPropertyAccount.Id + " linked to account " + propertyAccount.EnterprisePropertyAccountId + " is inactive, STOP");
                return;
            }

            propertyAccount.SetBankruptcyCaseNumber(bankruptcyCase.CaseNumber, InformationSource.MVBA);
            messageProcessorLogger.Info("Dataload updated bankruptcy case number on account " + propertyAccount.EnterprisePropertyAccountId + " to " + bankruptcyCase.CaseNumber);
            propertyAccount.History.Add(new PropertyAccountHistory
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                User = Messaging.Constants.DataloadUserLoginName,
                TypeCode = PropertyAccountHistoryType.LegalStatusInfo.Description,
                Description = $"Added Bankruptcy: {bankruptcyCase.CaseNumber}."
            });

            messageProcessorLogger.Info("Dataload updated bankruptcy history on account " + propertyAccount.EnterprisePropertyAccountId+", DONE");
        }

        private void TryUpdateLinkedSuitAccounts(ICanChangeMvbaAndClientFields propertyAccount, IEnumerable<AccountDataloadBaseTax> accounts)
        {
            foreach (var account in accounts)
            {
                TryUpdateLinkedSuitAccount(propertyAccount, account.DatabaseId);
            }
        }

        private void TryUpdateLinkedSuitAccount(ICanChangeMvbaAndClientFields propertyAccount, int suitAccountId)
        {
            var tractPropertyAccount = _mediator.GetTractPropertyAccount(suitAccountId);
            TryUpdateLinkedSuitAccount(propertyAccount, tractPropertyAccount);
        }

        private void TryUpdateLinkedSuitAccount(ICanChangeMvbaAndClientFields propertyAccount, TractPropertyAccount tractPropertyAccount)
        {
            var anythingChanged = tractPropertyAccount.EnterprisePropertyAccountId != propertyAccount.EnterprisePropertyAccountId;
            if (!anythingChanged)
            {
                return;
            }

            tractPropertyAccount.EnterprisePropertyAccountId = propertyAccount.EnterprisePropertyAccountId;
            _mediator.SaveToSqlServer(tractPropertyAccount);
        }

        protected override void Handle(Request request)
        {
            TryUpdateSuitAndBankruptcyAccounts(request.PropertyAccount, request.ManuallyEnteredSuitAccountsInJurisdiction, request.ManuallyEnteredBankruptcyAccountsInJurisdiction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(ICanChangeMvbaAndClientFields propertyAccount, IReadOnlyDictionary<string, List<AccountDataloadBaseTax>> manuallyEnteredSuitAccountsInJurisdiction, IReadOnlyDictionary<string, List<AccountDataloadBaseTax>> manuallyEnteredBankruptcyAccountsInJurisdiction)
            {
                PropertyAccount = propertyAccount;
                ManuallyEnteredSuitAccountsInJurisdiction = manuallyEnteredSuitAccountsInJurisdiction;
                ManuallyEnteredBankruptcyAccountsInJurisdiction = manuallyEnteredBankruptcyAccountsInJurisdiction;
            }

            public ICanChangeMvbaAndClientFields PropertyAccount { get; }
            public IReadOnlyDictionary<string, List<AccountDataloadBaseTax>> ManuallyEnteredSuitAccountsInJurisdiction { get; }
            public IReadOnlyDictionary<string, List<AccountDataloadBaseTax>> ManuallyEnteredBankruptcyAccountsInJurisdiction { get; }
        }
    }


    [UsedImplicitly]
    public sealed class UpdateBankruptcyPropertyAccountDataloadAccountNumberAsync : RequestHandler<UpdateBankruptcyPropertyAccountDataloadAccountNumberAsync.Request, Notification<ResultType>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyPropertyAccountDataloadAccountNumberAsync(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            var bpa = _mediator.TryGetBankruptcyPropertyAccount(request.BankruptcyPropertyAccountId);
            if (bpa is null)
            {
                return new Notification<ResultType>
                {
                    Item = ResultType.Processed
                };
            }

            bpa.EnterprisePropertyAccountId = request.EnterprisePropertyAccountId;
            _mediator.SaveToSqlServer(bpa);

            return new Notification<ResultType>
            {
                Item = ResultType.Processed
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.UpdateBankruptcyPropertyAccountEnterprisePropertyAccountId;
            public int BankruptcyPropertyAccountId { get; }
            public string EnterprisePropertyAccountId { get; }

            public Request(int bankruptcyPropertyAccountId, string enterprisePropertyAccountId)
            {
                BankruptcyPropertyAccountId = bankruptcyPropertyAccountId;
                EnterprisePropertyAccountId = enterprisePropertyAccountId;
            }

        }
    }

}