using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertEnterprisePropertyAccountToPropertyAccountSearchAngularModel : RequestHandler<ConvertEnterprisePropertyAccountToPropertyAccountSearchAngularModel.Request, PropertyAccountSearchResultAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertEnterprisePropertyAccountToPropertyAccountSearchAngularModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private PropertyAccountSearchResultAngularModel Convert(EnterprisePropertyAccount enterprisePropertyAccount, Jurisdiction jurisdiction, [CanBeNull] IReadOnlyCollection<string> wantedSubjurisdictionKeys, SubstantialListQueryModel queryModel, UserCache userCache, SubjurisdictionCache subjurisdictionCache)
        {
            if (jurisdiction is null)
            {
                jurisdiction = _mediator.GetJurisdiction(enterprisePropertyAccount.JurisdictionKey);
            }

            // ReSharper disable UseObjectOrCollectionInitializer
            var result = new PropertyAccountSearchResultAngularModel();
            result.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;
            result.AccountNumber = enterprisePropertyAccount.AccountNumber;
            result.GeoNumber = enterprisePropertyAccount.GeoNumber;
            result.Address = _mediator.Send(new ConvertAddressToString.Request(enterprisePropertyAccount.OwnerAddress)).Result;
            result.DataLoadDate = jurisdiction.DataLoadFileDate.DisplayAs_9_23_1976();
            result.DataLoadFileName = jurisdiction.DataLoadFileName;
            result.Jurisdiction = jurisdiction.ContractSortName;
            result.Holds = string.Join(", ", enterprisePropertyAccount.Holds.Select(x => _mediator.GetHold(x.HoldKey).Name)).EmptyToNull() ?? "None";
            result.LegalDescription = enterprisePropertyAccount.LegalDescription;
            result.OwnerKey = enterprisePropertyAccount.OwnerKey;
            result.OwnerName = enterprisePropertyAccount.OwnerName;
            result.ReturnDate = enterprisePropertyAccount.ReturnDate.HasValue ? enterprisePropertyAccount.ReturnDate.DisplayAs_9_23_1976() : "";
            result.CauseNumber = enterprisePropertyAccount.GetSuitCauseNumber().EmptyToNull();
            result.BankruptcyCaseNumber = enterprisePropertyAccount.GetBankruptcyCaseNumber().EmptyToNull();
            result.DateFiled = enterprisePropertyAccount.DateFiled is null ? "" : enterprisePropertyAccount.DateFiled.DisplayAs_9_23_1976();
            result.JudgmentDate = enterprisePropertyAccount.GetJudgmentDate() is null ? "" : enterprisePropertyAccount.GetJudgmentDate().DisplayAs_9_23_1976();
            // ReSharper restore UseObjectOrCollectionInitializer

            var calculationDate = _mediator.Send(new GetTaxCalculationDate.Request(queryModel)).Result;
            var amountDue = _mediator.Send(new GetCalculatedAmountsDue.Request(enterprisePropertyAccount, wantedSubjurisdictionKeys, calculationDate, queryModel.AccountsWithNoAttorneyFees, queryModel.NonDelinquent, queryModel.TaxYearFrom, queryModel.TaxYearTo, subjurisdictionCache)).Result;
            result.BaseTax = amountDue.BaseTax;
            result.TotalDue = amountDue.TotalDue;
            result.YearsDue = amountDue.YearsDue.GroupNumbersAsText();

            result.LastWorksheet = GetLastWorksheetInfo(enterprisePropertyAccount.History, userCache);

            var historyOrderedByCreateDateDescending = enterprisePropertyAccount.History.Where(x => !x.DeletedDate.HasValue).OrderByDescending(y => y.CreateDate).ToList();
            var comment = historyOrderedByCreateDateDescending.FirstOrDefault(y => y.TypeCode == PropertyAccountHistoryType.Comment.Description);
            if (!(comment is null))
            {
                var user = userCache.TryGet(comment.User);
                result.LastUserComment = $"{comment.Description} --- {user?.DisplayName} on {comment.CreateDate.ConvertToLocalDateTimeIfTimeZoneIsUTC():MM/dd/yyyy h:mm tt}";
            }

            var lastAction = historyOrderedByCreateDateDescending.FirstOrDefault(x => x.TypeCode == PropertyAccountHistoryType.Suit.Description);
            if (!(lastAction is null))
            {
                var date = lastAction.EventDate?.ToString(" - MM/dd/yyyy") ?? "";
                if (!(lastAction.Description is null) && Regex.IsMatch(lastAction.Description, " \\d{1,2}/\\d{1,2}/\\d{4}"))
                {
                    date = "";
                }

                result.LastAction = $"{lastAction.Description}{date}";
            }

            result.HasLegalDescriptionOrUserComment = !string.IsNullOrEmpty(enterprisePropertyAccount.LegalDescription) || !string.IsNullOrEmpty(result.LastUserComment);
            return result;
        }

        public static string GetLastWorksheetInfo([NotNull] List<PropertyAccountHistory> propertyAccountHistory, UserCache userCache)
        {
            var historyOrderedByCreateDateDescending = propertyAccountHistory.Where(x => !x.DeletedDate.HasValue).OrderByDescending(y => y.CreateDate).ToList();

            var worksheetDownloaded = historyOrderedByCreateDateDescending.FirstOrDefault(y => y.Description == "Worksheet downloaded");
            if (worksheetDownloaded is null)
            {
                return "";
            }

            var user = userCache.TryGet(worksheetDownloaded.User);
            return $"{user?.DisplayName} {worksheetDownloaded.CreateDate.DisplayAs_9_23_1976()}";
        }

        protected override PropertyAccountSearchResultAngularModel Handle(Request request)
        {
            return Convert(request.EnterprisePropertyAccount, request.Jurisdiction, request.WantedSubjurisdictionKeys, request.QueryModel, request.UserCache, request.SubjurisdictionCache);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PropertyAccountSearchResultAngularModel>
        {
            public Request(EnterprisePropertyAccount enterprisePropertyAccount, Jurisdiction jurisdiction, [CanBeNull] IReadOnlyCollection<string> wantedSubjurisdictionKeys, SubstantialListQueryModel queryModel, UserCache userCache, SubjurisdictionCache subjurisdictionCache)
            {
                EnterprisePropertyAccount = enterprisePropertyAccount;
                Jurisdiction = jurisdiction;
                WantedSubjurisdictionKeys = wantedSubjurisdictionKeys;
                QueryModel = queryModel;
                UserCache = userCache;
                SubjurisdictionCache = subjurisdictionCache;
            }

            public EnterprisePropertyAccount EnterprisePropertyAccount { get; }
            public Jurisdiction Jurisdiction { get; }
            [CanBeNull]
            public IReadOnlyCollection<string> WantedSubjurisdictionKeys { get; }
            public SubstantialListQueryModel QueryModel { get; }
            public UserCache UserCache { get; }
            public SubjurisdictionCache SubjurisdictionCache { get; }
        }
    }
}