using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class UpdateSaleTractAngular : RequestHandler<UpdateSaleTractAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateSaleTractAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Update(SaleTract saleTract, IHavePopulateSaleTractFields request)
        {
            if (saleTract.IsReSale() && request.Status?.SelectedValue?.Key == TractSaleStatus.BidInTrust.Key)
            {
                return Alert.Failure("Cannot save resale tract with Bid In Trust Outcome.");
            }

            var populateAlert = _mediator.Send(new PopulateSaleTract.Request(request, saleTract)).Result;
            if (!populateAlert.IsSuccess())
            {
                return populateAlert;
            }

            var sale = saleTract.Sale;
            sale.Tracts.Add(saleTract);
            var notification = _mediator.SaveToSqlServer(saleTract);
            return notification.ToAlert("Sale Tract was successfully updated.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var saleTract = _mediator.GetSaleTract(request.Id);
            return Update(saleTract, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHavePopulateSaleTractFields
        {
            [TsNotNull, NotNull, ValidationType(typeof(SaleTract))]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string MinimumBid { get; set; } = "";
            [TsNull, ValidationMapsToDomainObjectField(nameof(Status), ignoreShouldHaveTsNotNullCheck: true)]
            public DropDownListRequestModelHavingSelectedValueWithKey Status { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public string Trustee { get; set; }
            [TsNull]
            public string PurchasePrice { get; set; }
            [TsNull]
            public AddressRequestModel PurchaserAddress { get; set; } = new AddressRequestModel();
            [TsNull]
            public string PurchaserName { get; set; }
        }
    }
}