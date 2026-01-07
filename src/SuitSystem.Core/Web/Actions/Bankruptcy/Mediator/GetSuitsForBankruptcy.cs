using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetSuitsForBankruptcy : RequestHandler<GetSuitsForBankruptcy.Request, List<PropertyAccountInSuitsForBankruptcyAngularModel>>
    {
        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitsForBankruptcy(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private List<PropertyAccountInSuitsForBankruptcyAngularModel> GetSuits(Request request)
        {
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.Id);

            var propertyAccountsInSuits = SearchByPropertyAccountEnterpriseId(bankruptcyCase);
            try
            {
                var searchByDefendantNameForSuits = _mediator.Send(new GetSuitsByDefendantNames.Request(request.DebtorSearchTerms)).Result;
                AddToPropertyAccountsInSuits(bankruptcyCase, searchByDefendantNameForSuits, propertyAccountsInSuits);
            }
            catch (Exception exception)
            {
                var subject = "SearchByDefendants search term (" + request.DebtorSearchTerms + ") threw an exception";
                aeridyAndDeveloperLogger.Error(subject, exception);
            }

            try
            {
                var searchByPropertyAccountNumbersForBankruptcyCases = SearchByPropertyAccountNumbers(bankruptcyCase);
                AddToPropertyAccountsInSuits(bankruptcyCase, searchByPropertyAccountNumbersForBankruptcyCases, propertyAccountsInSuits);
            }
            catch (Exception exception)
            {
                var subject = "SearchByPropertyAccountNumbers for bankruptcy case (" + request.Id + ") threw an exception";
                aeridyAndDeveloperLogger.Error(subject, exception);
            }

            return propertyAccountsInSuits;
        }

        private void AddToPropertyAccountsInSuits(BankruptcyCase bankruptcyCase, HashSet<int> caseIds, ICollection<PropertyAccountInSuitsForBankruptcyAngularModel> propertyAccountsInSuits)
        {
            if (caseIds.Any())
            {
                var suits = _mediator.Send(new GetSuitCasesForSuitCaseIds.Request(caseIds.ToList())).Result;
                suits.ForEach(x => AddToPropertyAccountsInSuitsIfNotPresent(bankruptcyCase, propertyAccountsInSuits, x));
            }
        }

        private static void AddToPropertyAccountsInSuitsIfNotPresent(BankruptcyCase bankruptcyCase, ICollection<PropertyAccountInSuitsForBankruptcyAngularModel> propertyAccountsInSuits, Case @case)
        {
            if (!propertyAccountsInSuits.Select(x => x.CaseId).Contains(@case.Id))
            {
                var tractPropertyAccounts = @case.Tracts
                    .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                    .Select(account => $"{account.AccountNumber} ({account.LegalDescription})")
                    .Distinct();
                propertyAccountsInSuits.Add(GetPropertyAccountsInSuits(bankruptcyCase, tractPropertyAccounts, @case));
            }
        }

        private static PropertyAccountInSuitsForBankruptcyAngularModel GetPropertyAccountsInSuits(BankruptcyCase bankruptcyCase, IEnumerable<string> tractPropertyAccounts, Case @case)
        {
            var suits = new PropertyAccountInSuitsForBankruptcyAngularModel
            {
                CaseId = @case.Id,
                AlreadyInBankruptcy = bankruptcyCase.Cases.Contains(@case),
                CaseNumber = @case.GetCaseNumber(),
                Defendants = @case.Defendants.Select(x => x.Name).Take(10).Join(", ")
            };

            var caseStatus = @case.LastCaseEvent;
            suits.CaseStatus = caseStatus is null ? "" : $"{caseStatus.Event.GetCaseEventDescription()} {caseStatus.EventDate.DisplayAs_9_23_1976()}";

            suits.PropertyAccountDetails = tractPropertyAccounts.Take(10).Join(";	");
            return suits;
        }

        private List<PropertyAccountInSuitsForBankruptcyAngularModel> SearchByPropertyAccountEnterpriseId(BankruptcyCase bankruptcyCase)
        {
            var propertyAccounts = bankruptcyCase.BankruptcyTracts
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .Where(x => !(x.EnterprisePropertyAccountId is null))
                .ToList();
            var caseGroups = propertyAccounts
                .Select(x =>
                {
                    var tractPropertyAccount = _repository.GetAll(new GetMultipleDomainEntitiesByEnterprisePropertyAccountId<TractPropertyAccount>(x.EnterprisePropertyAccountId))
                        .OrderByDescending(y => y.Tract.Case.DateCreated)
                        .FirstOrDefault(y => !y.Inactive);
                    if (!(tractPropertyAccount is null))
                    {
                        return new
                        {
                            BankruptcyPropertyAccount = x,
                            tractPropertyAccount.Tract.Case
                        };
                    }

                    return null;
                })
                .Where(x => !(x is null))
                .GroupBy(x => x.Case);

            var propertyAccountsInSuitsForBankruptcies = caseGroups
                .Select(x =>
                {
                    var bankruptcyPropertyAccounts = x.Select(y => y.BankruptcyPropertyAccount).Select(account => $"{account.AccountNumber} ({account.LegalDescription})").Distinct();
                    var @case = x.Key;
                    var propertyAccountInSuitsForBankruptcy = GetPropertyAccountsInSuits(bankruptcyCase, bankruptcyPropertyAccounts, @case);
                    return propertyAccountInSuitsForBankruptcy;
                })
                .ToList();
            return propertyAccountsInSuitsForBankruptcies;
        }

        private HashSet<int> SearchByPropertyAccountNumbers(BankruptcyCase bankruptcyCase)
        {
            var matchingCaseIds = new HashSet<int>();
            var bankruptcyPropertyAccounts = bankruptcyCase.BankruptcyTracts
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .ToList();
            if (bankruptcyPropertyAccounts.Any())
            {
                var propertyAccountList = bankruptcyPropertyAccounts
                    .Select(x => x.AccountNumber)
                    .ToList();

                var result = _repository.GetAll(new GetSuitTractPropertyAccountsWithMatchingAccountNumbersQuery(propertyAccountList));

                var caseIds = result.Select(x => x.Tract).Select(x => x.Case).Distinct().ToList();
                caseIds.ForEach(x => matchingCaseIds.Add(x.Id));
            }

            return matchingCaseIds;
        }

        protected override List<PropertyAccountInSuitsForBankruptcyAngularModel> Handle(Request request)
        {
            return GetSuits(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<PropertyAccountInSuitsForBankruptcyAngularModel>>
        {
            public Request(int id, [CanBeNull] string debtorSearchTerms)
            {
                Id = id;
                DebtorSearchTerms = debtorSearchTerms;
            }

            public int Id { get; set; }
            [CanBeNull]
            public string DebtorSearchTerms { get; set; }
        }
    }
}