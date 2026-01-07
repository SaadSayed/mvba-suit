using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class UpdateSaleAngular : RequestHandler<UpdateSaleAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateSaleAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Update(Sale sale, IHavePopulateSaleFields request)
        {
            var populateAlert = _mediator.Send(new PopulateSale.Request(request, sale)).Result;
            if (!populateAlert.IsSuccess())
            {
                return populateAlert;
            }

            var alert = _mediator.SaveToSqlServer(sale);

            if (alert.IsSuccess() && !(request.WorkingSet is null) && request.WorkingSet.IsInMyWorkingSet)
            {
                var (workingSet, workingSetAlert) = _mediator.TryGetWorkingSetOrAlert(request.WorkingSet.Id); // checked
                if (workingSet is null)
                {
                    return workingSetAlert;
                }
                workingSet.Name = request.WorkingSet.WorkingSetName;
                alert = _mediator.SaveToSqlServer(workingSet);
            }

            return alert.ToAlert("Sale was successfully saved");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var sale = _mediator.GetSale(request.Id); // checked

            return Update(sale, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHavePopulateSaleFields
        {
            [TsNull]
            public string DeputySaleOfficer { get; set; }
            public bool UseBlankDeputy { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(Sale))]
            public string Id { get; set; } = "";
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithId IssueDay { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithId IssueMonth { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithId ReturnDay { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithId ReturnMonth { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithId Newspaper { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithId SaleOfficer { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
            [TsNull]
            public string IssueYear { get; set; }
            [TsNull]
            public string Name { get; set; }
            [TsNull]
            public string PublicationDate1 { get; set; }
            [TsNull]
            public string PublicationDate2 { get; set; }
            [TsNull]
            public string PublicationDate3 { get; set; }
            [TsNull]
            public string ReturnYear { get; set; }
            [TsNotNull]
            public string SaleDate { get; set; } = "";
            [TsNull]
            public string SaleTime { get; set; }
            [TsNull]
            public string SaleLocation { get; set; }
            public bool IsOnline { get; set; }
            [TsNull]
            public WorkingSetDetailsComponentModel WorkingSet { get; set; }
        }
    }
}