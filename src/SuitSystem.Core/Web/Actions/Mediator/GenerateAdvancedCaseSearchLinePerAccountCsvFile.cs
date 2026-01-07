using System;
using System.Collections.Generic;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateAdvancedCaseSearchLinePerAccountCsvFile : RequestHandler<GenerateAdvancedCaseSearchLinePerAccountCsvFile.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ITaxCalculator _taxCalculator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateAdvancedCaseSearchLinePerAccountCsvFile(
            IMediator mediator,
            ITaxCalculator taxCalculator)
        {
            _mediator = mediator;
            _taxCalculator = taxCalculator;
        }

        private Alert Generate(IReadOnlyCollection<RavenSuitCase> cases, bool includeAccountNumbers)
        {
            if (!cases.Any())
            {
                return Alert.Failure("Error generating export - no matching Cases");
            }

            var countyCache = _mediator.GetCountyCache();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            var serverName = Core.Constants.ServerName;
            var enterprisePropertyAccountIdToDataloadAmountsAndYearsDue = new Dictionary<string, DataloadAmountsAndYearsDue>();
            var userCache = _mediator.CreateUserCache();

            var converters = new Dictionary<string, Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>>
            {
                // ------------------- alphabetical so they are easy for the developer to find, Tuple's int is the output column order
                { "Account", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(160, (c, t) => t.AccountNumber) },
                { "Bankruptcy Numbers", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(150, (c, t) => c.LinkedBankruptcyCaseNumbers.Join(", ")) },
                { "Case Alert", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(180, (c, t) =>  _mediator.Send(new FormatCaseAlert.Request(c, userCache)).Result ?? "") },
                { "Case Base Tax", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(90, (c, t) => t.BaseTax.FormatAsDollarValue()) },
                { "Case Link", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(190, (c, t) =>  "http://" + serverName + "/" + Core.Constants.Routes.CaseDetails(c)) },
                { "Case Status", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(80, (c, t) =>  _mediator.Send(new GetCaseStatus.Request(c)).Result) },
                { "Case Total Due", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(100, (c, t) =>  Calculate(c, t, subjurisdictionCache).FormatAsDollarValue()) },
                { "Cause Number", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(20, (c, t) => c.CauseNumber ?? "") },
                { "Control Number", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(10, (c, t) => c.ControlNumber) },
                { "Create Date", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(50, (c, t) => c.CreateDate.ConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976()) },
                { "Dataload Base Tax", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(120, (c, t) =>  GetDataloadBaseTax(t, enterprisePropertyAccountIdToDataloadAmountsAndYearsDue)) },
                { "Dataload Total Due", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(130, (c, t) =>  GetDataloadTotalDue(t, enterprisePropertyAccountIdToDataloadAmountsAndYearsDue)) },
                { "Dataload Years Due", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(140, (c, t) =>  GetDataloadYearsDue(t, enterprisePropertyAccountIdToDataloadAmountsAndYearsDue)) },
                { "Date Filed", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(60, (c, t) => c.DateFiled.TryConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976()) },
                { "Defendant Styling", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(40, (c, t) => c.DefendantStyling?.Replace("\r"," ").Replace("\n"," ")) },
                { "Filing County", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(27, (c, t) => c.FilingCountyId == 0 ? "" : countyCache.Get(c.FilingCountyId).Name) },
                { "Judgment Date", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(70, (c, t) => c.JudgmentDate.TryConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976()) },
                { "Judgment Total Due", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(110, (c, t) => t.JudgmentTotalDue != 0 && c.JudgmentDate.HasValue ? t.JudgmentTotalDue.FormatAsDollarValue() : null) },
                { "Legal Assistant", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(170, (c, t) => c.LegalAssistantKey is null ? "Unassigned" : userCache.Get(c.LegalAssistantKey).DisplayName) },
                { "Suit Type", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(25, (c, t) => c.SuitType) },
                { "Plaintiff Styling", new Tuple<int, Func<RavenSuitCase, RavenSuitCaseTract, string>>(30, (c, t) => c.PlaintiffStyling?.Replace("\r"," ").Replace("\n"," ")) },
                // ------------------- alphabetical so they are easy for the developer to find, Tuple's int is the output column order
            };

            if (!includeAccountNumbers)
            {
                converters.Remove("Accounts");
            }

            var columnsInOutputOrder = converters.OrderBy(x => x.Value.Item1).ToList();
            var convertersInOrder = columnsInOutputOrder.Select(x => x.Value.Item2).ToArray();
            var columnsHeadingsInOrder = columnsInOutputOrder.Select(x => x.Key).ToArray();
            var headingsDict = Enumerable.Range(0, columnsHeadingsInOrder.Length)
                .ToDictionary(headingIndex => columnsHeadingsInOrder[headingIndex], fieldIndex => fieldIndex);

            var records = cases
                .SelectMany(x=> x.GetActiveTracts().OrderBy(y=>y.AccountNumber).Select(y=>new {Case=x, Tract=y}))
                .Select(x => new Record(convertersInOrder.Select(f => f(x.Case, x.Tract)), headingsDict))
                .ToList();
            var outputFilePath = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records)).Result;

            // ReSharper disable once StringLiteralTypo
            var fileDownloadInfo = new FileDownloadInfo(outputFilePath, ReportOutputType.Csv.MimeType, "Advanced Case Search by account Export " + _mediator.CurrentDateTime().DisplayAs_19760923_UNDERSCORE_211532() + ".csv");
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(DownloadAdvancedSuitCaseSearchLinePerAccountCsvFile.SessionKey, fileDownloadInfo, "Export")).Result;
        }

        private decimal Calculate(RavenSuitCase @case, RavenSuitCaseTract tract, SubjurisdictionCache subjurisdictionCache)
        {
            var currentTaxCalculationDate = _mediator.CurrentTaxCalculationDate();
            var totalDue = GetActivePropertyAccounts(tract)
                .Sum(x => GetCurrentTotalDue(x, !(@case.DateFiled is null), currentTaxCalculationDate, subjurisdictionCache));
            return totalDue;
        }

        private decimal GetCurrentTotalDue(RavenSuitTractPropertyAccount propertyAccount, bool includeSuitFees, CalculationDate calculationDate, SubjurisdictionCache subjurisdictionCache)
        {
            var subjurisdictionsKeys = propertyAccount.TaxRecords.Select(x => x.SubjurisdictionKey).ToArray();
            if (!subjurisdictionsKeys.Any())
            {
                return 0;
            }

            var totalDue = propertyAccount.TaxRecords
                .Select(x =>
                {
                    var subjurisdiction = subjurisdictionCache.TryGet(x.SubjurisdictionKey);
                    return subjurisdiction is null ? 0 : Calculate(x, subjurisdiction.Jurisdiction, subjurisdiction, includeSuitFees, calculationDate, propertyAccount.AccountType);
                })
                .Sum(x => x);
            return totalDue;
        }

        private decimal Calculate(RavenSuitTractTaxRecord taxRecord, Jurisdiction jurisdiction, Subjurisdiction subjurisdiction, bool includeSuitFees, CalculationDate calculationDate, PropertyAccountType propertyType)
        {
            var taxRecordDto = _mediator.Send(new ConvertToTaxRecordDto.Request(taxRecord, jurisdiction, subjurisdiction, includeSuitFees, calculationDate, propertyType)).Result;
            var rateSchedule = _mediator.Send(new GetRateSchedule.Request(subjurisdiction, calculationDate, taxRecord.TaxYear)).Result;
            var calculationResult = _taxCalculator.Calculate(taxRecordDto, rateSchedule);
            return calculationResult.TotalDue;
        }

        private string GetDataloadBaseTax(RavenSuitCaseTract ravenSuitCaseTract, IDictionary<string, DataloadAmountsAndYearsDue> enterprisePropertyAccountIdToDataloadAmountsAndYearsDue)
        {
            var infos = GetActivePropertyAccounts(ravenSuitCaseTract)
                .Select(x => GetDataloadAmountsAndYearsDue(x, enterprisePropertyAccountIdToDataloadAmountsAndYearsDue))
                .ToList();

            var result = infos.Sum(x => x.BaseTax).FormatAsDollarValue();
            return result;
        }

        private string GetDataloadTotalDue(RavenSuitCaseTract ravenSuitCaseTract, IDictionary<string, DataloadAmountsAndYearsDue> enterprisePropertyAccountIdToDataloadAmountsAndYearsDue)
        {
            var infos = GetActivePropertyAccounts(ravenSuitCaseTract)
                .Select(x => GetDataloadAmountsAndYearsDue(x, enterprisePropertyAccountIdToDataloadAmountsAndYearsDue))
                .ToList();

            var result = infos.Sum(x => x.TotalDue).FormatAsDollarValue();
            return result;
        }

        private string GetDataloadYearsDue(RavenSuitCaseTract ravenSuitCaseTract, IDictionary<string, DataloadAmountsAndYearsDue> enterprisePropertyAccountIdToDataloadAmountsAndYearsDue)
        {
            var infos = GetActivePropertyAccounts(ravenSuitCaseTract)
                .Select(x => GetDataloadAmountsAndYearsDue(x, enterprisePropertyAccountIdToDataloadAmountsAndYearsDue))
                .ToList();

            var result = infos.SelectMany(x => x.YearsDue).ToList().GroupNumbersAsText();
            return result;
        }

        private static IEnumerable<RavenSuitTractPropertyAccount> GetActivePropertyAccounts(RavenSuitCaseTract ravenSuitCaseTract)
        {
            var propertyAccounts = ravenSuitCaseTract.PropertyAccounts
                .Where(y => !y.Inactive)
                .ToList();
            return propertyAccounts;
        }

        private DataloadAmountsAndYearsDue GetDataloadAmountsAndYearsDue(RavenSuitTractPropertyAccount propertyAccount, IDictionary<string, DataloadAmountsAndYearsDue> enterprisePropertyAccountIdToDataloadAmountsAndYearsDue)
        {
            if (string.IsNullOrEmpty(propertyAccount.EnterprisePropertyAccountId))
            {
                return new DataloadAmountsAndYearsDue();
            }

            if (enterprisePropertyAccountIdToDataloadAmountsAndYearsDue.TryGetValue(propertyAccount.EnterprisePropertyAccountId, out var cachedInfo))
            {
                return cachedInfo;
            }

            // linked but not yet loaded, get info and cache it
            var info = _mediator.Send(new GetDataloadAmountsAndYearsDueForEnterprisePropertyAccount.Request(propertyAccount.EnterprisePropertyAccountId)).Result;
            enterprisePropertyAccountIdToDataloadAmountsAndYearsDue.Add(propertyAccount.EnterprisePropertyAccountId, info);
            return info;
        }

        protected override Alert Handle(Request request)
        {
            return Generate(request.Cases, request.IncludeAccountNumbers);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IReadOnlyCollection<RavenSuitCase> cases, bool includeAccountNumbers)
            {
                Cases = cases;
                IncludeAccountNumbers = includeAccountNumbers;
            }

            public IReadOnlyCollection<RavenSuitCase> Cases { get; }
            public bool IncludeAccountNumbers { get; }
        }
    }
}