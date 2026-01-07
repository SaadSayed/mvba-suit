using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSaleCasesSaleModel : RequestHandler<GetSaleCasesSaleModel.Request, SaleModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSaleCasesSaleModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SaleModel Get(Sale sale)
        {
            var user = _mediator.CurrentUser();
            var workingSet = _mediator.TryGetWorkingSetByWorkingSetTypeAndReferenceIdAndOwner(WorkingSetType.Sale, sale.Id, user);

            var model = new SaleModel
            {
                Id = sale.Id,
                Name = sale.SearchName,
                Cases = sale.GetOrderedCases().Select(x => x.MapTo<SuitCaseListing>()).ToList(),
                CasesCount = sale.Cases.Count
            };
            if (!(workingSet is null))
            {
                model.WorkingSet = new WorkingSetDetailsModel
                {
                    Id = workingSet.Id,
                    IsInMyWorkingSet = true,
                    WorkingSetName = workingSet.Name
                };
            }

            var workingSets = _mediator.Send(new GetWorkingSetsForUserAngular.Request()).Result.Items;
            var otherWorkingSets = workingSets
                .Where(x => x.Id != (workingSet?.Id ?? 0))
                .Select(x => new KeyValue(x.Id, x.Name, x.Current))
                .ToList();

            if (otherWorkingSets.Any())
            {
                model.HasSelectedWorkingSetToAdd = true;
                model.SelectedWorkingSetToAdd = otherWorkingSets.Any(x => x.Selected) ? otherWorkingSets.First(x => x.Selected) : otherWorkingSets.First();
                model.OtherWorkingSetsToAdd = otherWorkingSets.Where(x => x.Id != model.SelectedWorkingSetToAdd.Id).ToList();
            }

            return model;
        }

        protected override SaleModel Handle(Request request)
        {
            return Get(request.Sale);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SaleModel>
        {
            public Request(Sale sale)
            {
                Sale = sale;
            }

            public Sale Sale { get; }
        }
    }
}