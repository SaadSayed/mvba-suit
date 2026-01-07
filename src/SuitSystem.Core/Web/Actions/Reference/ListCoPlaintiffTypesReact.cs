using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListCoPlaintiffTypesReact : RequestHandler<ListCoPlaintiffTypesReact.Request, ReactResponseListModel<CoPlaintiffTypeReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListCoPlaintiffTypesReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ReactResponseListModel<CoPlaintiffTypeReactModel> Handle(Request request)
        {
            var coPlaintiffTypes = _mediator.GetAllCoPlaintiffTypes()
                .Where(x => !x.Inactive)
                .OrderBy(x => x.Name)
                .Select(coPlaintiffType => _mediator.Send(new ConvertToCoPlaintiffTypeReactModel.Request(coPlaintiffType)).Result)
                .ToList();
            return new ReactResponseListModel<CoPlaintiffTypeReactModel>(coPlaintiffTypes, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<CoPlaintiffTypeReactModel>>
        {
        }
    }
}