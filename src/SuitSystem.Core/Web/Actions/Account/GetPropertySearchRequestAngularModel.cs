using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class GetPropertySearchRequestAngularModel : RequestHandler<GetPropertySearchRequestAngularModel.Request, PropertySearchRequestAngularModel>
    {
        public static readonly string AllHoldKey = "all";
        public static readonly string AllHoldValue = "All Holds";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetPropertySearchRequestAngularModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private PropertySearchRequestAngularModel Index()
        {
            var currentDate = _mediator.CurrentDate();
            var currentMonth = currentDate.Month;

            var propertySearchRequestModel = new PropertySearchRequestAngularModel
            {
                Jurisdiction = new DropDownListModel
                {
                    Values = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName().Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x)).ToList()
                },
                TaxCalculationMonth = _mediator.Send(new GetMonthsDropDownList.Request(currentMonth)).Result,
                TaxCalculationYear = currentDate.Year,
                PropertyAccountCount = 100,
                AddHold = new AddHoldModel
                {
                    HoldType = _mediator.Send(new GetHoldsDropDownList.Request()).Result,
                    HoldDate = _mediator.CurrentDate()
                },
                AddReturn = new MarkReturnedModel
                {
                    ReturnDate = _mediator.CurrentDate()
                },
                IncludeZeroDue = true // bugz: 69174
            };
            propertySearchRequestModel.AddHold.RemoveHoldType = new SemanticDropDownListModel
            {
                Values = new List<DropDownListItemModel>
                {
                    new DropDownListItemModel(AllHoldKey, AllHoldValue)
                }
            };
            propertySearchRequestModel.AddHold.HoldType.Values.ForEach(x => propertySearchRequestModel.AddHold.RemoveHoldType.Values.Add(x));

            return propertySearchRequestModel;
        }

        protected override PropertySearchRequestAngularModel Handle(Request request)
        {
            return Index();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PropertySearchRequestAngularModel>
        {
        }
    }
}