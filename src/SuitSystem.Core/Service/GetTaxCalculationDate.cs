using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetTaxCalculationDate : RequestHandler<GetTaxCalculationDate.Request, CalculationDate>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetTaxCalculationDate(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CalculationDate Get(int month, int year)
        {
            if (month < 1 || month > 12 || year < Constants.Years.MinDateYear || year > Constants.Years.MaxDateYear)
            {
                var currentDateTime = _mediator.CurrentDateTime();
                month = currentDateTime.Month;
                year = currentDateTime.Year;
            }

            return new CalculationDate(year:year, month:month);
        }

        private CalculationDate Get(string displayDate)
        {
            var date = _mediator.Send(new ParseCalculationDate.Request(displayDate)).Result;
            return Get(date.Month, date.Year);
        }

        private CalculationDate GetNextMonth()
        {
            return GetCurrentMonth().NextMonth;
        }

        private CalculationDate GetCurrentMonth()
        {
            var currentDate = _mediator.CurrentDate();
            return new CalculationDate(year:currentDate.Year, month:currentDate.Month);
        }

        protected override CalculationDate Handle(Request request)
        {
            if (request.CalculationMonth.HasValue && request.CalculationYear.HasValue)
            {
                return Get(request.CalculationMonth.Value, request.CalculationYear.Value);
            }

            if (request.CalculateTaxesForCurrentMonth)
            {
                return GetCurrentMonth();
            }

            if (request.CalculateTaxesForNextMonth)
            {
                return GetNextMonth();
            }

            if (!(request.DisplayDate is null))
            {
                return Get(request.DisplayDate);
            }

            return GetCurrentMonth();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CalculationDate>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="calculationMonth">model.TaxCalculationMonth?.SelectedValue.Id</param>
            /// <param name="calculationYear">model.TaxCalculationYear</param>
            /// <param name="calculationDate">model.CalculationDate?.SelectedValue?.Key</param>
            public Request(int? calculationMonth, int? calculationYear, string calculationDate)
            {
                DisplayDate = calculationDate;
                CalculationMonth = calculationMonth;
                CalculationYear = calculationYear;
            }

            public Request(SubstantialListQueryModel model)
            {
                CalculateTaxesForCurrentMonth = model.CalculateTaxesForCurrentMonth;
                CalculateTaxesForNextMonth = model.CalculateTaxesForNextMonth;
                CalculationMonth = model.TaxCalculationMonth;
                CalculationYear = model.TaxCalculationYear;
            }

            public Request(PropertyAccountQueryModel model)
            {
                CalculationMonth = model.TaxCalculationMonth;
                CalculationYear = model.TaxCalculationYear;
            }

            public Request(RavenWorkOrder workOrder)
            {
                CalculationMonth = workOrder.CalculationMonth;
                CalculationYear = workOrder.CalculationYear;
            }

            public Request(TemplateData templateData)
            {
                CalculationMonth = templateData.TaxCalculationMonth.MonthNumber;
                CalculationYear = templateData.TaxCalculationYear;
            }

            public Request(DateTime? dateLastCalculated)
            {
                if (dateLastCalculated.HasValue)
                {
                    CalculationMonth = dateLastCalculated.Value.Month;
                    CalculationYear = dateLastCalculated.Value.Year;
                }
            }

            public bool CalculateTaxesForNextMonth { get; }

            public bool CalculateTaxesForCurrentMonth { get; }

            public int? CalculationYear { get; }

            public int? CalculationMonth { get; }

            public string DisplayDate { get; }
        }
    }
}