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
    public sealed class ListClerks : RequestHandler<ListClerks.Request, ReactResponseListModel<ClerkModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListClerks(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ReactResponseListModel<ClerkModel> Handle(Request request)
        {
            var clerks = _mediator.GetAllClerks()
                .Where(x => !x.Inactive)
                .OrderBy(x => x.County.Name)
                .ThenBy(x => x.ClerkType.Description)
                .Select(x => _mediator.Send(new ConvertToClerkModel.Request(x)).Result)
                .ToList();
            return new ReactResponseListModel<ClerkModel>(clerks, Alert.Success(""));
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<ClerkModel>>
        {
        }
    }
}