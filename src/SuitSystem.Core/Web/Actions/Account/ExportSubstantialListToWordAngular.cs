using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class ExportSubstantialListToWordAngular : RequestHandler<ExportSubstantialListToWordAngular.Request, Alert>
    {
        public const string SubstantialListPath = nameof(ExportSubstantialListToWordAngular);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ExportSubstantialListToWordAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Export(SubstantialListRequestModel request)
        {
            if (!(request.EnterprisePropertyAccountIds is null || request.EnterprisePropertyAccountIds.Count == 0))
            {
                if (request.PropertyAccountCount < 1)
                {
                    return Alert.Failure("Please enter a number greater than 0");
                }

                if (request.PropertyAccountCount > 2500)
                {
                    return Alert.Failure("Please enter a number less than 2500");
                }
            }

            var (queryModel, queryModelAlert) = _mediator.Send(new TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.Request(request)).Result;
            if (queryModel is null)
            {
                return queryModelAlert;
            }

            var currentUser = _mediator.CurrentUser();
            var formData = PopulateFormData(request, currentUser, queryModel);
            var userCache = _mediator.CreateUserCache();

            string tempFileName;
            if (queryModel.ReportByAccountNumber)
            {
                List<SubstantialListAccount> accounts;
                if (request.EnterprisePropertyAccountIds is null || request.EnterprisePropertyAccountIds.Count == 0)
                {
                    accounts = _mediator.Send(new GetPropertyAccountsForDownload.Request(queryModel, request.PropertyAccountCount)).Result.ToList();
                }
                else
                {
                    var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
                    var calculationDate = _mediator.Send(new GetTaxCalculationDate.Request(queryModel)).Result;
                    accounts = _mediator.GetEnterprisePropertyAccountsInOrder(request.EnterprisePropertyAccountIds)
                        .Select(x => _mediator.Send(new ConvertToSubstantialListAccount.Request(x, calculationDate, queryModel, subjurisdictionCache, userCache)).Result)
                        .ToList();
                }

                tempFileName = _mediator.Send(new GenerateSubstantialListPropertyAccountWordDocument.Request(accounts, formData, currentUser)).Result;
            }
            else
            {
                var accounts = _mediator.Send(new GetPropertyOwnersForDownload.Request(queryModel, request.PropertyOwnerCount, request.EnterprisePropertyAccountIds is null || request.EnterprisePropertyAccountIds.Count == 0 ? null : request.EnterprisePropertyAccountIds.ToHashSet())).Result;
                tempFileName = _mediator.Send(new GenerateSubstantialListPropertyOwnerWordDocument.Request(accounts, formData, currentUser)).Result;
            }

            var fileDownloadInfo = new FileDownloadInfo(tempFileName, ReportOutputType.Docx.MimeType, Path.GetFileName(tempFileName));
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SubstantialListPath, fileDownloadInfo, "Substantial List")).Result;
        }

        private SubstantialListFormData PopulateFormData(SubstantialListRequestModel requestModel, User currentUser, SubstantialListQueryModel searchModel)
        {
            var excludeAccounts = new List<string>();
            if (requestModel.ExcludeAccountsNotSubjectToAttorneyFees)
            {
                excludeAccounts.Add("Exclude accounts not subject to attorney fees");
            }

            if (requestModel.ExcludeNonDelinquentAccounts)
            {
                excludeAccounts.Add("Exclude non-delinquent accounts");
            }

            var formData = new SubstantialListFormData
            {
                RequestedByUser = currentUser.DisplayName,
                Jurisdiction = searchModel.Jurisdiction.ContractSortName,
                CalculationDate = (GetMonthsDropDownList.TryGetSelectedMonth(requestModel.TaxCalculationMonth)?.MonthNumber ?? 0) + "/" + requestModel.TaxCalculationYear,
                ExcludeAccountsWith = searchModel.ExcludedHoldKeys.ToList().CombineAsEnglishSentence(),
                IncludePropertyTypes = requestModel.PropertyTypes.Where(x => x.Selected).Select(x => x.Value).ToList().CombineAsEnglishSentence(),
                ExcludeAccounts = excludeAccounts.ToList().CombineAsEnglishSentence(),
                IncludeZeroDueAccounts = requestModel.IncludeZeroDueAccounts ? "Include accounts with $0 due" : "Exclude accounts with $0 due",
                AmountRange = requestModel.AmountType.SelectedValue?.Key is null || string.IsNullOrEmpty(requestModel.AmountType.SelectedValue.Key)
                    ? null
                    : $"{requestModel.AmountType.SelectedValue.Value}{(requestModel.RangeFrom.HasValue ? " from " + requestModel.RangeFrom.Value.FormatAsDollarValue() : "")}{(requestModel.RangeTo.HasValue ? " to " + requestModel.RangeTo.Value.FormatAsDollarValue() : "")}"
            };
            if (searchModel.SubjurisdictionKeys.Any())
            {
                var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
                subjurisdictionCache.AddRange(searchModel.Jurisdiction.Subjurisdictions);

                var subjurisdictionCodes = requestModel.Subjurisdiction.SelectedValues.Select(x => x.Key).ToList();
                formData.Subjurisdictions = subjurisdictionCodes.Select(x => subjurisdictionCache.TryGet(x)?.ContractSortName).ToList().CombineAsEnglishSentence();
            }

            switch (searchModel.SortBy)
            {
                case Option_SortBy.AccountNumber:
                    formData.SortBy = "Account Number";
                    break;
                case Option_SortBy.Name:
                    formData.SortBy = "Name";
                    break;
                case Option_SortBy.TotalDueDescending:
                    formData.SortBy = "Total Due (Descending)";
                    break;
            }

            return formData;
        }

        protected override Alert Handle(Request request)
        {
            return Export(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(SubstantialListRequestModel model)
            {
                Model = model;
            }

            public SubstantialListRequestModel Model { get; }
        }
    }
}