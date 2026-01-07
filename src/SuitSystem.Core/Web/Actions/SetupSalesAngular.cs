using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SetupSalesAngular : RequestHandler<SetupSalesAngular.Request, SaleIndexModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSalesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override SaleIndexModel Handle(Request request)
        {
            var sales = _mediator.GetAllSales().ToList();

            return new SaleIndexModel
            {
                Filter = new SaleFilterModel
                {
                    County = new DropDownListModel
                    {
                        Values = sales.Select(x => x.County).Distinct().OrderBy(x => x.Name).Select(x => new KeyValue(x.Id, x.Name)).ToList()
                    },
                    Month = _mediator.Send(new GetMonthsDropDownList.Request()).Result,
                    Year = new DropDownListModel
                    {
                        Values = sales.Select(x => x.SaleDate).Select(x => x.Year).Distinct().OrderByDescending(x => x).Select(x => (int?)x).Select(x => new KeyValue(x.Value, x.ToString())).ToList()
                    }
                }
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SaleIndexModel>
        {
        }
    }
}