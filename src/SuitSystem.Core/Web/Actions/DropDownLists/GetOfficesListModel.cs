using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetOfficesListModel : RequestHandler<GetOfficesListModel.Request, ReactResponseListModel<KeyAndDescriptionReactModel>>
    {
        private readonly IMediator _mediator;

        public GetOfficesListModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ReactResponseListModel<KeyAndDescriptionReactModel> Handle(Request request)
        {
            var listItems = _mediator.GetAllOffices()
                .OrderBy(x => x.Name)
                .Select(x => new KeyAndDescriptionReactModel(x.Key, x.Name))
                .ToList();
            return new ReactResponseListModel<KeyAndDescriptionReactModel>(listItems, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<KeyAndDescriptionReactModel>>
        {
        }
    }
}