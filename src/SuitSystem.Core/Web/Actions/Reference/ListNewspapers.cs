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
    public sealed class ListNewspapers : RequestHandler<ListNewspapers.Request, ReactResponseListModel<NewspaperModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListNewspapers(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ReactResponseListModel<NewspaperModel> Handle(Request request)
        {
            var newspapers = _mediator
                .GetAllNewspapers()
                .Where(x => !x.Inactive)
                .OrderBy(x => x.County.Name)
                .ThenBy(x => x.Name)
                .Select(x => _mediator.Send(new ConvertToNewspaperModel.Request(x)).Result)
                .ToList();
            return new ReactResponseListModel<NewspaperModel>(newspapers, Alert.Success(""));
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<NewspaperModel>>
        {
        }
    }
}