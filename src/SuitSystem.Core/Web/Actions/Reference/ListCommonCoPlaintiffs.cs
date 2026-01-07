using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListCommonCoPlaintiffs : RequestHandler<ListCommonCoPlaintiffs.Request, ReactResponseListModel<CommonCoPlaintiffListItemModel>>
    {
        private readonly IMediator _mediator;

        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public ListCommonCoPlaintiffs(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        protected override ReactResponseListModel<CommonCoPlaintiffListItemModel> Handle(Request request)
        {
            var coPlaintiffListItemModels = _repository.GetAll(new GetCommonCoPlaintiffByStatus(false))
                .OrderBy(x => x.Name)
                .Select(x => _mediator.Send(new ConvertToCommonCoPlaintiffListItemModel.Request(x)).Result)
                .ToList();

            return new ReactResponseListModel<CommonCoPlaintiffListItemModel>(coPlaintiffListItemModels, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<CommonCoPlaintiffListItemModel>>
        {
        }
    }
}