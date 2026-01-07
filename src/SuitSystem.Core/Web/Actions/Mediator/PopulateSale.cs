using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateSale : RequestHandler<PopulateSale.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateSale(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateSaleFields source, Sale sale)
        {
            if (!source.IsValid<Sale>(out var alert))
            {
                return alert;
            }

            sale.MapFrom(source);

            sale.SaleDate = source.SaleDate.GetDate(); // checked
            sale.PublicationDate1 = source.PublicationDate1.TryGetDate(); // checked
            sale.PublicationDate2 = source.PublicationDate2.TryGetDate(); // checked
            sale.PublicationDate3 = source.PublicationDate3.TryGetDate(); // checked

            sale.Newspaper = source.Newspaper?.SelectedValue?.Id > 0 ? _mediator.GetNewspaper(source.Newspaper.SelectedValue.Id) : null; // checked
            // ReSharper disable once PossibleNullReferenceException
            sale.SaleOfficer = _mediator.GetLawOfficer(source.SaleOfficer.SelectedValue.Id); // checked
            sale.SaleType = source.IsOnline ? SaleType.Online : SaleType.CatalogOnly;
            sale.IssueDay = GetDaysDropDownList.TryGetSelectedDayNumber(source.IssueDay?.SelectedValue);
            sale.IssueMonth = GetMonthsDropDownList.TryGetSelectedMonth(source.IssueMonth)?.MonthNumber; // checked
            sale.IssueYear = source.IssueYear.TryGetYear(); // checked
            sale.ReturnDay = GetDaysDropDownList.TryGetSelectedDayNumber(source.ReturnDay?.SelectedValue);
            sale.ReturnMonth = GetMonthsDropDownList.TryGetSelectedMonth(source.ReturnMonth)?.MonthNumber; // checked
            sale.ReturnYear = source.ReturnYear.TryGetYear(); // checked

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.Sale);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateSaleFields source, Sale sale)
            {
                Source = source;
                Sale = sale;
            }

            public IHavePopulateSaleFields Source { get; }
            public Sale Sale { get; }
        }
    }
}