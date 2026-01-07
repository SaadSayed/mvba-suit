using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListCoPlaintiffTypesAngular : RequestHandler<ListCoPlaintiffTypesAngular.Request, ListModel<CoPlaintiffTypeListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListCoPlaintiffTypesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ListModel<CoPlaintiffTypeListItemModel> Handle(Request request)
        {
            var coPlaintiffTypes = _mediator.GetAllCoPlaintiffTypes()
                .Where(x => !x.Inactive)
                .OrderBy(x => x.Name)
                .Select(GetCoPlaintiffTypeListItemModel)
                .ToList();
            return new ListModel<CoPlaintiffTypeListItemModel>(coPlaintiffTypes);
        }

        private static CoPlaintiffTypeListItemModel GetCoPlaintiffTypeListItemModel(CoPlaintiffType x)
        {
            return new CoPlaintiffTypeListItemModel
            {
                Id = x.Id.ToString(),
                Name = x.Name
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<CoPlaintiffTypeListItemModel>>
        {
        }
    }
}