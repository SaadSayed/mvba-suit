using System;
using System.Collections.Generic;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateAdvancedCaseSearchLinePerCaseCsvFile : RequestHandler<GenerateAdvancedCaseSearchLinePerCaseCsvFile.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateAdvancedCaseSearchLinePerCaseCsvFile(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(IList<RavenSuitCase> cases, bool includeAccountNumbers)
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

            var converters = new Dictionary<string, Tuple<int, Func<RavenSuitCase, string>>>
            {
                // ------------------- alphabetical so they are easy for the developer to find, Tuple's int is the output column order
                { "Accounts", new Tuple<int, Func<RavenSuitCase, string>>(160, x => x.GetActiveTracts().Select(y => y.AccountNumber).OrderBy(y => y).Join(", ")) },
                { "Bankruptcy Numbers", new Tuple<int, Func<RavenSuitCase, string>>(150, x => x.LinkedBankruptcyCaseNumbers.Join(", ")) },
                { "Case Alert", new Tuple<int, Func<RavenSuitCase, string>>(180, x => _mediator.Send(new FormatCaseAlert.Request(x, userCache)).Result ?? "") },
                { "Case Base Tax", new Tuple<int, Func<RavenSuitCase, string>>(90, x => x.GetActiveTracts().Sum(y => y.BaseTax).FormatAsDollarValue()) },
                { "Case Link", new Tuple<int, Func<RavenSuitCase, string>>(190, x => "http://" + serverName + "/" + Core.Constants.Routes.CaseDetails(x)) },
                { "Case Status", new Tuple<int, Func<RavenSuitCase, string>>(80, x => _mediator.Send(new GetCaseStatus.Request(x)).Result) },
                { "Case Total Due", new Tuple<int, Func<RavenSuitCase, string>>(100, x => _mediator.Send(new CalculateCurrentTotalDue.Request(x, subjurisdictionCache)).Result.FormatAsDollarValue()) },
                { "Cause Number", new Tuple<int, Func<RavenSuitCase, string>>(20, x => x.CauseNumber ?? "") },
                { "Control Number", new Tuple<int, Func<RavenSuitCase, string>>(10, x => x.ControlNumber) },
                { "Create Date", new Tuple<int, Func<RavenSuitCase, string>>(50, x => x.CreateDate.ConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976()) },
                { "Dataload Base Tax", new Tuple<int, Func<RavenSuitCase, string>>(120, x => GetDataloadBaseTax(x, enterprisePropertyAccountIdToDataloadAmountsAndYearsDue)) },
                { "Dataload Total Due", new Tuple<int, Func<RavenSuitCase, string>>(130, x => GetDataloadTotalDue(x, enterprisePropertyAccountIdToDataloadAmountsAndYearsDue)) },
                { "Dataload Years Due", new Tuple<int, Func<RavenSuitCase, string>>(140, x => GetDataloadYearsDue(x, enterprisePropertyAccountIdToDataloadAmountsAndYearsDue)) },
                { "Date Filed", new Tuple<int, Func<RavenSuitCase, string>>(60, x => x.DateFiled.TryConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976()) },
                { "Defendant Styling", new Tuple<int, Func<RavenSuitCase, string>>(40, x => x.DefendantStyling?.Replace("\r"," ").Replace("\n"," ")) },
                { "Filing County", new Tuple<int, Func<RavenSuitCase, string>>(27, x => x.FilingCountyId == 0 ? "" : countyCache.Get(x.FilingCountyId).Name) },
                { "Judgment Date", new Tuple<int, Func<RavenSuitCase, string>>(70, x => x.JudgmentDate.TryConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976()) },
                { "Judgment Total Due", new Tuple<int, Func<RavenSuitCase, string>>(110, x => x.JudgmentTotalDue != 0 && x.JudgmentDate.HasValue ? x.JudgmentTotalDue.FormatAsDollarValue() : null) },
                { "Legal Assistant", new Tuple<int, Func<RavenSuitCase, string>>(170, x => x.LegalAssistantKey is null ? "Unassigned" : userCache.Get(x.LegalAssistantKey).DisplayName) },
                { "Suit Type", new Tuple<int, Func<RavenSuitCase, string>>(25, x => x.SuitType) },
                { "Plaintiff Styling", new Tuple<int, Func<RavenSuitCase, string>>(30, x => x.PlaintiffStyling?.Replace("\r"," ").Replace("\n"," ")) },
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
                .Select(x => new Record(convertersInOrder.Select(f => f(x)), headingsDict))
                .ToList();
            var outputFilePath = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records)).Result;

            // ReSharper disable once StringLiteralTypo
            var fileDownloadInfo = new FileDownloadInfo(outputFilePath, ReportOutputType.Csv.MimeType, "Advanced Case Search by case Export " + _mediator.CurrentDateTime().DisplayAs_19760923_UNDERSCORE_211532() + ".csv");
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(DownloadAdvancedSuitCaseSearchLinePerCaseCsvFile.SessionKey, fileDownloadInfo, "Export")).Result;
        }

        private string GetDataloadBaseTax(RavenSuitCase ravenSuitCase, IDictionary<string, DataloadAmountsAndYearsDue> enterprisePropertyAccountIdToDataloadAmountsAndYearsDue)
        {
            var infos = GetActivePropertyAccounts(ravenSuitCase)
                .Select(x => GetDataloadAmountsAndYearsDue(x, enterprisePropertyAccountIdToDataloadAmountsAndYearsDue))
                .ToList();

            var result = infos.Sum(x => x.BaseTax).FormatAsDollarValue();
            return result;
        }

        private string GetDataloadTotalDue(RavenSuitCase ravenSuitCase, IDictionary<string, DataloadAmountsAndYearsDue> enterprisePropertyAccountIdToDataloadAmountsAndYearsDue)
        {
            var infos = GetActivePropertyAccounts(ravenSuitCase)
                .Select(x => GetDataloadAmountsAndYearsDue(x, enterprisePropertyAccountIdToDataloadAmountsAndYearsDue))
                .ToList();

            var result = infos.Sum(x => x.TotalDue).FormatAsDollarValue();
            return result;
        }

        private string GetDataloadYearsDue(RavenSuitCase ravenSuitCase, IDictionary<string, DataloadAmountsAndYearsDue> enterprisePropertyAccountIdToDataloadAmountsAndYearsDue)
        {
            var infos = GetActivePropertyAccounts(ravenSuitCase)
                .Select(x => GetDataloadAmountsAndYearsDue(x, enterprisePropertyAccountIdToDataloadAmountsAndYearsDue))
                .ToList();

            var result = infos.SelectMany(x => x.YearsDue).ToList().GroupNumbersAsText();
            return result;
        }

        private static IEnumerable<RavenSuitTractPropertyAccount> GetActivePropertyAccounts(RavenSuitCase ravenSuitCase)
        {
            var propertyAccounts = ravenSuitCase.GetActiveTracts()
                .SelectMany(y => y.PropertyAccounts)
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
            public Request(IList<RavenSuitCase> cases, bool includeAccountNumbers)
            {
                Cases = cases;
                IncludeAccountNumbers = includeAccountNumbers;
            }

            public IList<RavenSuitCase> Cases { get; }
            public bool IncludeAccountNumbers { get; }
        }
    }
}