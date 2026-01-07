using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetBankruptciesForSuitCase : RequestHandler<GetBankruptciesForSuitCase.Request, List<PropertyAccountsInBankruptciesForCase>>
    {
        public const int MaxResultsToReturn = 1000;
        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptciesForSuitCase(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private List<PropertyAccountsInBankruptciesForCase> GetBankruptcies(Request request)
        {
            var @case = _mediator.TryGetSuitCase(request.CaseId);
            if (@case is null)
            {
                // "Case id not provided."
                return new List<PropertyAccountsInBankruptciesForCase>();
            }

            var propertyAccountsInBankruptcies = SearchByPropertyAccountEnterpriseId(@case);
            try
            {
                var searchByDefendantNameForBankruptcyCases = _mediator.Send(new SearchDebtors.Request(request.DefendantSearchTerms, MaxResultsToReturn - (uint)propertyAccountsInBankruptcies.Count)).Result;
                AddToPropertyAccountsInBankruptcies(@case, searchByDefendantNameForBankruptcyCases, propertyAccountsInBankruptcies);
            }
            catch (Exception exception)
            {
                aeridyAndDeveloperLogger.Error("This SearchDebtors search term (" + request.DefendantSearchTerms + ") threw " + exception);
            }

            try
            {
                var searchByPropertyAccountNumbersForBankruptcyCases = _mediator.Send(new SearchByMatchingPropertyAccountNumbers.Request(@case, MaxResultsToReturn - (uint)propertyAccountsInBankruptcies.Count)).Result;
                AddToPropertyAccountsInBankruptcies(@case, searchByPropertyAccountNumbersForBankruptcyCases, propertyAccountsInBankruptcies);
            }
            catch (Exception exception)
            {
                aeridyAndDeveloperLogger.Error("SearchByMatchingPropertyAccountNumbers for case (" + request.CaseId + ") threw " + exception);
            }

            return propertyAccountsInBankruptcies;
        }

        private void AddToPropertyAccountsInBankruptcies(Case @case, HashSet<int> bankruptcyCaseIds, ICollection<PropertyAccountsInBankruptciesForCase> propertyAccountsInBankruptcies)
        {
            if (!bankruptcyCaseIds.Any())
            {
                return;
            }

            var bankruptcyCases = _mediator.Send(new GetBankruptcyCasesForCaseIds.Request(bankruptcyCaseIds.ToList())).Result;
            bankruptcyCases.ForEach(x => AddToPropertyAccountsInBankruptciesIfNotPresent(@case, propertyAccountsInBankruptcies, x));
        }

        private static void AddToPropertyAccountsInBankruptciesIfNotPresent(Case @case, ICollection<PropertyAccountsInBankruptciesForCase> propertyAccountsInBankruptcies, BankruptcyCase bankruptcyCase)
        {
            if (propertyAccountsInBankruptcies.Select(x => x.BankruptcyCaseId).Contains(bankruptcyCase.Id))
            {
                return;
            }

            var tractPropertyAccounts = bankruptcyCase.BankruptcyTracts.SelectMany(x => x.BankruptcyPropertyAccounts).Select(account => $"{account.AccountNumber} ({account.LegalDescription})").Distinct();
            propertyAccountsInBankruptcies.Add(GetPropertyAccountsInBankruptcies(@case, tractPropertyAccounts, bankruptcyCase));
        }

        private static PropertyAccountsInBankruptciesForCase GetPropertyAccountsInBankruptcies(Case @case, IEnumerable<string> tractPropertyAccounts, BankruptcyCase bankruptcyCase)
        {
            var propertyAccountsInBankruptciesForCase = new PropertyAccountsInBankruptciesForCase
            {
                BankruptcyCaseId = bankruptcyCase.Id,
                AlreadyInSuit = bankruptcyCase.Cases.Contains(@case),
                BankruptcyCaseNumber = bankruptcyCase.CaseNumber,
                BankruptcyCaseStatus = $"{bankruptcyCase.Status.OrDefault().Description} {bankruptcyCase.StatusDate.DisplayAs_9_23_1976()}",
                PropertyAccountDetails = tractPropertyAccounts.Take(10).Join(";	")
            };
            if (!bankruptcyCase.Debtors.Any())
            {
                return propertyAccountsInBankruptciesForCase;
            }

            var debtors = bankruptcyCase.Debtors.ToList();
            var firstDebtor = debtors.First();
            propertyAccountsInBankruptciesForCase.Debtors = firstDebtor.Name;
            var firstDebtorAddress = firstDebtor.Address;
            propertyAccountsInBankruptciesForCase.DebtorAddress = firstDebtorAddress?.FormatUsingCommaSeparator() ?? "";

            if (debtors.Count > 1)
            {
                var secondDebtor = debtors.Skip(1).First();
                propertyAccountsInBankruptciesForCase.Debtors = propertyAccountsInBankruptciesForCase.Debtors + " and " + secondDebtor.Name;
                var secondDebtorAddress = secondDebtor.Address;
                if (firstDebtorAddress?.Street != secondDebtorAddress?.Street)
                {
                    propertyAccountsInBankruptciesForCase.DebtorAddress = propertyAccountsInBankruptciesForCase.DebtorAddress + "; " + (secondDebtorAddress?.FormatUsingCommaSeparator() ?? "");
                }
            }

            return propertyAccountsInBankruptciesForCase;
        }

        private List<PropertyAccountsInBankruptciesForCase> SearchByPropertyAccountEnterpriseId(Case @case)
        {
            var propertyAccounts = @case.Tracts
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .Where(x => !(x.EnterprisePropertyAccountId is null));
            var bankruptcyCaseGroups = propertyAccounts
                .Select(x =>
                {
                    var bankruptcyPropertyAccount = _repository.GetAll(new GetMultipleDomainEntitiesByEnterprisePropertyAccountId<BankruptcyPropertyAccount>(x.EnterprisePropertyAccountId))
                        .OrderByDescending(y => y.BankruptcyTract.BankruptcyCase.CreateDate)
                        .FirstOrDefault(y => !y.Inactive);
                    if (!(bankruptcyPropertyAccount is null))
                    {
                        return new
                        {
                            TractPropertyAccount = x,
                            bankruptcyPropertyAccount.BankruptcyTract.BankruptcyCase
                        };
                    }

                    return null;
                })
                .Where(x => !(x is null))
                .GroupBy(x => x.BankruptcyCase);

            var propertyAccountsInBankruptciesForCases = bankruptcyCaseGroups
                .Select(x =>
                {
                    var tractPropertyAccounts = x.Select(y => y.TractPropertyAccount).Select(account => $"{account.AccountNumber} ({account.LegalDescription})").Distinct();
                    var bankruptcyCase = x.Key;
                    var propertyAccountsInBankruptciesForCase = GetPropertyAccountsInBankruptcies(@case, tractPropertyAccounts, bankruptcyCase);
                    return propertyAccountsInBankruptciesForCase;
                })
                .ToList();
            return propertyAccountsInBankruptciesForCases;
        }

        protected override List<PropertyAccountsInBankruptciesForCase> Handle(Request request)
        {
            return GetBankruptcies(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<PropertyAccountsInBankruptciesForCase>>
        {
            public Request(int caseId, string defendantSearchTerms)
            {
                CaseId = caseId;
                DefendantSearchTerms = defendantSearchTerms;
            }

            public int CaseId { get; }
            public string DefendantSearchTerms { get; }
        }
    }
}