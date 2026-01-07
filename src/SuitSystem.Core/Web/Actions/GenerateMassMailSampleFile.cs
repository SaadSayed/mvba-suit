using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateMassMailSampleFile : RequestHandler<GenerateMassMailSampleFile.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateMassMailSampleFile(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var numberOfMonths = request.NumberOfMonths.ToInt32();
            if (numberOfMonths < 1 || numberOfMonths > 3)
            {
                return Alert.Failure("Number of Months should be 1, 2, or 3.");
            }

            var asyncRequest = request.MapToRequest<GenerateMassMailSampleFileAsync.Request>();
            asyncRequest.User = _mediator.CurrentUser().LoginName;
            _ravenDbMessageRepository.Save(asyncRequest, asyncRequest.User);
            return Alert.Success("The sample file generation has been queued.");
        }

        [ExportTsInterface, TsIgnoreBase, System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month)]
            public string CalculationMonth { get; set; }
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string CalculationYear { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Digits)]
            public string NumberOfMonths { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
            public string LetterDate { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
            public string CutOffDate { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
            public string DeadlineDate { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
            public string TaxCodeDate { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string TaxCodeYear { get; set; }
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> JurisdictionLetterDefaultIds { get; set; } = new List<string>();
        }
    }

    [UsedImplicitly]
    public sealed class GenerateMassMailSampleFileAsync : RequestHandler<GenerateMassMailSampleFileAsync.Request, Notification<ResultType>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateMassMailSampleFileAsync(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private Notification<ResultType> Generate(Request request)
        {
            // fetch "sample accounts" for each requested jurisdiction
            // 1) an account that owes in exactly 1 subjurisdiction
            // 2) an account that owes in multiple subjurisdictions
            var jurisdictionLetterDefaults = request.JurisdictionLetterDefaultIds
                .Select(x => _ravenDbRepository.Get<RavenJurisdictionLetterDefault>(x))
                .ToList();
            var jurisdictionMassMailDefaultLookup = jurisdictionLetterDefaults
                .Select(x => x.JurisdictionKey).Distinct()
                .Select(x => _ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(x))
                // ReSharper disable once PossibleNullReferenceException
                .ToDictionary(x => x.JurisdictionKey);

            var jurisdictionLetterDefaultModels = jurisdictionLetterDefaults
                .Select(x => _mediator.Send(new ConvertToJurisdictionLetterDefaultModel.Request(x, jurisdictionMassMailDefaultLookup[x.JurisdictionKey])).Result)
                .ToList();
            var groupedByJurisdictionKey = jurisdictionLetterDefaultModels.GroupBy(x => RavenJurisdictionLetterDefault.SplitId(x.Id).JurisdictionKey).ToList();
            IList<EnterprisePropertyAccount> accounts = new List<EnterprisePropertyAccount>();
            var accountNumberToJurisdictionLetterDefaultModel = new Dictionary<string, JurisdictionLetterDefaultModel>();
            var ownerCounter = 1;

            foreach (var group in groupedByJurisdictionKey)
            {
                foreach (var (jurisdictionLetterDefault, ownerWithSingle, ownerWithMultiple) in GetSampleAccountsForJurisdiction(group.Key, group.ToList()))
                {
                    if (!(ownerWithSingle is null))
                    {
                        var propertyCounter = 1;
                        foreach (var account in ownerWithSingle)
                        {
                            // ReSharper disable once PossibleNullReferenceException
                            account.CurrentOwner.Name = "SAMPLE S TAXPAYER " + ownerCounter;
                            // ReSharper disable once PossibleNullReferenceException
                            account.CurrentOwner.Address.CareOf = "% Other Person " + ownerCounter;
                            account.LegalDescription = "PROPERTY DESCRIPTION " + propertyCounter;
                            accountNumberToJurisdictionLetterDefaultModel.Add(account.EnterprisePropertyAccountId, jurisdictionLetterDefault);
                            accounts.Add(account);
                            propertyCounter++;
                        }

                        ownerCounter++;
                    }

                    if (!(ownerWithMultiple is null))
                    {
                        var propertyCounter = 1;
                        var currentOwnerName = "SAMPLE M TAXPAYER " + ownerCounter;
                        const string addressCareOf = "";
                        foreach (var account in ownerWithMultiple.OrderBy(x => x.AccountNumber))
                        {
                            // ReSharper disable once PossibleNullReferenceException
                            account.CurrentOwner.Name = currentOwnerName;
                            // ReSharper disable once PossibleNullReferenceException
                            account.CurrentOwner.Address.CareOf = addressCareOf;
                            account.LegalDescription = "PROPERTY DESCRIPTION " + propertyCounter;
                            accountNumberToJurisdictionLetterDefaultModel.Add(account.EnterprisePropertyAccountId, jurisdictionLetterDefault);
                            accounts.Add(account);
                            propertyCounter++;
                        }

                        ownerCounter++;
                    }
                }
            }

            // apply info from the request
            var ravenWorkOrder = new RavenWorkOrder
            {
                CalculationMonth = request.CalculationMonth.TryGetMonth() ?? 2, // checked
                CalculationYear = request.CalculationYear.GetYear(), // checked
                CutOffDate = request.CutOffDate.GetDate(), // checked 
                LetterDate = request.LetterDate.GetDate(), // checked
                DeadlineDate = request.DeadlineDate.GetDate(), // checked
                NumberOfMonths = request.NumberOfMonths.ToInt32(), // checked
                TaxCodeDate = request.TaxCodeDate.TryGetDate(), // checked
                TaxCodeYear = request.TaxCodeYear.TryGetYear(), // checked
            };

            // generate the file, see WriteMassMailReportRenkimAccountsFile
            var massMailingBaseDirectory = _mediator.GetApplicationConfigurationSetting(Core.Constants.FilePaths.MassMailDirectory);
            var currentDate = _mediator.CurrentDate();
            var renkimRequest = new WriteMassMailReportRenkimAccountsFile.Request(
                currentDate,
                null,
                massMailingBaseDirectory,
                ravenWorkOrder,
                accounts,
                new Dictionary<string, MassMailLetterSummary>(),
                currentDate.Year,
                null,
                null,
                false,
                currentDate,
                true,
                accountNumberToJurisdictionLetterDefaultModel
            );

            var result = _mediator.Send(renkimRequest).Result;
            if (result.Item2.HasErrors)
            {
                _mediator.SaveToRavenDb(new RavenAsyncNotification
                {
                    Alert = Alert.Failure("Mass mail sample file could not be generated - " + result.Item2.Errors),
                    ControlNumber = request.User + "_" + Guid.NewGuid(),
                    Date = currentDate,
                    UserKey = request.User
                });
                return new Notification<ResultType>(result.Item2, ResultType.Error);
            }

            _mediator.SaveToRavenDb(new RavenAsyncNotification
            {
                Alert = Alert.Failure("Mass mail sample file is ready."),
                ControlNumber = request.User + "_" + Guid.NewGuid(),
                Date = currentDate,
                UserKey = request.User
            });
            return new Notification<ResultType>(result.Item2, ResultType.Processed);
        }

        private IEnumerable<Tuple<JurisdictionLetterDefaultModel, List<EnterprisePropertyAccount>, List<EnterprisePropertyAccount>>> GetSampleAccountsForJurisdiction(string jurisdictionKey, IReadOnlyList<JurisdictionLetterDefaultModel> letterDefaults)
        {
            var numFound = 0;
            var currentPage = 0;
            const int pageSize = 128;

            var ownersKeysSeen = new HashSet<string>();
            // fetch in sets of 128 and yield return what we can get from that until we have all we need or run out of accounts

            while (numFound < letterDefaults.Count)
            {
                List<EnterprisePropertyAccount> accounts;
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
                        .Where(x => x.JurisdictionKey == jurisdictionKey)
                        .OrderBy(x=>x.OwnerKey)
                        .Skip(pageSize * currentPage)
                        .Take(pageSize);

                    accounts = session.GetAllFrom(query)
                        .ToList();
                }

                if (!accounts.Any())
                {
                    yield break; // we fetched everything
                }

                currentPage++;

                accounts = accounts
                    .Where(x => !(x.CurrentOwner.Name is null))
                    .Where(x => (x.OwnerAddress?.IsValid ?? false) && !string.IsNullOrEmpty(x.OwnerAddress?.ZipPlus?.Trim() ?? "")) // "make sure our random accounts have valid addresses"
                    .Where(x => x.TaxRecords.Any())
                    .ToList();

                if (!accounts.Any())
                {
                    continue;
                }

                var byOwner = accounts
                    .GroupBy(x => x.OwnerKey)
                    .Where(x => ownersKeysSeen.Add(x.Key))
                    .ToList();

                if (!byOwner.Any())
                {
                    continue;
                }

                // the following is equivalent to:
                // byOwner.OrderByDescending(x=>x.Max(y=>y.YearsDue)) // prefer accounts that have current year due
                //     .ThenByDescending(x=>x.Sum(y=>y.CurrentDelinquentBaseTax)) // want accounts that have high basetax due
                //     .ToList();
                // the above linq expression gets a runtime error due to IGrouping<> not having a default comparer

                byOwner.Sort((a, b) =>
                {
                    // Primary Sort: Maximum Year in each group (Descending)
                    var aMaxYear = a.SelectMany(x => x.YearsDue).DefaultIfEmpty().Max();
                    var bMaxYear = b.SelectMany(x => x.YearsDue).DefaultIfEmpty().Max();

                    // Compare MaxYears in descending order
                    var yearComparison = bMaxYear.CompareTo(aMaxYear);

                    if (yearComparison != 0)
                    {
                        // If years are different, use the result of yearComparison
                        return yearComparison;
                    }

                    // Secondary Sort: Maximum BaseTax in each group (Descending)
                    var aMaxBaseTax = a.Select(x => x.CurrentDelinquentBaseTax).DefaultIfEmpty().Max();
                    var bMaxBaseTax = b.Select(x => x.CurrentDelinquentBaseTax).DefaultIfEmpty().Max();

                    // Compare BaseTax in descending order
                    return bMaxBaseTax.CompareTo(aMaxBaseTax);
                });

                var numberOfSetsNeeded = letterDefaults.Count - numFound;
                var ownerWithSingleAccount = byOwner.Where(x => x.Count() == 1).Take(numberOfSetsNeeded).ToList();
                var ownerWithMultipleAccounts = byOwner.Where(x => x.Count() > 1).Take(numberOfSetsNeeded).ToList();

                for (var i = 0; i < numberOfSetsNeeded; i++)
                {
                    var jurisdictionLetterDefaultModel = letterDefaults[i];
                    var ownerWithSingle = i < ownerWithSingleAccount.Count ? ownerWithSingleAccount[i].ToList() : null;
                    var ownerWithMultiple = i < ownerWithMultipleAccounts.Count ? ownerWithMultipleAccounts[i].ToList() : null;
                    yield return new Tuple<JurisdictionLetterDefaultModel, List<EnterprisePropertyAccount>, List<EnterprisePropertyAccount>>(jurisdictionLetterDefaultModel, ownerWithSingle, ownerWithMultiple);
                    numFound++;
                }
            }
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            return Generate(request);
        }

        [ExportTsInterface, TsIgnoreBase, System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            [CanBeNull]
            public string CalculationMonth { get; set; }
            [NotNull]
            public string CalculationYear { get; set; } = "";
            [NotNull]
            public string NumberOfMonths { get; set; } = "";
            [NotNull]
            public string LetterDate { get; set; } = "";
            [NotNull]
            public string CutOffDate { get; set; } = "";
            [NotNull]
            public string DeadlineDate { get; set; } = "";
            [CanBeNull]
            public string TaxCodeDate { get; set; }
            [CanBeNull]
            public string TaxCodeYear { get; set; }
            [NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> JurisdictionLetterDefaultIds { get; set; } = new List<string>();
            public MessagePriority Priority => MessagePriority.GenerateMassMailSampleAsync;
            public string User { get; set; }
        }
    }
}