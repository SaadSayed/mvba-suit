using System;
using System.Collections.Generic;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Extensions;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ExportAccountsToCsv : RequestHandler<ExportAccountsToCsv.Request, Tuple<FileDownloadInfo, Notification>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ExportAccountsToCsv(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<FileDownloadInfo, Notification> Generate(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, SubstantialListQueryModel queryModel)
        {
            var memoizedAccounts = enterprisePropertyAccounts.Memoize(1);
            if (!memoizedAccounts.Any())
            {
                return new Tuple<FileDownloadInfo, Notification>(null, Notification.ErrorFor("No results."));
            }

            var jurisdiction = queryModel.Jurisdiction;
            var jurisdictionCache = _mediator.GetJurisdictionCache();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            if (!(jurisdiction is null))
            {
                jurisdictionCache.Add(jurisdiction);
                subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);
            }

            var requestedCalculationDate = _mediator.Send(new GetTaxCalculationDate.Request(queryModel)).Result;

            var currentDueDate = requestedCalculationDate.Date;
            var nextTaxCalculationDate = requestedCalculationDate.NextMonth;
            var nextDueDate = nextTaxCalculationDate.Date;

            var currentMonthTotalDueTitle = currentDueDate.ToString("MM/yy") + " Total";

            var nextMonthTotalDueTitle = nextDueDate.ToString("MM/yy") + " Total";

            var columnsInOrder = new[]
            {
                "Jurisdiction Code",
                "Jurisdiction Name",
                "Account Number",
                "Geo Number",
                "Name 1",
                "Name 2",
                "Address 1",
                "Address 2",
                "City",
                "State",
                "ZipCode",
                "ZipPlus",
                "Return",
                "Full Address",
                "Situs Full Address",
                "Legal Description",
                "Type Tax",
                "Cause Number",
                "Date Filed",
                "Judgment Date",
                "Bankruptcy Num",
                "Hold Ind",
                "Base Tax",
                currentMonthTotalDueTitle,
                nextMonthTotalDueTitle,
                "Years Due",
                "Oldest Year Due",
                "Newest Year Due",
                "Last Comment",
                "Comment User",
                "Comment Date"
            };

            var holdCache = _mediator.GetHoldCache();
            var userCache = _mediator.CreateUserCache();

            var converters = new Dictionary<string, Func<EnterprisePropertyAccount, CalculatedAmountsDue, CalculatedAmountsDue, string>>
            {
                { "Jurisdiction Code", (x, cad, nad) => x.JurisdictionKey },
                { "Jurisdiction Name", (x, cad, nad) => jurisdictionCache.Get(x.JurisdictionKey).ContractSortName },
                { "Account Number", (x, cad, nad) => x.AccountNumber },
                { "Geo Number", (x, cad, nad) => x.GeoNumber },
                { "Name 1", (x, cad, nad) => x.OwnerName },
                { "Name 2", (x, cad, nad) => x.OwnerAddress?.CareOf },
                { "Address 1", (x, cad, nad) => x.OwnerAddress?.Street },
                { "Address 2", (x, cad, nad) => "" },
                { "City", (x, cad, nad) => x.OwnerAddress?.City },
                { "State", (x, cad, nad) => x.OwnerAddress?.State },
                { "ZipCode", (x, cad, nad) => x.OwnerAddress?.ZipCode },
                { "ZipPlus", (x, cad, nad) => x.OwnerAddress?.ZipPlus },
                { "Return", (x, cad, nad) => !x.ReturnDate.HasValue ? null : "Y" },
                { "Full Address", (x, cad, nad) => x.OwnerAddress is null ? "" : x.OwnerAddress.FormatUsingSeparator(", ", true) },
                { "Situs Full Address", (x, cad, nad) => x.GetSitusAddress()?.Street },
                { "Legal Description", (x, cad, nad) => x.LegalDescription?.Replace("\r"," ").Replace("\n"," ")??"" },
                { "Type Tax", (x, cad, nad) => PropertyAccountType.GetFor(x.PropertyType).OrDefault().Key },
                { "Cause Number", (x, cad, nad) => x.GetSuitCauseNumber() },
                { "Date Filed", (x, cad, nad) => x.DateFiled?.DisplayAs_9_23_1976() },
                { "Judgment Date", (x, cad, nad) => x.GetJudgmentDate()?.DisplayAs_9_23_1976() },
                { "Bankruptcy Num", (x, cad, nad) => x.GetBankruptcyCaseNumber() },
                {
                    "Hold Ind", (x, cad, nad) => x.Holds is null ? "" :
                        string.Join(",",
                            x.Holds.Select(y => y.HoldKey)
                                .Concat(x.TaxRecords.Any(y => y.IsQuarterPay()) ? new[] { "QuarterPayment" } : Array.Empty<string>())
                                .Concat(x.TaxRecords.Any(y => y.IsHalfPay()) ? new[] { "HalfPayment" } : Array.Empty<string>())
                                .OrderByDescending(y => holdCache.Get(y).Priority)
                                .Select(y => holdCache.Get(y).Name))
                },
                { "Base Tax", (x, cad, nad) => cad.BaseTax.FormatAsDecimalValue(2) },
                {
                    currentMonthTotalDueTitle, (x, cad, nad) =>
                    {
                        var decimalValue = cad.TotalDue.FormatAsDecimalValue(2);
                        return decimalValue;
                    }
                },
                {
                    nextMonthTotalDueTitle, (x, cad, nad) =>
                    {
                        var decimalValue = nad.TotalDue.FormatAsDecimalValue(2);
                        return decimalValue;
                    }
                },
                { "Years Due", (x, cad, nad) => cad.YearsDue.GroupNumbersAsText() },
                { "Oldest Year Due", (x, cad, nad) => x.TaxRecords.Any() ? x.TaxRecords.Select(y => y.TaxYear).Min().ToString() : "" },
                { "Newest Year Due", (x, cad, nad) => x.TaxRecords.Any() ? x.TaxRecords.Select(y => y.TaxYear).Max().ToString() : "" },
                { "Last Comment", (x, cad, nad) => GetCommentText(x).Replace("\r"," ").Replace("\n"," ") },
                { "Comment User", (x, cad, nad) => GetCommentUser(x, userCache) },
                { "Comment Date", (x, cad, nad) => GetCommentDate(x) }
            };

            var convertersInOrder = columnsInOrder.Select(x => converters[x]).ToArray();
            var headingsDict = Enumerable.Range(0, columnsInOrder.Length)
                .ToDictionary(headingIndex => columnsInOrder[headingIndex], fieldIndex => fieldIndex);

            var records = memoizedAccounts
                .Select(x =>
                {
                    var cad = _mediator.Send(new GetCalculatedAmountsDue.Request(x, queryModel.SubjurisdictionKeys, requestedCalculationDate, queryModel.AccountsWithNoAttorneyFees, queryModel.NonDelinquent, queryModel.TaxYearFrom, queryModel.TaxYearTo, subjurisdictionCache)).Result;
                    var nad = _mediator.Send(new GetCalculatedAmountsDue.Request(x, queryModel.SubjurisdictionKeys, nextTaxCalculationDate, queryModel.AccountsWithNoAttorneyFees, queryModel.NonDelinquent, queryModel.TaxYearFrom, queryModel.TaxYearTo, subjurisdictionCache)).Result;
                    return new Record(convertersInOrder.Select(f => f(x, cad, nad)), headingsDict);
                })
                .ToList();

            var outputFilePath = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records)).Result;

            var fileCreationDateTime = _mediator.CurrentDateTime();
            var fileDownloadInfo = new FileDownloadInfo(outputFilePath, ReportOutputType.Csv.MimeType, "Account Export " + (jurisdiction is null ? "" : jurisdiction.JurisdictionCode + " ") + fileCreationDateTime.DisplayAs_19760923_UNDERSCORE_211532() + ".csv");
            return new Tuple<FileDownloadInfo, Notification>(fileDownloadInfo, Notification.Empty);
        }

        private static string GetCommentUser(IHaveAccountData enterprisePropertyAccount, UserCache userCache)
        {
            var lastComment = GetLastComment(enterprisePropertyAccount);
            if (lastComment is null)
            {
                return "";
            }

            var user = userCache.TryGet(lastComment.User);
            return user?.DisplayName ?? "Unknown";
        }

        private static string GetCommentDate(IHaveAccountData enterprisePropertyAccount)
        {
            var lastComment = GetLastComment(enterprisePropertyAccount);
            if (lastComment is null)
            {
                return "";
            }

            return $"{lastComment.CreateDate.ConvertToLocalDateTimeIfTimeZoneIsUTC():MM/dd/yyyy h:mm tt}";
        }

        private static string GetCommentText(IHaveAccountHistory enterprisePropertyAccount)
        {
            var lastComment = GetLastComment(enterprisePropertyAccount);
            if (lastComment?.Description is null)
            {
                return "";
            }

            return lastComment.Description?.Replace("\r", " ").Replace("\n", " ");
        }

        [CanBeNull]
        private static PropertyAccountHistory GetLastComment(IHaveAccountHistory enterprisePropertyAccount)
        {
            var historyOrderedByCreateDateDescending = enterprisePropertyAccount.History
                .Where(x => !x.DeletedDate.HasValue)
                .OrderByDescending(y => y.CreateDate)
                .ToList();
            var comment = historyOrderedByCreateDateDescending.FirstOrDefault(y => y.TypeCode == PropertyAccountHistoryType.Comment.Description);
            return comment;
        }

        protected override Tuple<FileDownloadInfo, Notification> Handle(Request request)
        {
            return Generate(request.Accounts, request.QueryModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<FileDownloadInfo, Notification>>
        {
            public Request(IEnumerable<EnterprisePropertyAccount> accounts, SubstantialListQueryModel queryModel = null)
            {
                Accounts = accounts;
                QueryModel = queryModel ?? new SubstantialListQueryModel
                {
                    Jurisdiction = null,
                    SelectSubjurisdictions = false,
                };
            }

            public IEnumerable<EnterprisePropertyAccount> Accounts { get; }
            public SubstantialListQueryModel QueryModel { get; }
        }
    }
}