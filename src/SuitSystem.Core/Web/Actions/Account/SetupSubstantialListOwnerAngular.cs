using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.SubstantialAccountService.Models;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class SetupSubstantialListOwnerAngular : RequestHandler<SetupSubstantialListOwnerAngular.Request, SubstantialListRequestModel>
    {
        public const string OwnersPagingDataKey = "SubstantialListOwnerPagingData";
        public const string RequestModel = "requestModel";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSubstantialListOwnerAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SubstantialListRequestModel Get(string key)
        {
            var requestModel = _mediator.TryGetEntryFromSession<SubstantialListRequestModel>(RequestModel);
            if (requestModel is null)
            {
                return new SubstantialListRequestModel
                {
                    Alert = Alert.Failure("Could not retrieve the search parameters. Please search again!")
                };
            }

            requestModel.OwnerKey = key;
            requestModel.IsPropertyOwnerSearch = true;

            var pagingData = _mediator.TryGetEntryFromSession<OwnerPagingData>(OwnersPagingDataKey);
            var propertyOwner = pagingData?.List.FirstOrDefault(x => x.OwnerKey == key);
            if (!(propertyOwner is null))
            {
                requestModel.OwnerName = propertyOwner.OwnerName;
                requestModel.OwnerAddress = _mediator.Send(new ConvertAddressToString.Request(propertyOwner.Address)).Result;
            }

            if (requestModel.OwnerName is null)
            {
                var (queryModel, queryModelAlert) = _mediator.Send(new TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.Request(requestModel)).Result;
                if (queryModel is null)
                {
                    return new SubstantialListRequestModel
                    {
                        Alert = queryModelAlert
                    };
                }
                var response = _mediator.Send(new GetPropertyAccountsForSearchAngular.Request(queryModel)).Result;
                if (response.List.Count == 0)
                {
                    return new SubstantialListRequestModel
                    {
                        Alert = Alert.Failure("Search found no matching accounts.")
                    };
                }
                var propertyAccount = response.List.First();
                requestModel.OwnerName = propertyAccount.OwnerName;
                requestModel.OwnerAddress = propertyAccount.Address;
            }

            if (requestModel.OwnerName is null)
            {
                return new SubstantialListRequestModel
                {
                    Alert = Alert.Failure("Property owner could not be found.")
                };
            }

            requestModel.SubjurisdictionList = requestModel.Subjurisdiction.SelectedValues.Any() ? requestModel.Subjurisdiction.SelectedValues.Select(x => x.Value).ToList().CombineAsEnglishSentence() : "All";
            _mediator.Send(new GetRequestModelListValues.Request(requestModel)).Wait();
            requestModel.AmountType.SelectedValue = new DropDownListItemModel(null, null);
            requestModel.RangeFrom = null;
            requestModel.RangeTo = null;
            return requestModel;
        }

        protected override SubstantialListRequestModel Handle(Request request)
        {
            return Get(request.OwnerKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SubstantialListRequestModel>
        {
            public Request(string ownerKey)
            {
                OwnerKey = ownerKey;
            }

            public string OwnerKey { get; }
        }
    }
}