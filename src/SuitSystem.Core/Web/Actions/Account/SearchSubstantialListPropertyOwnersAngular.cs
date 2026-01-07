using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.SubstantialAccountService.Models;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class SearchSubstantialListPropertyOwnersAngular : RequestHandler<SearchSubstantialListPropertyOwnersAngular.Request, PropertyOwnerSearchResponseModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchSubstantialListPropertyOwnersAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private PropertyOwnerSearchResponseModel Search(SubstantialListRequestModel requestModel)
        {
            var (queryModel, queryModelAlert) = _mediator.Send(new TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.Request(requestModel)).Result;
            if (queryModel is null)
            {
                return new PropertyOwnerSearchResponseModel
                {
                    Alert = queryModelAlert
                };
            }
            if (queryModel.Jurisdiction is null || queryModel.Jurisdiction.Id == 0)
            {
                return new PropertyOwnerSearchResponseModel
                {
                    Alert = Alert.Failure("Jurisdiction not selected. Please select a jurisdiction and search again.")
                };
            }

            var pagingDataKey = requestModel.OwnerKey is null ? SetupSubstantialListOwnerAngular.OwnersPagingDataKey : $"{SetupSubstantialListOwnerAngular.OwnersPagingDataKey}_{requestModel.OwnerKey}";
            if (requestModel.NewSearch)
            {
                _mediator.Send(new RemoveEntryFromSession.Request(pagingDataKey));
                if (requestModel.OwnerKey is null)
                {
                    _mediator.Send(new RemoveEntryFromSession.Request(SetupSubstantialListOwnerAngular.RequestModel));
                }
            }

            if (!(requestModel.RangeFrom is null) && !(requestModel.RangeTo is null) && requestModel.RangeFrom > requestModel.RangeTo)
            {
                return new PropertyOwnerSearchResponseModel
                {
                    Alert = Alert.Failure("Invalid amount range - From-amount must be less than To-amount.")
                };
            }

            var ownerPagingData = _mediator.TryGetEntryFromSession<OwnerPagingData>(pagingDataKey);
            var response = _mediator.Send(new GetPropertyOwnersForSearch.Request(queryModel, ownerPagingData, null)).Result;
            if (requestModel.PageNumber == 0)
            {
                _mediator.Send(new AddEntryToSession.Request(pagingDataKey, response.PagingData)).Wait();
                _mediator.Send(new AddEntryToSession.Request(SetupSubstantialListOwnerAngular.RequestModel, requestModel)).Wait();

                response.PagingData = null;
            }

            var resultCount = response.TotalCount == 0 ? "0" : response.TotalCount.ToString("###,###,###");
            response.ReturnResultsMessage = $"Search returned {resultCount} results";
            var list = response.List.FirstOrDefault(x => x.PropertyAccounts.Any()).ToNonNull().PropertyAccounts;
            var dataLoadDetails = _mediator.Send(new GetDataLoadDetails.Request(list)).Result;
            response.DataLoadDate = dataLoadDetails.DataLoadDate;
            response.DataLoadFile = dataLoadDetails.DataLoadFileName;
            response.FilterByHold = _mediator.Send(new GetHoldFilters.Request(requestModel)).Result;
            response.FilterBySubjurisdiction = _mediator.Send(new GetSubjurisdictionFilters.Request(requestModel)).Result;
            response.FilterByPropertyType = _mediator.Send(new GetPropertyTypeFilters.Request(requestModel)).Result;
            response.ShowFilters = response.FilterBySubjurisdiction.Values.Any() || response.FilterByHold.Values.Any() || response.FilterByPropertyType.Values.Any();
            return response;
        }

        protected override PropertyOwnerSearchResponseModel Handle(Request request)
        {
            return Search(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PropertyOwnerSearchResponseModel>
        {
            public Request()
            {
                // for json
            }

            public Request(SubstantialListRequestModel model)
            {
                Model = model;
            }

            public SubstantialListRequestModel Model { get; }
        }
    }
}