using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class SetupHoldReportAngular : RequestHandler<SetupHoldReportAngular.Request, HoldReportResponseModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupHoldReportAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private HoldReportResponseModel Get()
        {
            var request = new HoldReportResponseModel
            {
                Holds = _mediator.Send(new GetHoldOptionsOrderedByNameDownRowsWith3Columns.Request()).Result,
                ExcludeAccountsNotSubjectToAttorneyFees = true,
                ExcludeNonDelinquentAccounts = true,
                PropertyAccountCount = 200,
                Users = _mediator.Send(new GetUsersMultiSelect.Request()).Result,
                SortBy1 = new DropDownListModel
                {
                    Values = HoldSearchSortBy.GetAll().Select(x => new KeyValue(x.Key, x.Description)).ToList(),
                    SelectedValue = new KeyValue(HoldSearchSortBy.GetDefault().Key, HoldSearchSortBy.GetDefault().Description)
                },
                OrderBy = _mediator.Send(new GetOrderDirectionsRadioButtonList.Request(OrderDirection.GetDefault())).Result
            };

            if (request.Jurisdiction is null)
            {
                request.Jurisdiction = new DropDownListModel();
            }

            request.Jurisdiction.Values = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName().Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x)).ToList();
            return request;
        }

        protected override HoldReportResponseModel Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<HoldReportResponseModel>
        {
        }
    }
}