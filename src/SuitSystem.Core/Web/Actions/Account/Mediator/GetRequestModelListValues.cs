using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetRequestModelListValues : RequestHandler<GetRequestModelListValues.Request>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetRequestModelListValues(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Get(SubstantialListRequestModel requestModel)
        {
            requestModel.ReportByAccount = nameof(SubstantialListRequestModel.ReportByAccount);
            requestModel.ReportByOwner = nameof(SubstantialListRequestModel.ReportByOwner);
            requestModel.ReportBy = nameof(SubstantialListRequestModel.ReportByAccount);

            if (requestModel.Jurisdiction is null)
            {
                requestModel.Jurisdiction = new DropDownListModel();
            }

            requestModel.Jurisdiction.Values = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName().Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x)).ToList();
            if (requestModel.AmountType is null)
            {
                requestModel.AmountType = new SemanticDropDownListModel();
            }

            if (requestModel.MustOweIn is null)
            {
                requestModel.MustOweIn = new DropDownListModel();
            }

            requestModel.AmountType.Values = _mediator.Send(new GetAmountTypesDropDownList.Request()).Result.Values;
            var currentYear = _mediator.CurrentDateTime().GetCurrentTaxYear();
            var previousYear = currentYear - 1;
            requestModel.MustOweIn.Values = new[] { previousYear, currentYear }
                .Select(x => x.ToString())
                .Select(x => new KeyValue
                {
                    Key = x,
                    Value = x,
                    Selected = false
                })
                .ToList();
            requestModel.TaxCalculationMonth.Values = _mediator.Send(new GetMonthsDropDownList.Request()).Result.Values;
            requestModel.TaxCalculationYear = _mediator.CurrentDate().Year;
            requestModel.TaxYearFrom = Core.Constants.Years.MinDateYear;
            requestModel.TaxYearTo = _mediator.CurrentDateTime().GetCurrentTaxYear();
            requestModel.Validation = new ValidationModel(new List<PropertyValidationModel>
            {
                new PropertyValidationModel(nameof(SubstantialListRequestModel.Jurisdiction),
                    new RulesModel
                    {
                        IsRequired = true
                    }),
                new PropertyValidationModel
                {
                    Property = nameof(SubstantialListRequestModel.TaxYearFrom),
                    Rules = new RulesModel
                    {
                        NumbersOnly = true,
                        MinValue = SuitSystem.Core.Constants.Years.MinDateYear,
                        MaxValue = requestModel.TaxYearTo
                    }
                },
                new PropertyValidationModel
                {
                    Property = nameof(SubstantialListRequestModel.TaxYearTo),
                    Rules = new RulesModel
                    {
                        NumbersOnly = true,
                        MinValue = SuitSystem.Core.Constants.Years.MinDateYear,
                        MaxValue = requestModel.TaxYearTo
                    }
                }
            });
        }

        protected override void Handle(Request request)
        {
            Get(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(SubstantialListRequestModel model)
            {
                Model = model;
            }

            public SubstantialListRequestModel Model { get; }
        }
    }
}