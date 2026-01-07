using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListCommonDefendantsReact : RequestHandler<ListCommonDefendantsReact.Request, ReactResponseListModel<CommonDefendantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListCommonDefendantsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CommonDefendantReactModel ConvertToModel(CommonDefendant x)
        {
            return _mediator.Send(new ConvertToCommonDefendantReactModel.Request(x)).Result;
        }

        protected override ReactResponseListModel<CommonDefendantReactModel> Handle(Request request)
        {
            var defendants = _mediator.GetAllCommonDefendants()
                .OrderBy(x => x.Description)
                .Select(ConvertToModel)
                .ToList();
            return new ReactResponseListModel<CommonDefendantReactModel>(defendants, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<CommonDefendantReactModel>>
        {
        }
    }
}