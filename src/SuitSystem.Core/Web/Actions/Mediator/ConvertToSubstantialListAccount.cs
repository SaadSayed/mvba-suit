using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSubstantialListAccount : RequestHandler<ConvertToSubstantialListAccount.Request, SubstantialListAccount>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSubstantialListAccount(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static SubstantialListAccount Convert(PropertyAccountSearchResultAngularModel propertyAccountResultModel)
        {
            // ReSharper disable UseObjectOrCollectionInitializer
            var convert = new SubstantialListAccount();
            convert.EnterprisePropertyAccountId = propertyAccountResultModel.EnterprisePropertyAccountId;
            convert.AccountNumber = propertyAccountResultModel.AccountNumber;
            convert.DataLoadDate = propertyAccountResultModel.DataLoadDate;
            convert.DataLoadFileName = propertyAccountResultModel.DataLoadFileName;
            convert.GeoNumber = propertyAccountResultModel.GeoNumber;
            convert.OwnerName = propertyAccountResultModel.OwnerName;
            convert.OwnerAddress = propertyAccountResultModel.Address;
            convert.BankruptcyNumber = propertyAccountResultModel.BankruptcyCaseNumber;
            convert.CauseNumber = propertyAccountResultModel.CauseNumber;
            convert.JudgmentDate = propertyAccountResultModel.JudgmentDate;
            convert.DateFiled = propertyAccountResultModel.DateFiled;
            convert.LastWorkSheet = propertyAccountResultModel.LastWorksheet;
            convert.Holds = propertyAccountResultModel.Holds;
            convert.ReturnDate = propertyAccountResultModel.ReturnDate;
            convert.BaseTax = propertyAccountResultModel.BaseTax;
            convert.TotalDue = propertyAccountResultModel.TotalDue;
            convert.YearsDue = propertyAccountResultModel.YearsDue;
            convert.Comments = propertyAccountResultModel.LastUserComment;
            convert.LastAction = propertyAccountResultModel.LastAction;
            convert.LegalDescription = propertyAccountResultModel.LegalDescription;
            // ReSharper restore UseObjectOrCollectionInitializer
            return convert;
        }

        private SubstantialListAccount Convert(EnterprisePropertyAccount enterprisePropertyAccount, CalculationDate calculationDate, SubstantialListQueryModel queryModel, SubjurisdictionCache subjurisdictionCache, UserCache userCache)
        {
            var allHolds = _mediator.GetUserSelectableHoldsInDisplayOrder().ToList();
            var holdKeyToName = allHolds.ToDictionary(x => x.Key, x => x.Name);

            var jurisdiction = _mediator.GetJurisdiction(enterprisePropertyAccount.JurisdictionKey);

            var amountDue = _mediator.Send(new GetCalculatedAmountsDue.Request(enterprisePropertyAccount, queryModel?.SubjurisdictionKeys, calculationDate, queryModel?.AccountsWithNoAttorneyFees ?? Option_IncludeExclude.Include, queryModel?.NonDelinquent ?? Option_IncludeExclude.Exclude, queryModel?.TaxYearFrom, queryModel?.TaxYearTo, subjurisdictionCache)).Result;
            var totalDue = amountDue.TotalDue;
            var result = new SubstantialListAccount
            {
                EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId,
                AccountNumber = enterprisePropertyAccount.AccountNumber,
                DataLoadDate = enterprisePropertyAccount.LastUpdatedByClient?.DisplayAs_9_23_1976(),
                DataLoadFileName = jurisdiction.DataLoadFileName ?? "NONE",
                GeoNumber = enterprisePropertyAccount.GeoNumber,
                OwnerName = enterprisePropertyAccount.OwnerName,
                OwnerAddress = enterprisePropertyAccount.OwnerAddress?.FormatUsingSeparator(", ")??"",
                BankruptcyNumber = enterprisePropertyAccount.GetBankruptcyCaseNumber(),
                CauseNumber = enterprisePropertyAccount.GetSuitCauseNumber(),
                JudgmentDate = enterprisePropertyAccount.GetJudgmentDate().DisplayAs_9_23_1976(),
                DateFiled = enterprisePropertyAccount.DateFiled.DisplayAs_9_23_1976(),
                Holds = string.Join(", ", enterprisePropertyAccount.Holds.Select(x => holdKeyToName[x.HoldKey])).EmptyToNull() ?? "None",
                ReturnDate = enterprisePropertyAccount.ReturnDate.DisplayAs_9_23_1976(),
                BaseTax = enterprisePropertyAccount.BaseTax,
                TotalDue = totalDue,
                YearsDue = enterprisePropertyAccount.TaxRecords.Select(y => y.TaxYear).ToList().GroupNumbersAsText(),
                LegalDescription = enterprisePropertyAccount.LegalDescription
            };

            var historyOrderedByCreateDateDescending = enterprisePropertyAccount.History.Where(x => !x.DeletedDate.HasValue).OrderByDescending(y => y.CreateDate).ToList();
            var worksheetDownloaded = historyOrderedByCreateDateDescending.FirstOrDefault(y => y.Description == "Worksheet downloaded");
            if (!(worksheetDownloaded is null))
            {
                var user = userCache.Get(worksheetDownloaded.User);
                result.LastWorkSheet = $"{user.DisplayName} {worksheetDownloaded.CreateDate.DisplayAs_9_23_1976()}";
            }

            var comment = historyOrderedByCreateDateDescending.FirstOrDefault(y => y.TypeCode == PropertyAccountHistoryType.Comment.Description);
            if (!(comment is null))
            {
                var user = userCache.Get(comment.User);
                result.Comments = $"{comment.Description} - {user.DisplayName}";
            }

            return result;
        }

        protected override SubstantialListAccount Handle(Request request)
        {
            if (!(request.EnterprisePropertyAccount is null))
            {
                return Convert(request.EnterprisePropertyAccount, request.CalculationDate, request.QueryModel, request.SubjurisdictionCache, request.UserCache);
            }

            return Convert(request.PropertyAccountResultModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SubstantialListAccount>
        {
            public Request(PropertyAccountSearchResultAngularModel propertyAccountResultModel)
            {
                PropertyAccountResultModel = propertyAccountResultModel;
            }

            public Request(EnterprisePropertyAccount enterprisePropertyAccount, CalculationDate calculationDate, SubstantialListQueryModel queryModel, SubjurisdictionCache subjurisdictionCache, UserCache userCache)
            {
                EnterprisePropertyAccount = enterprisePropertyAccount;
                CalculationDate = calculationDate;
                QueryModel = queryModel;
                SubjurisdictionCache = subjurisdictionCache;
                UserCache = userCache;
            }

            public EnterprisePropertyAccount EnterprisePropertyAccount { get; }
            public CalculationDate CalculationDate { get; }
            public SubstantialListQueryModel QueryModel { get; }
            public PropertyAccountSearchResultAngularModel PropertyAccountResultModel { get; }
            [CanBeNull]
            public SubjurisdictionCache SubjurisdictionCache { get; }
            public UserCache UserCache { get; }
        }
    }
}