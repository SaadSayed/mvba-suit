using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DeleteSaleByIdAngular : RequestHandler<DeleteSaleByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSaleByIdAngular(
            IMediator mediator,
            ISaveService saveService,
            IRepository repository)
        {
            _mediator = mediator;
            _saveService = saveService;
            _repository = repository;
        }

        private Alert Delete(Sale sale)
        {
            if (sale.Tracts.Any())
            {
                return Alert.Failure("Cannot delete a sale that has associated tracts.");
            }

            var alert = _saveService.Delete<Sale>(sale.Id);
            if (!alert.IsSuccess())
            {
                return alert;
            }

            var user = _mediator.CurrentUser();
            var workingSets = _repository.GetAll(new TryGetWorkingSetByWorkingSetTypeAndReferenceIdAndOwner.Request(WorkingSetType.Sale, sale.Id, user));
            _repository.DeleteAll(workingSets);
            return Alert.Success("Successfully deleted the sale");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var sale = _mediator.GetSale(request.Id); // checked

            return Delete(sale);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Sale))]
            public string Id { get; set; } = "";
        }
    }
}