using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class SearchSubstantialListPropertyAccountsAngular : RequestHandler<SearchSubstantialListPropertyAccountsAngular.Request, PropertyAccountSearchResponseModel>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string AccountsPagingDataKey = "SubstantialListPropertyAccountsPagingData";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchSubstantialListPropertyAccountsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private PropertyAccountSearchResponseModel Search(SubstantialListRequestModel requestModel)
        {
            var invalidJurisdiction = Alert.Failure("Jurisdiction not selected. Please select a valid jurisdiction and search again.");
            if (requestModel.Jurisdiction?.SelectedValue?.Key is null)
            {
                return new PropertyAccountSearchResponseModel
                {
                    Alert = invalidJurisdiction
                };
            }

            var (queryModel, queryModelAlert) = _mediator.Send(new TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.Request(requestModel)).Result;
            if (queryModel is null)
            {
                return new PropertyAccountSearchResponseModel
                {
                    Alert = queryModelAlert
                };
            }
            if (queryModel.Jurisdiction is null || queryModel.Jurisdiction.Id == 0)
            {
                return new PropertyAccountSearchResponseModel
                {
                    Alert = invalidJurisdiction
                };
            }

            if (queryModel.SelectSubjurisdictions && !queryModel.SubjurisdictionKeys.Any())
            {
                return new PropertyAccountSearchResponseModel
                {
                    Alert = Alert.Failure("You must select at least one subjurisdiction or uncheck 'Select Subjurisdictions' box.")
                };
            }

            if (!(queryModel.AmountDueRangeFrom is null) && !(queryModel.AmountDueRangeTo is null) && queryModel.AmountDueRangeFrom > queryModel.AmountDueRangeTo)
            {
                return new PropertyAccountSearchResponseModel
                {
                    Alert = Alert.Failure("Invalid amount due range - From amount must be less than To amount.")
                };
            }

            if (!(queryModel.TaxYearFrom is null) && !(queryModel.TaxYearTo is null) && queryModel.TaxYearFrom > queryModel.TaxYearTo)
            {
                return new PropertyAccountSearchResponseModel
                {
                    Alert = Alert.Failure("Invalid tax year range - From year must be less than To year.")
                };
            }

            var pagingDataKey = requestModel.OwnerKey is null ? AccountsPagingDataKey : $"{AccountsPagingDataKey}_{requestModel.OwnerKey}";
            if (requestModel.NewSearch)
            {
                _mediator.Send(new RemoveEntryFromSession.Request(pagingDataKey));
            }

            var pagingData = _mediator.TryGetEntryFromSession<AccountPagingData>(pagingDataKey);
            var response = SearchPropertyAccounts(requestModel, queryModel, pagingData);
            if (requestModel.PageNumber == 0)
            {
                _mediator.Send(new AddEntryToSession.Request(pagingDataKey, response.PagingData)).Wait();
                response.PagingData = null;
            }

            return response;
        }

        private PropertyAccountSearchResponseModel SearchPropertyAccounts(SubstantialListRequestModel requestModel, SubstantialListQueryModel searchModel, AccountPagingData accountPagingData)
        {
            var response = _mediator.Send(new GetPropertyAccountsForSearchAngular.Request(searchModel, accountPagingData)).Result;

            var resultCount = response.TotalCount == 0 ? "0" : response.TotalCount.ToString("###,###,###");
            response.ReturnResultsMessage = $"Search returned {resultCount} results";
            var dateLoadDetails = _mediator.Send(new GetDataLoadDetails.Request(response.List)).Result;
            response.DataLoadDate = dateLoadDetails.DataLoadDate;
            response.DataLoadFile = dateLoadDetails.DataLoadFileName;
            response.FilterByHold = _mediator.Send(new GetHoldFilters.Request(requestModel)).Result;
            response.FilterBySubjurisdiction = _mediator.Send(new GetSubjurisdictionFilters.Request(requestModel)).Result;
            response.FilterByPropertyType = _mediator.Send(new GetPropertyTypeFilters.Request(requestModel)).Result;
            response.ShowFilters = response.FilterBySubjurisdiction.Values.Any() || response.FilterByHold.Values.Any() || response.FilterByPropertyType.Values.Any();
            return response;
        }

        protected override PropertyAccountSearchResponseModel Handle(Request request)
        {
            return Search(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PropertyAccountSearchResponseModel>
        {
            public Request()
            { // for json
            }

            public Request(SubstantialListRequestModel model)
            {
                Model = model;
            }

            public SubstantialListRequestModel Model { get; }
        }
    }
}