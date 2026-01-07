using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class GenerateAccountListAngular : RequestHandler<GenerateAccountListAngular.Request, Alert>
    {
        private const int MaxPropertyAccountCount = 2500;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateAccountListAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(Request request)
        {
            var specificAccounts = !(request.EnterprisePropertyAccountIds is null || request.EnterprisePropertyAccountIds.Count == 0);
            if (!specificAccounts)
            {
                if (request.PropertyAccountCount < 1)
                {
                    return Alert.Failure("Please enter a number greater than 0");
                }

                if (request.PropertyAccountCount > MaxPropertyAccountCount)
                {
                    return Alert.Failure("Please enter a number less than "+MaxPropertyAccountCount);
                }
            }

            if (request.PropertyAccountCount is null)
            {
                request.PropertyAccountCount = MaxPropertyAccountCount;
            }

            var (substantialListQueryModel, substantialListQueryModelAlert) = _mediator.Send(new TryGetSubstantialListQueryModelOrAlert.Request(request)).Result;
            if (substantialListQueryModel is null)
            {
                return substantialListQueryModelAlert;
            }
            IEnumerable<SubstantialListAccount> accounts;
            if (!specificAccounts)
            {
                accounts = _mediator.Send(new GetPropertyAccountsForDownload.Request(substantialListQueryModel, request.PropertyAccountCount.Value)).Result;
            }
            else
            {
                var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
                var userCache = _mediator.CreateUserCache();
                var calculationDate = _mediator.Send(new GetTaxCalculationDate.Request(substantialListQueryModel)).Result;
                accounts = _mediator.GetEnterprisePropertyAccountsInOrder(request.EnterprisePropertyAccountIds)
                    .Select(x => _mediator.Send(new ConvertToSubstantialListAccount.Request(x, calculationDate, substantialListQueryModel, subjurisdictionCache, userCache)).Result);
            }

            var user = _mediator.CurrentUser();
            var formData = PopulateFormData(request, user, substantialListQueryModel);

            var tempFileName = _mediator.Send(new GenerateSubstantialListPropertyAccountWordDocument.Request(accounts, formData, user)).Result;
            var fileDownloadInfo = new FileDownloadInfo(tempFileName, ReportOutputType.Docx.MimeType, Path.GetFileName(tempFileName.Replace("Substantial", "")));
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(DownloadAccountList.SessionKey, fileDownloadInfo, "Account List")).Result;
        }

        private static SubstantialListFormData PopulateFormData(IHaveSubstantialListSearchFieldsForExport requestModel, User user, SubstantialListQueryModel searchModel)
        {
            var formData = new SubstantialListFormData
            {
                RequestedByUser = user.DisplayName,
                Jurisdiction = searchModel.Jurisdiction?.ContractSortName,
                CalculationDate = (GetMonthsDropDownList.TryGetSelectedMonth(requestModel.TaxCalculationMonth)?.MonthNumber ?? 0) + "/" + requestModel.TaxCalculationYear,
                ExcludeAccountsWith = "",
                IncludePropertyTypes = "",
                ExcludeAccounts = "",
                IncludeZeroDueAccounts = requestModel.IncludeZeroDue ? "Include accounts with $0 due" : "Exclude accounts with $0 due",
                AmountRange = null,
                SearchName = requestModel.SearchName,
                SearchAccountNumber = requestModel.SearchAccountNumber,
                SearchGeoNumber = requestModel.SearchGeoNumber
            };

            return formData;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Generate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveSubstantialListSearchFieldsForExport
        {
            public int? PropertyAccountCount { get; set; }
            public int PageNumber { get; set; }
            public IList<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithId TaxCalculationMonth { get; set; }
            [TsNull]
            public string TaxCalculationYear { get; set; }
            public int PageSize { get; set; } = GetMenuModel.PageSize;
            public bool IncludeZeroDue { get; set; }
            public DropDownListRequestModelHavingSelectedValueWithKey Jurisdiction { get; set; }
            public IList<SelectedValueWithKey> Jurisdictions { get; set; } = new List<SelectedValueWithKey>();
            public string SearchName { get; set; }
            public string SearchAccountNumber { get; set; }
            public string SearchGeoNumber { get; set; }
        }
    }
}